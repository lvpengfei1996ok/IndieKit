"""Check clean scaffolding and, optionally, an actual export and a post-export build."""
import tempfile, subprocess, sys
from create import create, HERE

if __name__=='__main__':
    with tempfile.TemporaryDirectory(prefix='indie-') as temp:
        root=create(temp,'CloudPost','云上邮局')
        other=create(temp,'RiverTrip','河畔小记')
        for bad in ['../Bad','BeaconDemo','1foo','CloudPost']:
            try: create(temp,bad,'测试')
            except (FileExistsError, ValueError): pass
            else: raise SystemExit('未拒绝非法或重复名称')
        assert (root/'CloudPost.csproj').is_file() and (root/'CloudPost.sln').is_file()
        for path in ('.work','.godot','Tests/bin','Tests/obj','.git'):
            assert not (root/path).exists(),path
        assert (root/'LICENSE-IndieKit.txt').read_bytes()==(HERE/'LICENSE').read_bytes()
        assert (root/'Assets/ZCool-OFL.txt').exists()
        cfg=(root/'project.godot').read_text()
        assert '云上邮局' in cfg and 'IndieKit/CloudPost-' in cfg
        assert 'IndieKit/RiverTrip-' in (other/'project.godot').read_text()
        print('INDIE_GENERATOR_OK',flush=True)
        if '--build' in sys.argv or '--export' in sys.argv:
            import os
            env=dict(os.environ,INDIE_TOOLS=str(HERE.parent/'.indie-tools'))
            cmd=['bash','Tools/dev.sh']
            subprocess.run(cmd+['export' if '--export' in sys.argv else 'full'],cwd=root,env=env,check=True)
            subprocess.run(cmd+['check'],cwd=root,env=env,check=True)
            print('INDIE_CLEAN_PROJECT_OK')
