# IndieKit · 治愈养成与探索游戏开发框架

**Godot 4.8 .NET · C# · Apple Silicon macOS · [MIT](LICENSE)**

IndieKit 为想做治愈系养成、冒险与开放世界游戏的独立开发者提供一个可运行的起点。它沿用《潮汐小院》的工程实践，把规则、场景和数据分开，配好项目生成器、自动测试、打包脚本和中文 AI 开发提示词。

![星灯台实机画面，橙色帽子的角色在海岛上收集三枚灯芯](验证/start.png)

示例《星灯台》只有一座小岛。用 WASD 移动，靠近金色灯芯按 E，收集三枚后在灯塔前交付。灯塔亮起时会结算徽章并保存进度。[查看完成画面](验证/complete.png)

## 先跑起来

在 Apple Silicon Mac 上准备 Python 3.11 或更高版本、Git 和 macOS 命令行开发工具。首次安装需要联网。

```bash
git clone https://github.com/lvpengfei1996ok/IndieKit.git
cd IndieKit
python3 setup.py
bash Template/Tools/dev.sh doctor
bash Template/Tools/dev.sh run
```

安装脚本会校验下载摘要，将 Godot 4.8 stable .NET 和 .NET SDK 10.0.405 放在仓库旁的隐藏目录 `.indie-tools`。系统 SDK 保持原样。若要导出本机试玩包，运行 `python3 setup.py --export`，额外下载约 1.2 GB 的导出模板和对应运行时包。

## 创建自己的游戏

双击「创建新游戏.command」，或在仓库根目录运行以下命令。

```bash
python3 create.py CloudPost "云上邮局" --git --check
cd ../CloudPost
bash Tools/dev.sh run
```

生成器会复制示例和测试，设置独立的包名、工程名和存档目录，并拒绝覆盖已有目录。可用 `--parent` 指定上级目录。若项目离开工具目录所在的上方三层，请将 `INDIE_TOOLS` 设为工具目录的绝对路径。

第一个练习是在 [level.json](Template/Content/level.json) 的 Points 数组中新增一个有唯一 Id 的点位，再运行 `bash Tools/dev.sh check`。场景会增加一枚灯芯，任务所需的数量也会跟着变化。

## 可以复用什么

| 模块 | 内容 |
| --- | --- |
| [Core](Template/Core) | 物品计数、收集去重、任务结算、三个存档槽、备份恢复和版本校验 |
| [Runtime](Template/Runtime) | 输入映射、移动、音频分组和静音设置 |
| [Game](Template/Game) | 程序化 3D 小岛、角色、交互和中文 HUD |
| [Tests](Template/Tests) | 纯 C# 规则测试、异常输入、存档兼容和随机操作测试 |
| [Tools](Template/Tools) | 构建、引擎场景检查、实机截图、Mac ARM64 本地导出 |
| [协作规范](Template/AGENTS.md) · [设计记录](Template/Docs/设计.md) · [12 组提示词](Template/Prompts/提示词库.md) | 从立项、玩法原型到性能巡检和发布前复测 |

当前版本提供单机基础系统与一个收集任务。完整养成经济、多区域世界加载、联机、Steam 接入和其他平台的发行流程仍需按项目实现。仓库不包含《潮汐小院》的游戏源码、角色、地图或音轨。

## 验证与打包

在仓库根目录运行。测试会使用独立的存档目录。编辑器导入需要本地端口权限，截图需要图形桌面。

```bash
python3 verify.py                    # 生成器和目录隔离
python3 verify.py --build            # 用临时工程运行完整检查和二次构建
bash Template/Tools/dev.sh proof     # 截取开始与完成画面
python3 setup.py --export            # 首次导出前安装模板
bash Template/Tools/dev.sh export    # 导出、独立启动并复验开发构建
```

[工程说明](Template/README.md) 介绍了更多命令和各模块的修改入口。场景测试通过模拟输入和设置角色位置来检查交互，截图使用静音驱动。发布前请在目标设备上进行实际游玩和音频测试。

## 许可

框架源码、文档和原创示例使用 [MIT 许可证](LICENSE)。新建工程会保留框架的许可声明。

[Font.bytes](Template/Assets/Font.bytes) 是 ZCOOL KuaiLe 字体，版权归 The ZCOOL KuaiLe Project Authors，采用 [SIL Open Font License 1.1](Template/Assets/ZCool-OFL.txt)。Godot、.NET SDK 与运行时由安装脚本独立下载，沿用各自的许可。
