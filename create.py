"""Generate a stand-alone project, without copying cache, local paths or save data."""
from pathlib import Path
import argparse, re, shutil, subprocess, uuid

HERE=Path(__file__).resolve().parent
TEMPLATE=HERE/'Template'
OMIT={'.work','.godot','.git','bin','obj','__pycache__','.DS_Store','Builds','NuGet.Config'}

def create(parent, code, title):
    if not re.fullmatch(r'[A-Za-z][A-Za-z0-9]{1,39}',code) or code.lower()=='beacondemo':
        raise ValueError('代号使用 2 至 40 位英文字母和数字，字母开头，保留 BeaconDemo')
    if not re.fullmatch(r'[\w \-·]{1,22}',title) or not title.strip() or title!=title.strip():
        raise ValueError('名称使用 1 至 22 个汉字、字母、数字、空格、中点或短横线，首尾不要留空格')
    parent=Path(parent).expanduser().resolve()
    if parent.is_relative_to(TEMPLATE): raise ValueError('请将新游戏放在模板外')
    dest=parent/code
    dest.mkdir(parents=True, exist_ok=False)
    shutil.copy2(HERE/'LICENSE',dest/'LICENSE-IndieKit.txt')
    token=uuid.uuid4().hex[:10]
    for path in TEMPLATE.rglob('*'):
        if path.relative_to(TEMPLATE).parts[0] not in {
            'Core','Content','Game','Assets','Runtime','Tools','Prompts','Docs','Tests',
            'BeaconDemo.csproj','BeaconDemo.sln','project.godot','export_presets.cfg',
            '.gitignore','AGENTS.md','README.md','global.json','packages.lock.json',
            'Main.tscn','一键验证.command','试玩游戏.command','打开编辑器.command','导出试玩包.command'
        }: continue
        rel=path.relative_to(TEMPLATE)
        if set(rel.parts)&OMIT or path.is_symlink() or not path.is_file(): continue
        target=dest/str(rel).replace('BeaconDemo',code)
        target.parent.mkdir(parents=True,exist_ok=True)
        if path.suffix in {'.sln','.godot','.cfg','.sh','.md'}:
            text=path.read_text().replace('IndieKit/BeaconDemo','IndieKit/'+code+'-'+token)
            text=text.replace('games.indiekit.beacondemo','games.indiekit.'+code.lower()+'-'+token)
            target.write_text(text.replace('BeaconDemo',code).replace('星灯台',title))
            shutil.copymode(path,target)
        else:
            shutil.copy2(path,target)
    (dest/'Builds').mkdir()
    (dest/'Builds/.gdignore').touch()
    return dest

if __name__=='__main__':
    parser=argparse.ArgumentParser(description='从 IndieKit 创建独立 Godot 游戏')
    parser.add_argument('code',help='英文工程代号，例如 CloudPost')
    parser.add_argument('title',help='显示名称，例如 云上邮局')
    parser.add_argument('--parent',default=HERE.parent,help='新项目的上级目录')
    parser.add_argument('--check',action='store_true',help='创建后构建并验证')
    parser.add_argument('--git',action='store_true',help='初始化独立 Git 仓库，不自动提交')
    args=parser.parse_args()
    try: dest=create(args.parent,args.code,args.title)
    except FileExistsError: parser.error('目录已存在，未覆盖任何文件')
    except ValueError as e: parser.error(str(e))
    print('已创建',dest,flush=True)
    if args.git: subprocess.run(['git','init','-b','main'],cwd=dest,check=True)
    if args.check: subprocess.run(['bash','Tools/dev.sh','check'],cwd=dest,check=True)
