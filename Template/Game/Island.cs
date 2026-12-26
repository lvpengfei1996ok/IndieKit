using Godot;
using System.Collections.Generic;
using IndieKit;

namespace Workshop;

// All meshes in this sample are disposable. Gameplay uses the IDs in Content/level.json.
public sealed class Island(Node3D root)
{
    readonly Dictionary<string, StandardMaterial3D> materials = new();
    readonly Dictionary<string, Node3D> lights = new();
    Node3D beacon, player;
    OmniLight3D glow;
    MeshInstance3D lens;
    StandardMaterial3D Paint(string hex)
    {
        if (!materials.TryGetValue(hex,out var m)) {
            m = new(){AlbedoColor=new Color(hex),Roughness=0.94f};
            materials.Add(hex,m);
        }
        return m;
    }

    static Node3D Group(Node3D parent,Vector3 at)
    {
        var group=new Node3D{Position=at}; parent.AddChild(group); return group;
    }
    MeshInstance3D Shape(Node3D at, Mesh mesh, Vector3 pos, string color)
    {
        var obj=new MeshInstance3D{Mesh=mesh,Position=pos,MaterialOverride=Paint(color)};
        at.AddChild(obj); return obj;
    }
    MeshInstance3D Round(Node3D at, Vector3 pos, float bottom,float top,float height,string color,int sides=12)
        => Shape(at,new CylinderMesh{BottomRadius=bottom,TopRadius=top,Height=height,RadialSegments=sides,Rings=0},pos,color);
    MeshInstance3D Block(Node3D at,Vector3 pos,Vector3 size,string color)
        => Shape(at,new BoxMesh{Size=size},pos,color);
    void Pine(float x,float z,float h)
    {
        var tree=Group(root,new(x,0,z));
        Round(tree,new(0,.35f,0),.10f,.08f,.7f,"664638");
        for(int i=0;i<3;i++)
            Round(tree,new(0,h*(.39f+i*.21f),0),h*(.28f-.045f*i),0,h*.54f,
                new[]{"175e58","247765","439779"}[i],7);
    }
    public void Build(Level level)
    {
        root.AddChild(new WorldEnvironment{Environment=new Godot.Environment{
            BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=new("21495f"),
            AmbientLightSource=Godot.Environment.AmbientSource.Color,AmbientLightColor=new("c4ddff"),
            AmbientLightEnergy=.77f}});
        root.AddChild(new DirectionalLight3D{RotationDegrees=new(-44,-39,0),LightColor=new("ffe2b4"),
            LightEnergy=1.55f,ShadowEnabled=true,DirectionalShadowMaxDistance=38});
        var cam=new Camera3D{Position=new(0,12,16),Projection=Camera3D.ProjectionType.Orthogonal,
            Size=11.6f, Current=true};
        root.AddChild(cam); cam.LookAt(new(0,.7f,0));
        Block(root,new(0,-1.06f,0),new(90,.1f,90),"277589");
        var rng=new RandomNumberGenerator{Seed=106};
        for(int i=0;i<170;i++)
            Block(root,new(rng.RandfRange(-12,12),-1,rng.RandfRange(-15,12)),
                new(rng.RandfRange(.13f,.85f),.02f,.05f),i%3==0?"6fbac2":"398e9a");
        // Plinth with bevelled corners. The playable rectangle stays inside this shoreline.
        foreach(var (y,r,c) in new[]{(-.93f,1.09f,"96d6c7"),(-.83f,1.06f,"d3a373"),(-.46f,1.025f,"986045"),(-.14f,1f,"84b573")})
        {
            var land=Group(root,new(0,y,0)); land.Scale=new(r,1,r);
            Block(land,Vector3.Zero,new(12.4f,.29f,9.8f),c);
            Block(land,Vector3.Zero,new(14.8f,.29f,7.4f),c);
            foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})
                Round(land,new(i*6.2f,0,j*3.7f),1.2f,1.2f,.29f,c);
        }
        foreach(int i in new[]{-1,1}){
            Pine(6.7f*i,2.9f,1.45f); Pine(6.5f*i,-2.2f,2.55f); Pine(5.6f*i,-3.8f,1.65f);
            Pine(4.55f*i,-4,2.1f); Pine(5.8f*i,4,1.1f);
        }
        for(int i=0;i<95;i++){
            float x=rng.RandfRange(-6.1f,6.1f), z=rng.RandfRange(-4.5f,4.5f);
            if (Mathf.Abs(z)<3.6f && Mathf.Abs(x)<5.6f) continue;
            Round(root,new(x,.11f,z),.12f,.035f,.22f,i%4==0?"ffda83":"53905e",5);
        }
        foreach(var point in level.Points){
            var sign=Group(root,new(point.X,0,point.Z)); lights.Add(point.Id,sign);
            Round(sign,new(0,.07f,0),.48f,.4f,.13f,"fff2bf");
            Round(sign,new(0,.74f,0),.25f,0,.36f,"ffe285",5);
            Round(sign,new(0,.38f,0),0,.25f,.36f,"ffaf42",5);
            sign.AddChild(new OmniLight3D{Position=new(0,.7f,0),LightColor=new("ffbf53"),OmniRange=2,LightEnergy=1.7f});
        }
        var t=level.Target;
        beacon=Group(root,new(t.X,0,t.Z));
        Round(beacon,new(0,.16f,0),1,.86f,.32f,"555467");
        for(int i=0;i<4;i++)
            Round(beacon,new(0,.6f+i*.58f,0),.78f-i*.07f,.71f-i*.07f,.58f,i%2==0?"fff1ce":"d75943");
        Round(beacon,new(0,2.7f,0),.76f,.76f,.16f,"334457");
        lens=Round(beacon,new(0,3.12f,0),.43f,.43f,.7f,"6c8994");
        Round(beacon,new(0,3.78f,0),.71f,.06f,.67f,"bc403c");
        Round(beacon,new(0,4.22f,0),.04f,.04f,.4f,"563a41");
        Block(beacon,new(.28f,4.32f,0),new(.55f,.23f,.05f),"ffbb4b");
        Block(beacon,new(0,.57f,.745f),new(.42f,.72f,.08f),"764136");
        glow=new OmniLight3D{Position=new(0,3.23f,.5f),LightColor=new("ffcb6b"),OmniRange=7,LightEnergy=5};
        beacon.AddChild(glow);
        player=Group(root,Vector3.Zero);
        Round(player,new(0,.36f,0),.28f,.19f,.52f,"275594");
        Round(player,new(0,.72f,0),.255f,.255f,.33f,"ffd6a0");
        Round(player,new(0,.89f,0),.42f,.41f,.07f,"e97931");
        Round(player,new(0,1.01f,0),.3f,.21f,.2f,"ff9937");
        foreach(int i in new[]{-1,1}){
            Block(player,new(i*.11f,.09f,.04f),new(.15f,.18f,.26f),"453848");
            Block(player,new(i*.095f,.73f,.24f),new(.047f,.079f,.04f),"362d3c");
        }
        Block(player,new(0,.4f,-.26f),new(.33f,.36f,.14f),"ac503c");
    }

    public void Update(Progress state,bool done,Vector2 direction,float time)
    {
        player.Position=new(state.X,direction.IsZeroApprox()?0:Mathf.Abs(Mathf.Sin(time*11))*.085f,state.Z);
        if (!direction.IsZeroApprox()) player.Rotation=new(0,Mathf.Atan2(direction.X,direction.Y),0);
        foreach(var (id,sign) in lights) {
            sign.Visible=!state.Collected.Contains(id);
            sign.Rotation=new(0,time*1.6f,0);
        }
        glow.Visible=done;
        lens.MaterialOverride=Paint(done?"fff49b":"6c8994");
    }
}
