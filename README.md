<div align="center">

# IndieKit

**治愈养成与探索游戏开发框架** · Godot 4.8 .NET · C# · Apple Silicon Mac

简体中文　·　[English](README.en.md)　·　[快速上手](#快速上手)　·　[技术架构](#技术架构)　·　[MIT](LICENSE)

**《潮汐小院》V0.65**　点击动图观看原声实机视频 · [影像说明](docs/media/README.md)

</div>

<table>
<tr>
<td width="50%"><a href="https://raw.githubusercontent.com/lvpengfei1996ok/IndieKit/main/docs/media/farm.mp4"><img src="docs/media/farm.webp" width="100%" alt="戴草帽的主角在菜畦里浇水"></a></td>
<td width="50%"><a href="https://raw.githubusercontent.com/lvpengfei1996ok/IndieKit/main/docs/media/dinosaur.mp4"><img src="docs/media/dinosaur.webp" width="100%" alt="骑着翼龙飞越雾羽岛的棕榈林"></a></td>
</tr>
<tr>
<td valign="top"><strong>农场</strong>　<a href="https://raw.githubusercontent.com/lvpengfei1996ok/IndieKit/main/docs/media/farm.mp4">▶ 7.8 秒 · MP4</a><br>浇水、摘番茄，再抱起南瓜。留意水滴落地时叶片的回弹。</td>
<td valign="top"><strong>恐龙伙伴</strong>　<a href="https://raw.githubusercontent.com/lvpengfei1996ok/IndieKit/main/docs/media/dinosaur.mp4">▶ 16.8 秒 · MP4</a><br>在雾羽岛喂食，回巢看幼龙破壳，再骑着长大的伙伴穿过空中圆环。</td>
</tr>
<tr>
<td width="50%"><a href="https://raw.githubusercontent.com/lvpengfei1996ok/IndieKit/main/docs/media/aquarium.mp4"><img src="docs/media/aquarium.webp" width="100%" alt="潜水员伸手投喂，水母和鱼群游近"></a></td>
<td width="50%"><a href="https://raw.githubusercontent.com/lvpengfei1996ok/IndieKit/main/docs/media/patisserie.mp4"><img src="docs/media/patisserie.webp" width="100%" alt="两位客人在红白遮阳伞下享用蛋糕和饮料"></a></td>
</tr>
<tr>
<td valign="top"><strong>水族馆</strong>　<a href="https://raw.githubusercontent.com/lvpengfei1996ok/IndieKit/main/docs/media/aquarium.mp4">▶ 10.5 秒 · MP4</a><br>穿过玻璃隧道，抬头看鲸鲨。换上潜水服，伸手喂食，看鱼群靠过来。</td>
<td valign="top"><strong>甜品店</strong>　<a href="https://raw.githubusercontent.com/lvpengfei1996ok/IndieKit/main/docs/media/patisserie.mp4">▶ 12.1 秒 · MP4</a><br>沿着红白雨篷往上看。两位客人在露台入座，等蛋糕上桌后一起举杯。</td>
</tr>
</table>

## 听汐音说话 · 千问 Qwen3-TTS

<table>
<tr>
<td width="44%"><a href="https://raw.githubusercontent.com/lvpengfei1996ok/IndieKit/main/docs/media/xiyin.mp4"><img src="docs/media/xiyin.webp" width="100%" alt="鲛歌城的守门人汐音收下海珠，向玩家道谢"></a></td>
<td><strong>“这颗海珠真漂亮，我会把它珍藏起来。谢谢你！”</strong><br><br>留意汐音说“谢谢你”前的停顿和收嘴。这个角色用千问 Qwen3-TTS VoiceDesign 在本地试音，再用 Base 模型录制。游戏播放预录台词，按每 25 毫秒采样一次的开合数据驱动嘴型。<br><br><a href="https://raw.githubusercontent.com/lvpengfei1996ok/IndieKit/main/docs/media/xiyin.mp4">▶ 听汐音道谢 · 5.9 秒中文原声</a>　·　<a href="docs/field-notes/craft.md">配音制作与嘴型同步</a></td>
</tr>
</table>

IndieKit 把《潮汐小院》开发中反复用到的做法整理成一套可运行的工程。你可以先搭出一小片可探索的世界，让角色走动、拾取、交付，再逐步换上自己的模型、动作和声音。项目生成器、存档、回归测试和本地打包脚本都随源码提供。

## 《潮汐小院》开发手册

| 从一个具体问题开始 | 实现与复验 |
| --- | --- |
| [最后一份甜品该给谁？](docs/field-notes/gameplay.md) | 育种与蜂箱、钓鱼与展缸、恐龙伙伴、双层餐厅与四地分店。用状态流转图拆解预留、结算与存档迁移 |
| [怎样让角色说话时也有表情？](docs/field-notes/craft.md) | 模型细分、七类材质、手势优先级、中文试音与补录、空间声像和嘴型同步 |
| [为什么平均 60 帧还会卡？](docs/field-notes/hardware.md) | 开发机与工具版本、农场七轮实测、声音预读、转镜遮挡与性能记录表 |

手册记录了 V0.39 至 V0.64.1 的实践。完成下方环境安装后，在仓库根目录执行 `bash examples/check.sh`，可验证[玩法规则](examples/gameplay/Rules.cs)、[人声定位](examples/gameplay/VoiceMix.cs)与[台词检查工具](examples/voice/voice.py)。这些示例独立运行，生成新项目时不会自动加入。

<details>
<summary>往期影像 · 初遇风芽岛、老码头和鲸骑 · V0.26–V0.38</summary>

![《潮汐小院》实机动图，风芽岛的清晨，芽芽和送信的伙伴在菜园相遇](docs/media/garden.webp)

<table>
<tr>
<td width="50%"><img src="docs/media/harbor.webp" alt="老码头旁的船收起帆布，露出甲板上的角色"></td>
<td width="50%"><img src="docs/media/whale.webp" alt="角色骑着星澜绕过海底宫殿，鲸尾摆动，鞍带贴着背部起伏"></td>
</tr>
<tr>
<td><strong>老码头 · 场景美术</strong><br>红白船身、金色星标和浅水倒影标出靠岸的位置。帆布收起后，甲板上的角色进入视野。</td>
<td><strong>星澜 · 建模与动作</strong><br>沿着鲸背的星纹看向尾鳍。转弯时，鞍带贴着背部起伏，骑手的姿态也随之变化。</td>
</tr>
</table>

**戴上耳机听一段。** [原声短片](https://raw.githubusercontent.com/lvpengfei1996ok/IndieKit/main/docs/media/tide-garden.mp4)保留了角色配音、环境和动作音效，录制时关掉了背景音乐。

| 时间 | 听什么、看什么 |
| --- | --- |
| 00:00 | 汐音和珊萝先后开口。留意语气、表情和珊萝手里的小锤。 |
| 00:10 | 骑上星澜，镜头从金色穹顶转向水下光环。 |
| 00:15 | 从码头走进午市，水边的声音渐渐换成摊主的叫卖。 |
| 00:25 | 汽笛响起，车轮声接上节拍，蒸汽沿着弯道散开。 |

</details>

> **展示范围**　以上画面和声音来自独立游戏《潮汐小院》。仓库提供通用框架和最小交互场景，游戏本体、角色模型、地图及音频源文件由作者保留。首次运行会打开框架的测试场景。

## 快速上手

### 1. 准备开发环境

使用 Apple Silicon Mac。终端中执行以下命令，确认架构为 `arm64`、Python 为 **3.11 或更高版本**，并且可以找到 Git 和 Apple 命令行开发工具。

```bash
uname -m
python3 --version
git --version
xcode-select -p
```

若缺少命令行工具，运行 `xcode-select --install`。需要更新 Python 时可使用 [Python macOS 安装包](https://www.python.org/downloads/macos/)。

### 2. 下载框架并检查环境

```bash
git clone https://github.com/lvpengfei1996ok/IndieKit.git
cd IndieKit
python3 setup.py
bash Template/Tools/dev.sh doctor
```

首次安装需要联网。脚本校验下载文件后，把工具装到与仓库同级的隐藏目录 `.indie-tools`，保留系统 SDK。检查结果应包含 `4.8.stable.mono` 和 `10.0.405`。

### 3. 创建第一个独立工程

在 **IndieKit 根目录**执行。也可以在访达双击「创建新游戏.command」。

```bash
python3 create.py CloudPost "云上邮局" --git --check
cd ../CloudPost
bash Tools/dev.sh run
```

`CloudPost` 是目录和工程代号，`云上邮局` 是显示名。`--git` 初始化独立仓库，`--check` 在首次启动前完成构建、规则测试和场景检查。看到 `INDIE_RULES_OK` 和 `INDIE_SCENE_OK` 即表示两组检查通过。已有目录会被保留，请换一个代号。

用 **WASD / 方向键**移动，靠近目标按 **E / 空格**拾取，集齐后回到交付点。按 **M** 切换静音，**Esc** 暂停，**F5 / F9** 存取进度，**Tab** 切换三个存档槽。Mac 功能键可能需要同时按住 Fn。

### 4. 改一处配置，看到四个目标

以下操作都在 **CloudPost** 目录内进行。退出游戏，打开 `Content/level.json`，把 `Points` 数组替换为下面四项，保留其余字段。

```json
[
  { "Id": "cove",    "X": -4.6, "Z":  1.4 },
  { "Id": "hill",    "X": -2.8, "Z": -2.1 },
  { "Id": "pier",    "X":  4.7, "Z":  0.3 },
  { "Id": "orchard", "X":  2.5, "Z":  2.0 }
]
```

```bash
bash Tools/dev.sh full
bash Tools/dev.sh run
```

切到未使用的存档槽，确认目标数从 **3** 变为 **4**。新点位在出生点右侧。旧存档通过 `Id` 识别已经拾取的物品，所以移动点位时保留原 ID。坐标范围是 X ±6、Z ±3.5。

### 5. 接入自己的美术和声音

| 想改什么 | 从这里开始 | 怎样验收 |
| --- | --- | --- |
| 光照、配色和相机 | [Island.Build](Template/Game/Island.cs) | 固定镜头，比较角色轮廓和目标的辨识度。 |
| 角色和道具建模 | 将 GLB 放入 `Assets/`，在 `Island.Build` 中实例化并挂到对应节点，保留 `Island.Update` 的位置更新。 | 对齐脚底原点和朝向，走到边界、转身、靠近交付点。 |
| 音效和混音 | [Sound.Click](Template/Runtime/Sound.cs) 提供拾取及交付反馈。将自己的音频流接入 `Effects`、`Ambience` 或 `Music`。 | 连续拾取、静音再重开。完成过的任务不应重播领奖音。 |

用 `bash Tools/dev.sh editor` 打开编辑器。运行 `bash Tools/dev.sh proof` 会在终端所示的 `.work/` 子目录保存开始和完成两张截图。截图检查使用静音驱动，试听请运行 `bash Tools/dev.sh run`。

### 6. 导出本机试玩包

假设两个目录仍然并排放置，从 **CloudPost** 运行以下命令。首次导出会额外下载约 1.2 GB 的模板及匹配的运行时。

```bash
python3 ../IndieKit/setup.py --export
bash Tools/dev.sh export
```

导出脚本会执行完整回归、生成 `Builds/macOS.*/CloudPost.app`、无窗口启动成品，再复验开发构建。当前目标为本机 ARM64 试玩，对外发行还需处理签名、公证和目标设备测试。

## 技术架构

![输入映射和关卡数据进入 Main，由它协调进度、存储、场景和声音。底部是独立的规则测试、场景检查与构建脚本。](docs/architecture.svg)

以一次拾取为例，[Main.Interact](Template/Game/Main.cs) 确认距离，[Progress.Collect](Template/Core/Progress.cs) 按 ID 去重。只有状态改变时才触发声音与[存档写入](Template/Core/Storage.cs)，下一帧场景与界面读取同一份进度。规则层不引用 Godot，可以单独测试。

| 在生成的工程里运行 | 覆盖范围 |
| --- | --- |
| `bash Tools/dev.sh test` | [纯 C# 规则](Template/Tests/Program.cs)、存档迁移、损坏恢复、高版本保护 |
| `bash Tools/dev.sh check` | 构建、规则和 [Godot 无窗口交互检查](Template/Game/Checks.cs) |
| `bash Tools/dev.sh full` | 加跑 1,000 轮固定种子的随机操作和反复写档 |
| `bash Tools/dev.sh proof` | 有窗口运行并截取两张实机画面 |

<details>
<summary><strong>常见问题</strong></summary>

- **找不到 SDK 或引擎**　先回到框架根目录运行 `python3 setup.py`。若把新工程移到了其他地方，请在终端执行 `export INDIE_TOOLS="/工具目录的绝对路径/.indie-tools"`，再运行 `doctor`。
- **场景检查卡在导入阶段**　查看终端显示的日志目录中的 `import.log`。Godot 编辑器需要本机通信端口，截图还需要可用的图形桌面。
- **读档后看不到变化**　切换到空槽再试。开发、自动检查和导出包分别使用 `Development`、`Checks` 和 `Profiles`，不会共享进度。

</details>

[工程手册](Template/README.md) · [设计记录](Template/Docs/设计.md) · [12 组开发提示词](Template/Prompts/提示词库.md) · [协作规范](Template/AGENTS.md)

## 许可

框架源码、文档和架构图采用 [MIT](LICENSE)。[《潮汐小院》展示影像及录音](docs/media/README.md)由作者保留权利。随工程附带的 ZCOOL KuaiLe 字体采用 [SIL OFL 1.1](Template/Assets/ZCool-OFL.txt)。
