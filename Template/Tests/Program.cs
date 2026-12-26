using System;
using System.IO;
using System.Text.Json;
using System.Linq;
using IndieKit;

int count=0;
void Expect(bool ok,string test)
{
    if(!ok) throw new Exception("未通过 "+test);
    count++;
}
void Reject(Action act,string test)
{
    try { act(); }
    catch(Exception e) when(e is NewerSaveException or InvalidDataException or ArgumentOutOfRangeException or JsonException)
    { count++;return; }
    throw new Exception("未拒绝 "+test);
}
var json=File.ReadAllText("Content/level.json");
var level=Level.Parse(json);
var duplicate=level with {Points=new[]{level.Points[0],level.Points[0]}};
Reject(()=>Level.Parse(JsonSerializer.Serialize(duplicate)),"重复 ID");
Reject(()=>Level.Parse("{}"),"空配置");
var p=new Progress();
bool Finish() => p.Complete(level.Goal,level.Item,level.Points.Length,level.Reward);
Expect(!Finish(),"材料不足");
foreach(var spot in level.Points) {
    Expect(p.Collect(spot.Id,level.Item),"收集");
    Expect(!p.Collect(spot.Id,level.Item),"重复拾取");
}
Expect(Finish() && !Finish(),"唯一结算");
Expect(p.Count(level.Item)==0 && p.Count(level.Reward)==1,"背包守恒");
Reject(()=>Progress.Decode("{}"),"缺少版本");
Reject(()=>Progress.Decode(JsonSerializer.Serialize(new Progress{Version=99})),"未来版本");
var past=Progress.Decode(JsonSerializer.Serialize(new Progress{Version=0,X=3}));
Expect(past.Version==1 && past.X==0,"迁移");
Reject(()=>Preferences.Decode("{\"Effects\":200}"),"音量边界");
var dir=Directory.CreateTempSubdirectory("indie-tests-");
try {
    var store=new Storage<Progress>(dir.FullName,Progress.Decode,()=>new Progress());
    Reject(()=>store.Load(4),"槽位边界");
    Expect(store.Load(1).From==Source.New,"新档");
    store.Save(1,p);
    Expect(store.Load(1).Value.Completed.Contains(level.Goal),"重开");
    Expect(store.Load(2).From==Source.New,"槽位隔离");
    store.Save(1,new Progress());
    File.WriteAllText(store.PathFor(1),"{");
    var recovered=store.Load(1);
    Expect(recovered.From==Source.Backup && recovered.Value.Count(level.Reward)==1,"回滚");
    store.Save(1,recovered.Value);
    Expect(store.Load(1).From==Source.Current,"恢复后写入");
    File.WriteAllText(store.PathFor(2),"broken");
    Reject(()=>store.Save(2,p),"保护坏档");
    Expect(File.ReadAllText(store.PathFor(2))=="broken","原件保留");
    Reject(()=>store.Save(3,new Progress{Version=99}),"无效写入");
    Expect(!File.Exists(store.PathFor(3)),"无残留");
    var future=JsonSerializer.Serialize(new Progress{Version=42});
    File.WriteAllText(store.PathFor(1),future);
    Expect(store.Load(1).From==Source.Unreadable,"高版本主档不能回滚到旧备份");
    Reject(()=>store.Save(1,new Progress()),"阻止覆盖高版本主档");
    Expect(File.ReadAllText(store.PathFor(1))==future,"高版本档原件保留");
    Console.WriteLine($"INDIE_RULES_OK {count}");
    if(args.Contains("--stress")){
        var rng=new Random(982);
        for(int i=0;i<1000;i++){
            p=new Progress();
            for(int j=0;j<30;j++){
                p.Collect(level.Points[rng.Next(level.Points.Length)].Id,level.Item);
                Finish();
                Expect(p.Count(level.Item)+p.Count(level.Reward)*level.Points.Length==p.Collected.Count,"随机序列守恒");
            }
            if(i%20==0) {store.Save(3,p); Expect(store.Load(3).From==Source.Current,"连续写入");}
        }
        Console.WriteLine($"INDIE_STRESS_OK {count}");
    }
} finally { dir.Delete(true); }
