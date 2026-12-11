# PromoCapture

> 当前制作基准：V14 MAIN-MRC迁移沿用经审阅定稿的V13，D01–D30、96.016667秒；逐镜操作与来源见[ShotList](../../planning/ShotList.json)及[素材/补录索引](../../planning/AssetList.md)。本页旧S/N编号只作为历史take证据，不代表当前视觉顺序。BPUI包含builtin、IGL、ACS2SP；包、媒体和侧车留本地。


Phase 2.2实际采集与索引已完成，有限素材问题见 `Progress.md`。成片规格为 **1920×1080、60 FPS**；窗口素材保持原生尺寸和比例。

工具、开发插件及配置只属于宣传片工程。软件源码仍来自相邻仓库；采集构建在 `.capture/runtime`，数据在 `.capture/environments/<context>`，录屏和截图将放在 `captures/`，均被 Git 忽略。

## 独立构建

```powershell
pwsh -File tools/PromoCapture/BuildIsolated.ps1
dotnet run --project tools/PromoCapture -- environment
dotnet run --project tools/PromoCapture -- launch .capture/runtime/neo-bpsys-wpf.exe .capture/environments/MAIN
dotnet run --project tools/PromoCapture -- scenario T-STARTUP .capture/runtime/neo-bpsys-wpf.exe .capture/environments/STARTUP captures/validation/T-STARTUP-02.mkv 14
```

构建脚本只在本工程忽略目录生成 `AppConstants.cs` 副本及 MSBuild overlay，将 AppData、Documents、Temp 三个路径改到 `NEO_PROMO_DATA_ROOT`。不修改相邻仓库源码。采集构建没有设置根目录会拒绝初始化路径。自动更新在 Preview 配置下不启动；内置插件稍后按场景显式准备。

## 当前诊断命令

```powershell
dotnet run --project tools/PromoCapture -- inspect <PID>
dotnet run --project tools/PromoCapture -- close <PID>
dotnet run --project tools/PromoCapture -- restart <PID> .capture/runtime/neo-bpsys-wpf.exe .capture/environments/MAIN
```

`inspect` 输出实际 UIA3 控件树、AutomationId、名称和屏幕坐标；不要从 XAML 名字猜定位。`launch`会校验采集runtime隔离标记和Core哈希；`restart`先正常关闭旧进程，再用同一隔离数据根重开。`T-STARTUP`先启动黑底WGC显示器录制，再启动隔离软件进程；窗口使用产品默认尺寸并收录原生启动动画。录制持续时间从启动进程时计算，启动窗口出现后只临时置顶，录制结束恢复原置顶状态；封口后通过正常退出流程关闭本次启动进程。开录前会检查是否已有同runtime进程，若有则拒绝录制，避免只捕获“程序已在运行”提示。`close`和`restart`只自动确认产品明确标为“是否确认退出”或英文等价文案的对话框；遇到其他保存或模态对话框会报告并停止，不强制杀进程。

`click <PID> id|button|content|name <value> [double]` 采用精确查找；`click-window <PID> <HWND> <selector> <value> [double]`用于多窗口应用；`button` 避免同名Button/Text歧义，`content`用于导航条内无独立AutomationId的文字，重复匹配会拒绝点击。`pointer X Y durationMs [smooth|linear|easeInOutCubic]`、`click-point X Y`、`double-click-point X Y`、`drag durationMs X,Y X,Y [...]`、`key <virtual-key> [...]`、`text <literal>` 和 `scroll <delta>`提供物理鼠标与键盘操作。窗口可用`place`/`place-window`调整；`activate-window`激活指定HWND。

## 录制链路开发验证

```powershell
dotnet run --project tools/PromoCapture -- capture-check <PID> 6 captures/validation/CAPTURE-CHECK-01.mkv
dotnet run --project tools/PromoCapture -- screenshot <PID> captures/screenshots/backend.png
```

`capture-check`用于显示器WGC链路验证，窗口保留原尺寸。视频采集统一使用FFmpeg Windows Graphics Capture（WGC）：独立窗口传HWND，启动底片和多窗口操作参考轨传`monitor_idx`显示器源。没有DXGI/DDA或GDI视频录制分支。

`capture-window`和带目标HWND的Scenario走FFmpeg `gfxcapture` / Windows Graphics Capture（WGC），单独捕获窗口并以FFV1/BGRA保留Alpha；startup及需要同时看见后台操作/独立前台的BASE轨走WGC显示器源。多窗口参考轨可以铺纯黑WPF底板，但窗口层级与透明窗口可能让桌面透出，必须抽帧核验；`T-MAP-WGC-04`已证实该风险。正式产品画面优先使用独立HWND轨，显示器轨只在画面实际核验通过后作可用参考。窗口和显示器WGC均禁用系统光标；正式操作只使用PromoCapture自身的SendInput或产品UIA。实际鼠标动作单独写入`.cursor.json`，后期可重新设计并合成，不会烘焙到视频。

WGC窗口捕获与OBS窗口捕获一样指定一个已经创建的窗口HWND，能够独立录制透明前台；它不要求额外虚拟显示器。启动动画发生在目标窗口创建之前，所以`T-STARTUP`用显示器WGC先开录，再启动隔离的真实neo-bpsys进程；已核验的启动候选呈现黑底、真实产品Splash和默认窗口。本阶段没有制作临时WPF仿制启动Demo，也没有把动画手工贴进视频。多窗口操作场景分别录制后台和透明前台HWND轨，后期按各轨事件/首帧时间轴组合。若某个系统文件框或Popup不在目标HWND内，另录它自身HWND；需要显示器补录时先抽帧确认画面干净。

每段视频写入同名`.cursor.json`。轨迹采样目标间隔约8ms，Windows调度下实测约60–65次/秒；记录系统鼠标屏幕坐标、目标窗口客户区坐标、按钮位、光标句柄、当前前台HWND与目标范围。鼠标按下/抬起、点击/双击、滚轮/拖拽以及UIA InvokePattern操作另作事件记录。事件、轨迹和视频共享单调时钟；FFmpeg `showinfo`捕获第一帧真实WGC主机时钟，该帧作为媒体0秒。首条`-progress`仅保留为诊断数据。每条WGC轨有独立首帧、启动时钟和UTC，配对分轨按`firstVideoFrameHostTicks`及事件时钟换算，不直接比较不同文件的媒体秒。首帧之前发生的操作可显示负媒体秒；动画帧率依实际PTS检查，不以60fps容器标称值代替。

常规Scenario只将产品窗口移动到采集画布位置，不再把后台、设计器和前台窗口强制改成统一尺寸。所有来源保留产品窗口原始大小和比例，之后再放入1920×1080母版；虚拟游戏视频源按SmartBP输入要求保持其素材原生分辨率。WGC单窗不产生CFR补帧，输出按采集到的帧时间戳编码；保留动态交互真实帧率，不用重复帧冒充60FPS。

智慧BP自动识别采用真实比赛录像，通过PromoCapture启动独立的无边框WPF视频源窗口；视频按原生1920×1080尺寸播放，SmartBP用WGC选择该窗口作为游戏画面来源。后台与透明前台另存为对齐时间的WGC图层，不做DXGI桌面合成。命令形式：

```powershell
dotnet run --project tools/PromoCapture -- bridge .capture/environments/SMART load-smartbp .capture/environments/MAIN/AppData/Components/SmartBpModule
dotnet run --project tools/PromoCapture -- scenario T-SMART <PID> .capture/environments/SMART <game-video.mp4> <source-offset-seconds> <duration-seconds> captures/validation/T-SMART-WGC-XX
```

它会真实点击智慧BP的WGC方式、选取虚拟视频源、开启自动应用与调试日志并确认识别流程。视频源先停在指定起始时间，等WGC输入捕获和全流程识别都确认启动后才播放。输出为`-GAME.mkv`（WGC独立捕获1920×1080真实输入）、`-BACKEND.mkv`（后台原生1010×800）和`-FRONT.mkv`（builtin透明赛事前台原生1440×810、BGRA）；三窗各输出`.events.json`与`.cursor.json`，独立首帧UTC/单调时钟用来对齐。最新链路候选`T-SMART-WGC-13`覆盖真实录像100–250秒，GAME 1920×1080/236.650秒/11771帧/49.740FPS，BACKEND 1010×800/236.550秒/13016帧/55.024FPS，FRONT 1440×810 FFV1/BGRA/233.017秒/12045帧/51.692FPS，三轨全片解码。自动引导推进至Game2SecondHalf/PickHunTalent并识别厂长，但应用阵容仍有心理学家重复、记者未正确入位。更早起录和显式GameId映射诊断`T-SMART-WGC-16`仍有错位。两者都只验证部分SmartBP链路，不作为指定阵容或无误识别母带；不插帧掩盖动态帧率，也不预填状态。具体结果见`Progress.md`和`planning/AssetList.md`。

历史Phase2大部分赛事输出使用builtin；新方案明确允许本地IGL和ACS2SP同数据切换及后期署名。导入/导出操作使用builtin派生示例；社区包、解包资源和视频不上传。不要按旧S编号重录，详见最新AssetList。

历史开发验证 `captures/validation/CAPTURE-CHECK-01.mkv` 使用旧DXGI链路，仅作诊断并含系统桌面画面；新录制必须用更新后的WGC链路重新采集。WGC帧率以解码帧和动态画面复核，不以容器名义FPS代替实际采集性能。

采集构建还通过overlay跳过 `.bpui` 文件关联操作，并将SmartBP模块注册表键改为 `Software\neo-bpsys-wpf-PromoCapture\SmartBpModule`、模块默认目录改到隔离AppData下。初次隔离试启动曾改写 `.bpui` 打开命令；已改回主仓库现有 `build/neo-bpsys-wpf/neo-bpsys-wpf.exe` 和对应图标。无法追溯试启动前的注册表值，因此不宣称逐字恢复了原关联。第二次启动后已核对关联不再指向采集副本。

## 当前Scenario与媒体核对

```powershell
dotnet run --project tools/PromoCapture -- scenario T-TEAM <PID> . captures/validation/T-TEAM-XX [isolated-profile-root]
pwsh -File tools/PromoCapture/ProbeRecording.ps1 -Path captures/validation/T-TEAM-XX-BASE.mkv
pwsh -File tools/PromoCapture/ProbeRecording.ps1 -Path captures/validation/T-TEAM-XX-FRONT.mkv
```

从宣传片仓库根目录执行。T-TEAM实际操作当前profile语言中的队伍页、导入按钮及文件框。历史默认演示为Wolves和Gr；传入`MAIN-MRC`、`MAIN-MRC-EN`或`MAIN-MRC-JA`隔离profile时，场景读取本地官方MRC JSON、Gr并真实操作PortableColorPicker、MRC名单及Gr监管者上/下场。色相滑块位置从popup UIA几何读取，不依赖固定屏幕偏移。传入`isolated-profile-root`时所有业务快照和语言设置均来自该隔离profile；省略时沿用`.capture/environments/MAIN`。操作状态以业务快照核验。BASE使用全屏黑底WGC显示器源作为操作/弹窗参考，FRONT为独立WGC/BGRA窗口轨；产品窗口移动至采集位置但不改自身尺寸，录制结束后可恢复窗口层级。文件已存在时拒绝覆盖。

`windows <PID>`列出可见Win32窗口；`inspect-window <PID> <HWND>`读取指定窗口UIA；`open-file <PID> <path>`仅完成已存在且属于该进程的文件框。`prepare-roster <PID>`通过真实UI上场本片指定选手。`select-progress`已改为真实点击展开后的列表项。

真实引导操作可运行：

```powershell
dotnet run --project tools/PromoCapture --no-build -- scenario T-GUIDANCE <PID> captures/validation/T-GUIDANCE-XX .capture/environments/MAIN
```

此场景通过产品 UI 开始 Game 2 下半引导，依次执行求生者禁选、监管者禁选，再推进到求生者选角，并用共享比赛快照确认每一步已经提交。输出 `-BASE.mkv` 是加黑色遮罩的1920×1080 WGC显示器同步参考画面；`-FRONT.mkv` 是1440×810（产品WindowSettings原生尺寸）、保留Alpha的独立WGC前台。合成时以WGC前台替换参考画面中已压平的前台，勿单独将BASE当作透明前台成片。两轨都禁用鼠标图像绘制，分别配套`.events.json`与`.cursor.json`。

`T-MATCH-FULL` 依据隔离context支持历史 Wolves–Gr 或 V14 MAIN-MRC：

```powershell
dotnet run --project tools/PromoCapture --no-build -- scenario T-MATCH-FULL <PID> .capture/environments/MAIN captures/validation/T-MATCH-FULL-XX
```

场景核对G2下半、MRC或Wolves对应队员/角色、当前与全局禁用、月亮河公园及3–1/W0D0/W1D0比分；按profile语言检查真实UI窗口与“开始/Start/開始”计时按钮。EN/JA输出名按真实localized window title识别。随后启动产品倒计时，输出BASE与原生比例Alpha WGC前台图层。

T-MANUAL-BP不能作为成功素材：那段角色只输入了文本，未确认业务提交和前台立绘。双窗口WGC合成也未取得有效帧，已从采集命令中移除；需要多个窗口时分开采集，再在后期合成。准确状态见 [Progress.md](Progress.md)。不要复用失败诊断录像作宣传片素材。

天赋十字按钮的真实鼠标点选：

```powershell
dotnet run --project tools/PromoCapture --no-build -- scenario T-TALENT <PID> .capture/environments/MAIN captures/validation/T-TALENT-XX
```

该场景准备MAIN-FULL与统一天赋预设，只录软件真实后台HWND（窗口保持原生大小），真实点选杂技演员左膝跳与右回光，并校验其它玩家预设。经验证的母带是 `T-TALENT-05-BASE.mkv`；勿使用早期诊断文件 `T-TALENT-03-FRONT.mkv` 或 `T-TALENT-04-BASE.mkv`。录制仍用WGC，实际光标轨迹另存侧车。

ScoreV2单局分数操作及前台联动：

```powershell
dotnet run --project tools/PromoCapture --no-build -- scenario T-SCORE <PID> .capture/environments/MAIN captures/validation/T-SCORE-XX
```

该场景从Game 2下半未录入开始，通过真实比分页控件选择“三跑”，核验当前局3–1且系列大比分仍为Wolves 0胜0平、Gr 1胜0平，并捕获当前前台。验证母带为 `T-SCORE-03-BASE.mkv` / `T-SCORE-03-FRONT.mkv`，前台WGC素材保留Alpha。


### T-BP（指定禁选与拼音选角）

`dotnet tools/PromoCapture/bin/Debug/net10.0-windows/PromoCapture.dll scenario T-BP <PID> .capture/environments/MAIN captures/validation/T-BP-WGC-XX`

场景会初始化隔离 MAIN-PRE，通过真实UI依次提交指定当前禁选，再用拼音选择四名求生者及歌剧演员。后台管理HWND与builtin透明BP前台HWND分别独立WGC录制，保留原生1010×800和1440×810尺寸，前台用FFV1/BGRA保留Alpha。每轨都有独立`.events.json`、`.cursor.json`和`.probe.json`；视频不含鼠标图像，后期如需再按轨迹侧车合成。已核验的候选是`T-BP-WGC-07`，不要覆盖；之前的`T-BP-WGC-05`整屏显示器轨露出桌面，`T-BP-WGC-06`在开录前UIA等待超时，均为诊断。完整解码及逐步业务状态验收见`Progress.md`。


### T-MAP（地图选择与地图禁用）

`dotnet tools/PromoCapture/bin/Debug/net10.0-windows/PromoCapture.dll scenario T-MAP <PID> .capture/environments/MAIN captures/validation/T-MAP-WGC-XX`

场景操作月亮河公园选图，并将军工厂、圣心医院作为Gr的地图禁用。后台管理HWND与MapV2前台HWND分别独立WGC录制，保留原生1010×800和1270×170比例；前台FFV1/BGRA保留Alpha，不为匹配1920×1080画布强制拉伸。已核验候选为`T-MAP-WGC-05`，不要覆盖。`T-MAP-WGC-04`显示器参考轨漏出桌面，T-MAP-03为旧DXGI/WGC诊断。完整验收记录见`Progress.md`。


### T-ANIMATION（builtin Designer）

动画节点场景从 builtin 前台编辑器打开内置 `BpWindow` 布局，选中 `SurPick0` 的 `CharacterSwapAsSource` 并打开真实动画编辑器。WPF 行为卡和“打开动画编辑器”按钮没有完整 UIA AutomationPeer，因此启动此特殊窗口需在软件界面中完成；随后把窗口 HWND 交给采集工具，由工具通过真实鼠标拖入 Delay、连通 `Parallel.Branch2 → Delay.In` 并运行原生预览：

```powershell
dotnet run --project tools/PromoCapture -- scenario T-ANIMATION <PID> <GRAPH-HWND> captures/validation/T-ANIMATION-XX.mkv
```

采集命令结束后会自动关闭动画编辑器和 Designer，并选择“放弃修改”，不保存临时节点或布局变更。内置图的已验证母带为 `T-ANIMATION-BUILTIN-03.mkv`；布局包活动状态由运行场景前的 builtin 核验确认。不要把从管理器导入/导出的 builtin 派生包用于比赛输出。

### T-POST（真实赛后截图识别）

使用隔离SMART profile和已安装的中文V5 OCR模型，将用户结算截图置于独立WPF源窗口，SmartBP通过WGC读取。`T-POST`一次运行分别录制SOURCE截图输入、BACKEND操作/OCR、builtin GameDataWindow FRONT三条WGC HWND轨，输出各自`.events.json`和`.cursor.json`；不把三个窗口压成桌面录像。当前S40/S41候选为新版`T-POST-WGC-03`三轨：SOURCE 1920×1080/117.184秒，BACKEND原生1010×800/39.484秒，FRONT原生1440×810/FFV1-BGRA/12.984秒，全部完整解码。OCR真实产生48行文本与5行角色重建，但原始姓名/角色有误识、部分数据为空；前台只显示Gr监管者统计，求生者表仍空。S40取BACKEND事件区间4.036–37.470秒，S41取FRONT 0.857–10.861秒；按各轨独立WGC首帧、UTC和单调时钟配对，不能复用T-POST-WGC-02旧时间码。只能快速展示真实可见片段，不得手填缺项或宣传成全表正确：

```powershell
dotnet run --project tools/PromoCapture --no-build -- scenario T-POST <PID> .capture/environments/SMART "..\Screenshot OBS-2026-10-10 21-09-53.png" captures/validation/T-POST-WGC-XX-BACKEND.mkv captures/validation/T-POST-WGC-XX-FRONT.mkv
pwsh -File tools/PromoCapture/ProbeRecording.ps1 -Path captures/validation/T-POST-WGC-XX-SOURCE.mkv
pwsh -File tools/PromoCapture/ProbeRecording.ps1 -Path captures/validation/T-POST-WGC-XX-BACKEND.mkv
pwsh -File tools/PromoCapture/ProbeRecording.ps1 -Path captures/validation/T-POST-WGC-XX-FRONT.mkv
```

最新有效实录：`T-POST-WGC-03-SOURCE.mkv`（1920×1080，117.184秒，6856帧/约58.506FPS）、`-BACKEND.mkv`（原生1010×800，39.484秒，2252帧/约57.036FPS）和`-FRONT.mkv`（原生1440×810、FFV1/BGRA、12.984秒，743帧/约57.224FPS）。三路分别完整解码，配各自WGC首帧时间、UTC、`.events.json`与`.cursor.json`；每路视频禁用光标绘制。抽帧确认结果窗展示真实识别数据，保留OCR误识和空值。旧`T-POST-WGC-02`时间码不再套用至新录制；更早的`T-POST-RECORD-08`/`T-POST-WGC-FRONT-OVER-SOURCE`缺新版侧车或不同步，只保留历史诊断。

### 时间基准

视频、输入轨迹与业务事件统一记录单调时钟，并用FFmpeg `showinfo`捕获第一帧真实WGC主机时钟，设置该帧为媒体0秒。`firstProgressHostTicks`只作诊断，不再用于媒体零点。双轨/三轨素材分别有自己的WGC首帧时间；对齐时以`firstVideoFrameHostTicks`与事件UTC/单调时钟映射，不直接比较各文件的同名媒体秒。采集刚启动、首帧到达前发生的事件/轨迹可能具有负媒体秒数，表示它发生在文件首帧之前。`hostSecondsSinceFfmpegStart`用于诊断延迟；光标`mediaSeconds`按首帧时间换算，可与同轨媒体直接对应。

## WGC 窗口采集说明及 SmartBP 全源诊断

WGC可以像OBS窗口捕获一样针对单个已创建的HWND录制；PromoCapture通过FFmpeg `gfxcapture=hwnd`独立采集后台、Designer、动画编辑器、游戏源和赛事前台，透明前台输出BGRA/Alpha。没有为这些窗口统一改尺寸，也不需要虚拟显示器。软件启动动画开始时窗口尚未创建，`startup-capture`因此先录WGC显示器源，再启动真实程序；启动候选已核对黑底、Splash和稳定后台。显示器源可能受系统桌面层级影响，不能仅凭铺设黑底假设遮罩生效：`T-MAP-WGC-04`抽帧发现桌面和任务栏漏入，已拒绝作为正式镜头；日常产品操作优先分录各HWND。独立Popup可能需要另一个WGC HWND或经画面核验的显示器补录。本轮没有制作或拼贴临时WPF启动动画Demo。

`T-SMART-WGC-17`从真实录像源0秒播放至388秒，三路独立WGC素材全部解码：GAME 1920×1080 H.264、466.417秒/23662帧/50.731FPS；BACKEND原生1010×800 FFV1/BGRA、466.400秒/25520帧/54.717FPS；builtin FRONT原生1440×810 FFV1/BGRA、463.617秒/24335帧/52.489FPS，抽样Alpha为0–255。每轨有WGC首帧时钟、`.events.json`、`.cursor.json`；后台事件侧车另有78个识别状态快照。三轨抽帧检查未见光标或Computer Use覆盖层。实际自动识别结束于Game2SecondHalf / PickHunTalent，存在求生者角色重复/错配；这条完整区间take属于诊断素材，不是无误识别母带，也不改动52镜时间轴。详情见`tools/PromoCapture/Progress.md`和`planning/AssetList.md`。

角色分配诊断take `T-SMART-WGC-18`播放源录像0–约228秒，后台事件侧车每5秒保存限长SmartBP识别日志。日志显示约源110秒的低置信OCR杂字使角色槽位推断偏移；约源180秒识别回正确四名角色后，引导已进入角色分配锁定阶段，只执行一次交换，最终第三槽仍错误。三轨均为WGC HWND；本take尚未全片解码，只用于定位问题。未修改neo-bpsys主程序，详情见`Progress.md`和`planning/AssetList.json`。


## SmartBP英日本地化录制

EN/JA使用软件正式 `en_US` / `ja_JP` 本地化资源、同一中文OBS游戏录像及T-SMART-WGC-21中文版真实OCR识别事件。实际检查发现角色解析按活动语言的角色显示名匹配，所以中文OCR文字不能在EN/JA名称表中解析。未改正常发行版，也未伪造OCR文字、置信度或日志；隔离PromoBridge在真实SmartBP识别服务与业务应用之间，用稳定角色图片资源名重放参考业务事件，再由真实前台绑定和动画更新。

`data/smartbp-recognition-replay.json`是事件数据。EN/JA场景记录 `recognition-replay`，不能宣传成对应语言游戏画面经过OCR验证。英文最终take为 `T-SMART-WGC-29-EN`，日文最终take为 `T-SMART-WGC-32-JA`。两份录制都以后台、builtin透明前台及输入游戏为独立WGC HWND轨，保留各轨 `.events.json` / `.cursor.json`。英/日游戏画面共用 `../../OBS-2026-02-28 22-30-48.mp4` 原片源时码，不重新采集游戏录像；日文GAME轨在源219.230秒后冻结，不能用于后段。事件时码、实际播放器偏差、媒体规格及镜头关联见 `planning/ShotList.json` 的S18–S24和 `planning/AssetList.json` A28/A29。

使用前需按目标语言设置隔离环境 `Config.json` 的 `Language`，并保证当前Bridge已由隔离构建复制。不要在正式软件配置中开启演示回放。代表性有效take在素材索引中标注；不要覆盖它们。诊断take仅供故障分析。


V14 `T-TALENT` 在 MAIN-MRC profile 中实际定位并录制CutSceneWindow，而非BP Main Window；MRC talent BASE/FRONT双轨分开WGC采集、HostTicks对齐。支持zh-CN/en-US/ja-JP导航词与窗口标题。
