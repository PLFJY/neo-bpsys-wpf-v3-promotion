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

最新重录 `T-ANIMATION-AUTO-19.mkv`由脚本自动打开 v3 Designer 与 builtin `BpWindow` 的 `CharacterSwapAsSource` 行为图，执行 Delay 节点拖放、`Parallel.Branch2 → Delay.In` 连线和原生预览，并在结束时放弃图编辑。视频为 WGC 单窗原生 1280×760、FFV1/BGRA、20.934 秒，1212帧完整解码（约57.90帧/秒）。配套文件：

- `captures/validation/T-ANIMATION-AUTO-19.mkv.events.json`：事件与WGC首帧媒体时间轴。
- `captures/validation/T-ANIMATION-AUTO-19.cursor.json`：屏幕/采集窗口坐标、鼠标状态和约64Hz轨迹采样。

行为模板中的卡片名称和“打开动画编辑器”按钮未完整暴露 UIA。该步骤使用 UIA 完成可访问操作，再按窗口边界和实测控件位置以 SendInput 点击；节点拖拽和连线也由真实鼠标完成。正式视频不包含鼠标图像。

## 已验证的引导双轨采集

`T-GUIDANCE-WGC-02`用WGC分别录制后台管理窗口和builtin透明BP前台。后台原生1010×800，前台原生1440×810、FFV1/BGRA。新对局InfoBar真实入场、停留后关闭，记录退场；此后对局引导实际经过BanSur、BanHun、PickSur。两轨各有首帧媒体时间、事件与光标轨迹，视频无光标图像；完整解码和抽帧核对通过。S09/S10在`planning/ShotList.json`中使用该take的新分轨时间码。

## 启动动画与WGC刷新对照

启动素材使用真实应用进程：`startup-capture`先打开WGC显示器捕获，再启动产品，不改变后台默认1010×800窗口大小。脚本会在开录前拒绝同runtime残留实例，并在封口后正常关闭本次隔离进程。最新候选`captures/validation/T-STARTUP-11.mkv`为1920×1080 H.264、17.15秒、完整解码130帧。抽帧确认黑底→真实Splash→默认后台稳定画面；Splash动态段媒体3.45–4.50秒含55帧（平均间隔19.4ms，最大间隔66ms），全片VFR平均7.58帧/秒，低全片均值主要来自静止段没有重复填充，动态段仍有少量大间隔。视频不含指针或桌面覆盖，配套轨迹侧车。该启动片是额外候选，不接入52镜时间轴；`T-STARTUP-06`因旧实例只录到警告框，作废。

窗口录制始终用WGC HWND；启动时还没有HWND，因此使用WGC显示器源。采集器对目标HWND周期刷新以稳定透明静态窗口。`T-ANIMATION-AUTO-19`是当前自动动画操作母带：原生1280×760，完整解码1212帧/20.934秒，事件和轨迹已按WGC首帧重新校时。早期`T-ANIMATION-AUTO-14`仍是已核实的历史素材；AUTO-15误录整块桌面、AUTO-16容器截断，均作废。

启动与刷新验证均使用真实软件，没有建立虚拟显示器或使用临时WPF Demo仿制启动画面。窗口素材按原生比例独立采集，后期再放入1920×1080主画布。

## SmartBP WGC代表性验证

SmartBP 最新完整链路候选为`T-SMART-WGC-13`。真实比赛MP4在100秒处待命；SmartBP的WGC输入捕获、Paddle OCR及全流程自动识别确认后才放行播放。真实游戏源、后台、builtin赛事前台分别由独立WGC HWND录制，保留1920×1080、1010×800、1440×810原生尺寸与前台Alpha。三轨完整解码：GAME 11771/236.650秒/49.740FPS，BACKEND 13016/236.550秒/55.024FPS，FRONT 12045/233.017秒/51.692FPS。引导推进到`PickHunTalent`并识别厂长；角色应用仍重复心理学家、漏排记者。较早起录和显式GameId诊断`T-SMART-WGC-16`也无法解决错位。两次均无光标或Computer Use覆盖层，真实鼠标轨迹保留在侧车；A14只作部分可用链路验证，不代表目标阵容、全388.95秒覆盖或无误识别。动态捕获帧率低于60，没有插帧或填充重复帧。

该源录像只覆盖真实比赛的一段局部，识别出的角色/队员与宣传片指定阵容不完全一致，因此A14仍标为`partial_capture`，不能作为目标阵容的正式成片素材。`T-SMART-WGC-17`已按源录像0–388秒跑完三轨WGC采集并全片解码，仍在PickHunTalent停住且角色映射错误，作为完整源区间诊断；它不替换52镜时间轴。`T-SMART-WGC-18`前225秒诊断日志进一步显示：PickSur早期出现低置信OCR杂字，自动选角阶段把心理学家/守墓人错放一槽；稍后OCR识别回正确名单时，引导已进入锁定分配阶段，只执行了一次守墓人交换。该问题位于SmartBP识别/应用流程，未改相邻软件源码。其余失败/历史take见[Progress.md](tools/PromoCapture/Progress.md)和[AssetList.md](planning/AssetList.md)。演示用OCR模型只复制到被忽略的SMART隔离profile。

## 赛后 OCR 三轨

`T-POST-WGC-03`在一次自动化场景中分别以WGC捕获用户结算截图源、后台和builtin `GameDataWindow`。三轨均完整解码：SOURCE 1920×1080、117.184秒/6856帧；后台原生1010×800、39.484秒/2252帧；结果窗原生1440×810、FFV1/BGRA、12.984秒（解码检查见素材索引）。每轨有自己的首帧时间、`.events.json`与`.cursor.json`。OCR真实读到48行并重建5行，但姓名/角色有误识、数值有缺；输出窗实际只显示监管者统计，求生者表为空。S40/S41应按新版后台事件4.036–37.470秒和前台0.857–10.861秒取段；不沿用旧母带时间码，也不补造识别结果。

## 最新地图 BP 与角色 BP WGC 素材

Phase 2.1 的地图和角色 BP 最新候选分别为 `T-MAP-WGC-05` 与 `T-BP-WGC-07`。后台和各透明赛事前台作为原生尺寸 WGC HWND 独立采集，视频不含鼠标光标；对应真实轨迹与事件写入独立侧车。地图前台按1270×170、角色前台1440×810保存，再按比例用于1920×1080母版。素材已全片解码并检查 Alpha、状态快照及抽帧；实测动态帧率约55.96–59.45 FPS，未插帧。详细文件路径、帧率、事件时码及诊断分类见 [AssetList.md](planning/AssetList.md) 与 [Progress.md](tools/PromoCapture/Progress.md)。复采命令见 [PromoCapture README](tools/PromoCapture/README.md)。
