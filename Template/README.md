# 星灯台

这是独立的 Godot 4.8 .NET 游戏工程。可直接重写示例关卡和玩法。源码、测试和命令均随项目提供。

## 启动

Apple Silicon Mac 上双击「试玩游戏.command」或「打开编辑器.command」。前者先构建再运行，后者以英文编辑器启动，游戏界面仍为中文。编辑器的 C# 调试可使用 Rider 或 VS Code 打开 BeaconDemo.sln。默认依赖上级目录中的 .indie-tools，可用 INDIE_TOOLS 指向它的绝对路径。

WASD 或方向键移动，靠近金色灯芯按 E 或空格拾取，集齐后到灯塔旁按 E。交互成功时自动保存。F5 手动保存，F9 恢复上次进度，Tab 保存并循环切换三个槽位，M 切换静音，Esc 暂停移动和交互。Mac 可配合 Fn 键。纯移动后退出前按 F5。如要重玩，请切换到未完成的槽位。

## 终端命令

在当前目录运行 `bash Tools/dev.sh 模式`。默认模式是 check。

| 模式 | 用途 |
|---|---|
| doctor | 核对 SDK、引擎和必需文件 |
| build | 锁定依赖构建 Debug 并导入资源 |
| run / editor | 构建并启动游戏 / 编辑器 |
| test | 纯 C# 规则、异常输入、迁移和备份读写 |
| check | 构建、规则测试、Godot 无窗口场景检查 |
| full | check 加 1000 轮固定种子的随机操作和反复存档 |
| proof | check 加 Metal 窗口实机截图，使用 Dummy 静音驱动 |
| export | full 加 ARM64 本地导出、独立无窗口启动和导出后再编译 |

日志和截图在终端显示的 .work 子目录。每次导出使用新的 Builds/macOS.* 文件夹。CI 可执行 `bash Tools/dev.sh full`，需要同版 macOS 工具和编辑器本地端口权限。检查以退出码和通过标记共同判定。场景检查会注入方向动作并直接设置角色位置来验证交互，未模拟完整寻路。正式导出不编译调试检查。

## 修改路径

| 入口 | 怎样复用 |
|---|---|
| Core/Progress.cs | 无引擎依赖的物品计数、收集去重与单次任务结算。Level 和 Spot 是当前示例的关卡格式 |
| Core/Storage.cs | 三槽位泛型存储，主档与备份，临时写入、校验和替换。替换数据类型时提供反序列化校验与默认值工厂 |
| Runtime/Controls.cs | 动作映射与归一化移动。可在项目设置预定义同名 InputMap 以覆盖默认键 |
| Runtime/Sound.cs | Music、Ambience、Effects 三条总线，静音与分组音量，两个程序生成的反馈音效。没有内置音乐和环境音轨 |
| Content/level.json | 新增一行带唯一 Id、X、Z 的点位就会改变收集目标数量。位置范围 −6 至 6、−3.5 至 3.5。避开灯塔和其他目标 |
| Game/Island.cs | 场景、角色和灯塔的程序化模型与画面表现，可用 GLB 实例逐步替换 |
| Game/Main.cs | 输入、交互、HUD 和进度的连接点。换题材先改这里，再换关卡和模型 |
| Tests/Program.cs、Game/Checks.cs | 规则检查与引擎流程检查。更换主循环时同步调整断言 |
| Docs/设计.md、Prompts/提示词库.md | 写下玩法假设，挑一条任务交给 Codex，按结果更新设计记录 |

开发存档位于 Godot 的 user://Development，发行目录是 user://Profiles。查看 project.godot 的 config/custom_user_dir_name 可找到对应的 ~/Library/Application Support 子目录。每个工程的目录名独立，改游戏标题时保留此标识。验证另设临时 HOME 和 Checks。存档格式为本示例自有的版本 1，支持示例 V0 升级，不读取《潮汐小院》的玩家档。

## 工程维护

- 已固定 SDK 和 Godot 版本。开发用 packages.lock.json，发布锁在 .work，避免两种模式互相改写。添加第三方依赖前，把所需包放到独立工具目录的 feed，或设置 INDIE_FEED 指向自己的本地源。用 Bash 执行 `source Tools/env.sh` 加载环境，再用 `dotnet restore BeaconDemo.csproj --force-evaluate` 更新锁文件，核对差异后复验。
- 自动化导入指定英文界面，避开本机中文编辑器初始化时的消息队列错误。游戏内字体随包附带，资源 Assets/Font.bytes 为 ZCOOL KuaiLe，许可见 Assets/ZCool-OFL.txt。
- 准备对外发布时更换示例名称、Bundle ID 和图标，同步 project.godot 及 export_presets.cfg 中的版本，复查第三方授权、签名、公证和新机器安装。目前只配置了 Apple Silicon 本地试玩导出。
