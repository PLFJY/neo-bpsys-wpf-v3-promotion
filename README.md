# neo-bpsys PromoCapture

这是 neo-bpsys 第五人格赛事导播系统宣传片的独立采集工程。当前阶段用于产品操作与真实前台素材采集；不会修改相邻的 neo-bpsys 主仓库。

## 采集原则

- 视频采集统一使用 FFmpeg Windows Graphics Capture（WGC）。按 HWND 录独立窗口；只有启动前尚无 HWND、或需要同时包含独立弹窗的操作参考轨时才录 WGC 显示器源。
- 正常素材保持软件实际创建的窗口尺寸、比例和布局。1920×1080、60 FPS 是宣传片成片规格；素材后期按比例进入成片画布。
- WGC 视频默认不烧入系统鼠标、Codex Computer Use 光标或点击提示。脚本仍用真实鼠标执行操作，并单独输出 `.cursor.json`；`.events.json`记录操作和媒体时钟。
- 透明赛事前台单独以 WGC HWND 录制为 FFV1/BGRA。独立文件对话框等弹窗不保证出现在主 HWND 采集里，应另录弹窗窗口或使用 WGC 显示器参考轨。
- 启动动画使用真实产品：先启动 WGC 显示器采集，再启动隔离运行副本。没有仿制启动界面的 WPF Demo，也没有建立虚拟显示器。
- 正式 BPUI 演示使用软件内置 `builtin` 包。采集状态、有效/诊断素材和源时间码以 `planning/AssetList.md`、`planning/ShotList.json` 与 `tools/PromoCapture/Progress.md` 为准。

## 构建与运行

在 Windows 工作区，先构建采集工具：

```powershell
dotnet build tools/PromoCapture/PromoCapture.csproj
```

启动隔离软件副本（程序文件及演示数据位于被 Git 忽略的 `.capture/`）：

```powershell
dotnet tools/PromoCapture/bin/Debug/net10.0-windows/PromoCapture.dll launch .capture/runtime/neo-bpsys-wpf.exe .capture/environments/MAIN
```

复制命令返回的 PID，运行自动 Designer/动画节点场景：

```powershell
dotnet tools/PromoCapture/bin/Debug/net10.0-windows/PromoCapture.dll scenario T-ANIMATION-AUTO <PID> .capture/environments/MAIN captures/validation/T-ANIMATION-AUTO.mkv
```

启动动画命令为：

```powershell
dotnet tools/PromoCapture/bin/Debug/net10.0-windows/PromoCapture.dll startup-capture .capture/runtime/neo-bpsys-wpf.exe .capture/environments/MAIN captures/validation/T-STARTUP.mkv 16
```

不要覆盖已存在的采集文件；每次采集使用新的 take 文件名。`captures/validation/`、`.capture/`和媒体输出均由 `.gitignore` 排除。

## 已验证的自动动画采集

`T-ANIMATION-AUTO-14.mkv`由脚本自动打开 v3 Designer 与 builtin `BpWindow` 的 `CharacterSwapAsSource` 行为图，执行 Delay 节点拖放、`Parallel.Branch2 → Delay.In` 连线和原生预览，并在结束时放弃图编辑。视频为 WGC 单窗原生 1280×760、FFV1/BGRA、21.567 秒、60/1 帧率，已完整解码并目视抽帧核对。配套文件：

- `captures/validation/T-ANIMATION-AUTO-14.mkv.events.json`：事件与媒体时间轴。
- `captures/validation/T-ANIMATION-AUTO-14.cursor.json`：屏幕/采集窗口坐标、鼠标状态和轨迹采样。

行为模板中的卡片名称和“打开动画编辑器”按钮未完整暴露 UIA。该步骤使用 UIA 完成可访问操作，再按窗口边界和实测控件位置以 SendInput 点击；节点拖拽和连线也由真实鼠标完成。正式视频不包含鼠标图像。

## 已验证的引导双轨采集

`T-GUIDANCE-WGC-01`用WGC分别录制真实后台管理窗口和builtin透明BP前台。后台素材为原生1010×800；前台为1440×810、FFV1/BGRA，Alpha抽样范围0–255。事件侧车记录InfoBar出现/关闭及BanSur、BanHun、PickSur状态；BASE和FRONT各有匹配的事件与光标轨迹文件，并通过单调时钟起点对齐。S09/S10在`planning/ShotList.json`中使用该take的分轨源时间。

## 启动动画与WGC刷新对照

启动素材使用真实应用进程：`startup-capture`先打开WGC显示器捕获，再启动产品，不改变后台默认1010×800窗口大小。最新候选`captures/validation/T-STARTUP-05.mkv`为1920×1080 H.264、17.25秒、95帧，已完整解码及抽帧；显示黑底、原生Splash和稳定后台，未看到桌面或光标叠层。平均约5.51帧/秒，保留为候选、不视为60FPS母带，也不接入当前52镜时间轴；相关`.events.json`、`.cursor.json`已列入A27。

窗口录制始终用WGC HWND；启动时还没有HWND，因此使用WGC显示器源。WGC窗口刷新对照发现，关闭RedrawWindow/DwmFlush后，窗口素材虽保持原生1280×760，却无法完整封口；采集器默认继续刷新窗口。无刷新诊断曾触发源选择分支错误、误捕获桌面；该错误已修复，`T-ANIMATION-AUTO-15`作废。修复后的`T-ANIMATION-AUTO-16`为正确WGC HWND画面，但仅143帧且容器截断，也只作诊断。已核对的动画母带仍为刷新开启的`T-ANIMATION-AUTO-14.mkv`。

启动与刷新验证均使用真实软件，没有建立虚拟显示器或使用临时WPF Demo仿制启动画面。窗口素材按原生比例独立采集，后期再放入1920×1080主画布。

## SmartBP WGC代表性验证

`T-SMART-WGC-10`将真实比赛MP4停在指定偏移，待SmartBP的WGC输入捕获和自动识别确认启动后才放行播放；后台与builtin赛事前台由两路独立WGC HWND录制。后台原生1010×800、前台1440×810，分别生成事件与鼠标轨迹侧车，视频均不烘焙系统/Codex光标。后台153.984秒、8758帧及前台149.300秒、8338帧均完整解码，平均56.876/55.847帧/秒。抽帧核对可见真实游戏选择画面、后台识别状态及前台阵容变化。隔离比赛引导从BanSur推进到DistributeChara，证明OCR/自动应用/引导联动在这段素材上工作。

该源录像只覆盖真实比赛的一段局部，识别出的角色/队员与宣传片指定阵容不完全一致，因此A14仍标为`partial_capture`，不能作为目标阵容的正式成片素材。`T-SMART-17`是无新版游标侧车的历史验证；`T-SMART-WGC-06/08/09`是失败或未完整推进的诊断片，详见[Progress.md](tools/PromoCapture/Progress.md)和[AssetList.md](planning/AssetList.md)。演示用OCR模型只复制到被忽略的SMART隔离profile；没有改动主程序或相邻源码仓库。

## 赛后 OCR 三轨

`T-POST-WGC-02`在一次自动化场景中分别以WGC捕获用户结算截图源、后台和builtin `GameDataWindow`。后台原生1010×800，结果窗原生1440×810/FFV1-BGRA；三轨各有`.events.json`与`.cursor.json`，并以事件时间戳关联。真实OCR读到48行文本并重建5行角色数据，但姓名/角色有误识，部分数值为空，结果窗当前只显示监管者统计，求生者表为空。S40展示真实识别进度，S41只快速呈现实际可见的监管者数据；资产仍标为部分可用。
