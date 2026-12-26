"""Install only local, pinned ARM64 tools. Pass --export for the optional 1.2 GB archive."""
from pathlib import Path
import hashlib, os, platform, subprocess, sys, tempfile

ROOT = Path(__file__).resolve().parent.parent / '.indie-tools'
CACHE = ROOT / 'downloads'
GODOT = 'https://github.com/godotengine/godot-builds/releases/download/4.8-stable/Godot_v4.8-stable_mono_'
def install(name, url, digest, command):
    target = ROOT / name
    if target.exists():
        print('保留已有目录', target)
        return
    archive = CACHE / url.split('/')[-1]
    def verify():
        with archive.open('rb') as f:
            return hashlib.file_digest(f, 'sha512' if len(digest)==128 else 'sha256').hexdigest()==digest
    if not archive.exists() or not verify():
        print('下载', archive.name, flush=True)
        subprocess.run(['curl','-fLsS','--retry','3','--max-time','900','-o',archive,url],check=True)
        if not verify():
            raise SystemExit('校验失败 '+str(archive))
    with tempfile.TemporaryDirectory(dir=ROOT) as tmp:
        subprocess.run(command(str(archive),tmp),check=True)
        os.rename(tmp,target)
    print('已校验并安装',name,flush=True)

if __name__=='__main__':
    if (platform.system(),platform.machine())!=('Darwin','arm64') or sys.version_info<(3,11):
        raise SystemExit('自动安装需要 Apple Silicon macOS 和 Python 3.11+')
    CACHE.mkdir(parents=True,exist_ok=True)
    install('godot', GODOT+'macos.arm64.zip','71418f020fb7e90fdf87c8ff5c2dc9c260b650bde52fada4ba55d191cb9e6f22',
            lambda archive,tmp:['ditto','-x','-k',archive,tmp])
    install('dotnet','https://builds.dotnet.microsoft.com/dotnet/Sdk/10.0.405/dotnet-sdk-10.0.405-osx-arm64.tar.gz',
            '4930fde3d05c805ea811953d18fdad639dc5b06d865a24a5cbfa19552ec136b5cd30795d73c9cac5df4ec7e3f8c9236df154d2edb3ee3adbee0156f674cf4543',
            lambda archive,tmp:['tar','-xzf',archive,'-C',tmp])
    if '--export' in sys.argv:
        install('export', GODOT+'export_templates.tpz','f2c760514f465d963bd50a213e3f13c8eac1dd225cd2ed1985f854e80ff79cfd',
                lambda archive,tmp:['unzip','-q',archive,'templates/macos.zip','templates/version.txt','-d',tmp])

        feed = ROOT/'feed'
        feed.mkdir(exist_ok=True)
        for package, expected in {
            'microsoft.netcore.app.runtime.osx-arm64':'b5abaf56d9c784e9e07571b513cd2c5ad51cfb637c745320e915e4096805386f',
            'microsoft.aspnetcore.app.runtime.osx-arm64':'8c5184ac73d554a8ea494dec7a401e233929330eb72696fca4c19dadf200e620'
        }.items():
            dest=feed/(package+'.10.0.16.nupkg')
            if not dest.exists():
                url='https://api.nuget.org/v3-flatcontainer/'+package+'/10.0.16/'+dest.name
                tmp=CACHE/dest.name
                subprocess.run(['curl','-fsSL','--max-time','300','--retry','3',url,'-o',tmp],check=True)
                if hashlib.sha256(tmp.read_bytes()).hexdigest()!=expected: raise SystemExit('下载校验失败 '+package)
                tmp.replace(dest)
            if hashlib.sha256(dest.read_bytes()).hexdigest()!=expected: raise SystemExit('运行时包校验失败 '+package)
