# neo-bpsys v3 Promo Production

> 当前制作基准：V14 MAIN-MRC 数据迁移；沿用经审阅定稿的 V13 镜头、运镜、章节与音乐 EDL。当前分镜不再沿用旧N/S视觉顺序。

- [制作摘要](planning/FinalPlanSummary.md)
- [D01–D30逐镜分镜](planning/Storyboard.md)
- [机器分镜与D镜素材/Locale轨道](planning/ShotList.json)
- [素材与补录清单](planning/AssetList.md) / [JSON索引](planning/AssetList.json)
- [Windows Motion研究与D镜应用](planning/MotionDirection.md)
- [V14 MRC导演审阅稿](planning/legacy/director-v14-mrc.html) · [V14时间轴](planning/legacy/director-v14-mrc-timeline.json) · [V13历史导演稿](planning/legacy/director-v13.html)
- [V14阵容/素材迁移表](planning/V14MrcMigration.md) · [机械师转场资产清单](planning/MechanicTransitionAssetsV14.md)
- [Remotion 正式制作工程与运行方式](tools/PromoRemotion/README.md)
- [采集工具使用](tools/PromoCapture/README.md) · [采集进度与证据](tools/PromoCapture/Progress.md)

`captures/` 与 `.capture/` 为本地媒体区，已忽略。宣传仓库提交仅包含轻量规划/索引；媒体、音乐、BPUI及解包资源不上传。

## 工程约定

工程约定

工程约定

工程约定

工程约定

工程约定

工程约定

工程约定

采集原则

- 视频采集统一使用 FFmpeg Windows Graphics Capture（WGC）。按 HWND 录独立窗口；只有启动前尚无 HWND、或需要同时包含独立弹窗的操作参考轨时才录 WGC 显示器源。
- 正常素材保持软件实际创建的窗口尺寸、比例和布局。1920×1080、60 FPS 是宣传片成片规格；素材后期按比例进入成片画布。
- WGC 视频默认不烧入系统鼠标、Codex Computer Use 光标或点击提示。脚本仍用真实鼠标执行操作，并单独输出 `.cursor.json`；`.events.json`记录操作和媒体时钟。
- 透明赛事前台单独以 WGC HWND 录制为 FFV1/BGRA。独立文件对话框等弹窗不保证出现在主 HWND 采集里，应另录弹窗窗口或使用 WGC 显示器参考轨。
- 启动动画使用真实产品：先启动 WGC 显示器采集，再启动隔离运行副本。没有仿制启动界面的 WPF Demo，也没有建立虚拟显示器。
- 正式BPUI演示按新方案使用`builtin`、用户提供的IGL与ACS2SP；旧builtin-only采集约束已被本轮明确授权替代。采集状态、有效/诊断素材和源时间码以 `planning/AssetList.md`、`planning/ShotList.json` 与 `tools/PromoCapture/Progress.md` 为准。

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

SmartBP三轨复采（先启动隔离SMART profile并使用命令返回的PID）：

```powershell
dotnet tools/PromoCapture/bin/Debug/net10.0-windows/PromoCapture.dll launch .capture/runtime/neo-bpsys-wpf.exe .capture/environments/SMART
dotnet tools/PromoCapture/bin/Debug/net10.0-windows/PromoCapture.dll scenario T-SMART <PID> .capture/environments/SMART "E:\_PersonalStuff\ASG\bpsys\OBS-2026-02-28 22-30-48.mp4" 170 60 captures/validation/T-SMART-WGC-XX
```

该Scenario分别创建/捕获真实视频源、SmartBP后台和builtin前台HWND；更换take编号，保留全轨，不要覆盖已录媒体。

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

SmartBP三路素材始终使用独立WGC HWND：真实游戏源1920×1080、后台1010×800、builtin透明赛事前台1440×810均保留原生大小/比例；启动动画因Splash出现前没有窗口HWND，才采用进程启动前已开始的WGC显示器捕获。没有建立虚拟显示器或用临时WPF Demo仿制启动画面。SmartBP当前最长有效区间为`T-SMART-WGC-21`，从真实比赛录像源170秒播放到源388.949秒。三轨全片解码：GAME 16090帧/295.250秒/54.496FPS，BACKEND 16711帧/295.384秒/56.574FPS，FRONT 16133帧/292.650秒/55.127FPS；前台BGRA的Alpha抽样为0–255。44组同步快照的四人映射保持心理学家、守墓人、机械师、记者，监管者厂长；源234.87秒进入Game 2下半规则配置的最后引导动作PickHunTalent；抽帧确认真实游戏阶段及builtin前台角色入场。视频抽帧没有系统/Codex指针或点击覆盖层，真实操作的坐标与动作分别记录在每轨`.cursor.json`及`.events.json`。游标轨迹采样约57.96/60.07/61.56Hz，三路的媒体零点略有偏移，剪辑应按各自首帧共享单调时钟对齐。动态帧率低于60，没有插帧或CFR填充重复帧。

`T-SMART-WGC-21`覆盖用户录像剩余170–388.949秒，SmartBP抵达规则末步PickHunTalent；源388秒（文件时长388.949秒）仍在对局中，无结算画面，不覆盖后续天赋、整局或赛后识别；源录像阵容也不是指定的宣传赛阵容，A14仍标为`partial_capture`。S20–S24现使用它作真实局部镜头候选，S23/S24只表达猎手阶段与前台真实结果。较短`T-SMART-WGC-19/20`及此前`T-SMART-WGC-13/16/17/18`保留为前版/诊断；T17覆盖全源区间但映射有误，T18用于定位OCR错槽问题。没有改相邻软件源码。各take路径/抽帧时间/帧率和有效状态见[AssetList.md](planning/AssetList.md)与[Progress.md](tools/PromoCapture/Progress.md)；演示用OCR模型只复制到Git忽略的SMART隔离profile。

## 赛后 OCR 三轨

`T-POST-WGC-03`在一次自动化场景中分别以WGC捕获用户结算截图源、后台和builtin `GameDataWindow`。三轨均完整解码：SOURCE 1920×1080、117.184秒/6856帧；后台原生1010×800、39.484秒/2252帧；结果窗原生1440×810、FFV1/BGRA、12.984秒（解码检查见素材索引）。每轨有自己的首帧时间、`.events.json`与`.cursor.json`。OCR真实读到48行并重建5行，但姓名/角色有误识、数值有缺；输出窗实际只显示监管者统计，求生者表为空。S40/S41应按新版后台事件4.036–37.470秒和前台0.857–10.861秒取段；不沿用旧母带时间码，也不补造识别结果。

## 最新地图 BP 与角色 BP WGC 素材

Phase 2.1 的地图和角色 BP 最新候选分别为 `T-MAP-WGC-05` 与 `T-BP-WGC-07`。后台和各透明赛事前台作为原生尺寸 WGC HWND 独立采集，视频不含鼠标光标；对应真实轨迹与事件写入独立侧车。地图前台按1270×170、角色前台1440×810保存，再按比例用于1920×1080母版。素材已全片解码并检查 Alpha、状态快照及抽帧；实测动态帧率约55.96–59.45 FPS，未插帧。详细文件路径、帧率、事件时码及诊断分类见 [AssetList.md](planning/AssetList.md) 与 [Progress.md](tools/PromoCapture/Progress.md)。复采命令见 [PromoCapture README](tools/PromoCapture/README.md)。
