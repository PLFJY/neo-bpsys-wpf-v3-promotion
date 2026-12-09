# PromoCapture

Phase 2.1 开发中。实际采集规格按用户更新为 **1920×1080、60 FPS**。

工具、开发插件及配置只属于宣传片工程。软件源码仍来自相邻仓库；采集构建在 `.capture/runtime`，数据在 `.capture/environments/<context>`，录屏和截图将放在 `captures/`，均被 Git 忽略。

## 独立构建

```powershell
pwsh -File tools/PromoCapture/BuildIsolated.ps1
dotnet run --project tools/PromoCapture -- environment
dotnet run --project tools/PromoCapture -- launch .capture/runtime/neo-bpsys-wpf.exe .capture/environments/MAIN
```

构建脚本只在本工程忽略目录生成 `AppConstants.cs` 副本及 MSBuild overlay，将 AppData、Documents、Temp 三个路径改到 `NEO_PROMO_DATA_ROOT`。不修改相邻仓库源码。采集构建没有设置根目录会拒绝初始化路径。自动更新在 Preview 配置下不启动；内置插件稍后按场景显式准备。

## 当前诊断命令

```powershell
dotnet run --project tools/PromoCapture -- inspect <PID>
dotnet run --project tools/PromoCapture -- close <PID>
dotnet run --project tools/PromoCapture -- restart <PID> .capture/runtime/neo-bpsys-wpf.exe .capture/environments/MAIN
```

`inspect` 输出实际 UIA3 控件树、AutomationId、名称和屏幕坐标；不要从 XAML 名字猜定位。`launch`会校验采集runtime隔离标记和Core哈希；`restart`先正常关闭旧进程，再用同一隔离数据根重开。`close`和`restart`只会自动确认产品明确标为“是否确认退出”的对话框；遇到其他保存或模态对话框会报告并停止，不强制杀进程。

`click <PID> id|button|content|name <value> [double]` 采用精确查找；`click-window <PID> <HWND> <selector> <value> [double]`用于多窗口应用；`button` 避免同名Button/Text歧义，`content`用于导航条内无独立AutomationId的文字，重复匹配会拒绝点击。`pointer X Y durationMs [smooth|linear|easeInOutCubic]`、`click-point X Y`、`double-click-point X Y`、`drag durationMs X,Y X,Y [...]`、`key <virtual-key> [...]`、`text <literal>` 和 `scroll <delta>`提供物理鼠标与键盘操作。窗口可用`place`/`place-window`调整；`activate-window`激活指定HWND。

## 录制链路开发验证

```powershell
dotnet run --project tools/PromoCapture -- capture-check <PID> 6 captures/validation/CAPTURE-CHECK-01.mkv
dotnet run --project tools/PromoCapture -- screenshot <PID> captures/screenshots/backend.png
```

`capture-check`用于不透明界面的桌面链路验证，会激活目标并占满1920×1080桌面。它使用DXGI桌面抓取，适合队伍管理、设计器等不透明窗口；不要拿它抓透明前台，因为透明区会透出桌面上的其他窗口。

`capture-window`和带目标HWND的Scenario走FFmpeg `gfxcapture` / Windows Graphics Capture（WGC），单独捕获窗口并以FFV1/BGRA保留Alpha。透明前台必须用窗口WGC采集；DXGI桌面抓取会把透明区域与其背后的窗口合成，所以背景可能意外透出。WGC录制期间采集器请求窗口重绘并等待DWM合成帧，避免静态透明窗口停止通知新帧；录屏写出MKV、FFmpeg日志和动作时间戳，文件已存在时拒绝覆盖。

智慧BP自动识别采用真实比赛录像，通过PromoCapture启动独立的无边框WPF视频源窗口；视频按原生1920×1080尺寸播放，SmartBP用WGC选择该窗口作为游戏画面来源。后台与透明前台另存为对齐时间的WGC图层，不做DXGI桌面合成。命令形式：

```powershell
dotnet run --project tools/PromoCapture -- scenario T-SMART <PID> .capture/environments/MAIN <game-video.mp4> <source-offset-seconds> <duration-seconds> captures/validation/T-SMART-XX
```

它会真实点击智慧BP的WGC方式、选取虚拟视频源、开启自动应用与调试日志、启动识别并确认当前流程。输出为 `-BACKEND.mkv` 和 `-FRONT.mkv`，动作与赛后 SmartBP 识别日志写入 `.events.json`。素材只有在确认比赛状态发生真实更新且两条录制都解码正常后才能验收；空白识别或遮挡前台的录制只作诊断。不得用预设角色状态伪装识别结果。

演示与采集中的所有赛事BPUI输出均使用内置builtin布局。工作区提供的社区示例BPUI不激活、不录制、不用于署名镜头；包管理镜头如需演示导入导出，只使用从builtin派生的隔离包，并在赛事输出录制前恢复及核验builtin。

首次桌面验证文件 `captures/validation/CAPTURE-CHECK-01.mkv`：8.284秒、1920×1080、H.264，实际402帧（约48.5帧/秒）；容器报告60FPS不代表采集已达到60帧/秒。后续DDA录制实测约59.6帧/秒。 WGC验收以解码帧率与Alpha抽帧共同检查，不以容器标签代替实际帧率。

采集构建还通过overlay跳过 `.bpui` 文件关联操作，并将SmartBP模块注册表键改为 `Software\neo-bpsys-wpf-PromoCapture\SmartBpModule`、模块默认目录改到隔离AppData下。初次隔离试启动曾改写 `.bpui` 打开命令；已改回主仓库现有 `build/neo-bpsys-wpf/neo-bpsys-wpf.exe` 和对应图标。无法追溯试启动前的注册表值，因此不宣称逐字恢复了原关联。第二次启动后已核对关联不再指向采集副本。

## 当前Scenario与媒体核对

```powershell
dotnet run --project tools/PromoCapture -- scenario T-TEAM <PID> . captures/validation/T-TEAM-XX
pwsh -File tools/PromoCapture/ProbeRecording.ps1 -Path captures/validation/T-TEAM-XX-BASE.mkv
pwsh -File tools/PromoCapture/ProbeRecording.ps1 -Path captures/validation/T-TEAM-XX-FRONT.mkv
```

从宣传片仓库根目录执行。T-TEAM实际操作中文界面中的队伍页、两个导入按钮及文件框，导入Wolves和Gr，应用主题色，并真实切换Wolves上场名单及Gr监管者上/下场。操作状态以业务快照核验。BASE为DXGI桌面参考，FRONT为独立WGC/BGRA窗口轨；录像结束前会请求目标窗口重绘并同步DWM合成，避免静止透明窗口不再产帧导致录制超时。文件已存在时拒绝覆盖。当前默认采用FFmpeg内置ddagrab/DXGI + NVENC，尚未改动OBS配置。

`windows <PID>`列出可见Win32窗口；`inspect-window <PID> <HWND>`读取指定窗口UIA；`open-file <PID> <path>`仅完成已存在且属于该进程的文件框。`prepare-roster <PID>`通过真实UI上场本片指定选手。`select-progress`已改为真实点击展开后的列表项。

真实引导操作可运行：

```powershell
dotnet run --project tools/PromoCapture --no-build -- scenario T-GUIDANCE <PID> captures/validation/T-GUIDANCE-XX .capture/environments/MAIN
```

此场景通过产品 UI 开始 Game 2 下半引导，依次执行求生者禁选、监管者禁选，再推进到求生者选角，并用共享比赛快照确认每一步已经提交。输出 `-BASE.mkv` 是加黑色遮罩的1920×1080同步参考画面；`-FRONT.mkv` 是720×405、保留Alpha的独立WGC前台。合成时以WGC前台替换参考画面中已压平的前台，勿单独将BASE当作透明前台成片。

指定 Wolves–Gr 阵容由 `T-MATCH-FULL` 生成：

```powershell
dotnet run --project tools/PromoCapture --no-build -- scenario T-MATCH-FULL <PID> .capture/environments/MAIN captures/validation/T-MATCH-FULL-XX
```

场景会准备并逐项核对Game 2下半：杂技演员、空军、大副、气象学家对歌剧演员；求生者当前禁选先知、古董商、幸运儿、病患；监管者当前禁选跛脚羊；全局禁选咒术师、教授、逃脱大师、魔术师、喧嚣；地图月亮河公园；小比分3–1与大比分W0 D0 / W1 D0。随后启动产品倒计时，输出带黑色遮罩的BASE参考画面及保留Alpha的WGC前台图层。

T-MANUAL-BP不能作为成功素材：那段角色只输入了文本，未确认业务提交和前台立绘。双窗口WGC合成也未取得有效帧，已从采集命令中移除；需要多个窗口时分开采集，再在后期合成。准确状态见 [Progress.md](Progress.md)。不要复用失败诊断录像作宣传片素材。

天赋十字按钮的真实鼠标点选：

```powershell
dotnet run --project tools/PromoCapture --no-build -- scenario T-TALENT <PID> .capture/environments/MAIN captures/validation/T-TALENT-XX
```

该场景准备MAIN-FULL与统一天赋预设，打开天赋特质页，只录1920×1080后台桌面，真实点选杂技演员左膝跳与右回光，并校验其它玩家预设。经验证的母带是 `T-TALENT-05-BASE.mkv`；勿使用早期诊断文件 `T-TALENT-03-FRONT.mkv` 或 `T-TALENT-04-BASE.mkv`。

ScoreV2单局分数操作及前台联动：

```powershell
dotnet run --project tools/PromoCapture --no-build -- scenario T-SCORE <PID> .capture/environments/MAIN captures/validation/T-SCORE-XX
```

该场景从Game 2下半未录入开始，通过真实比分页控件选择“三跑”，核验当前局3–1且系列大比分仍为Wolves 0胜0平、Gr 1胜0平，并捕获当前前台。验证母带为 `T-SCORE-03-BASE.mkv` / `T-SCORE-03-FRONT.mkv`，前台WGC素材保留Alpha。


### T-BP（指定禁选与拼音选角）

`dotnet run --project tools/PromoCapture -- scenario T-BP <pid> .capture/environments/MAIN captures/validation/T-BP-02`

场景会初始化隔离 MAIN-PRE，通过真实UI依次提交指定当前禁选，再用拼音选择四名求生者及歌剧演员。后台参考轨与透明前台WGC轨分开录制，状态/事件写入同名 `.events.json`。完整解码及验收记录见 `Progress.md`。


### T-MAP（地图选择与地图禁用）

`dotnet run --project tools/PromoCapture -- scenario T-MAP <pid> .capture/environments/MAIN captures/validation/T-MAP-03`

场景操作月亮河公园选图，并将军工厂、圣心医院作为Gr的地图禁用。后台为1920×1080参考轨；MapV2前台必须按默认1270×170宽屏比例WGC录制，不能套用通用16:9窗口尺寸。验收记录见 `Progress.md`。


### T-ANIMATION（builtin Designer）

动画节点场景从 builtin 前台编辑器打开内置 `BpWindow` 布局，选中 `SurPick0` 的 `CharacterSwapAsSource` 并打开真实动画编辑器。WPF 行为卡和“打开动画编辑器”按钮没有完整 UIA AutomationPeer，因此启动此特殊窗口需在软件界面中完成；随后把窗口 HWND 交给采集工具，由工具通过真实鼠标拖入 Delay、连通 `Parallel.Branch2 → Delay.In` 并运行原生预览：

```powershell
dotnet run --project tools/PromoCapture -- scenario T-ANIMATION <PID> <GRAPH-HWND> captures/validation/T-ANIMATION-XX.mkv
```

采集命令结束后会自动关闭动画编辑器和 Designer，并选择“放弃修改”，不保存临时节点或布局变更。内置图的已验证母带为 `T-ANIMATION-BUILTIN-03.mkv`；布局包活动状态由运行场景前的 builtin 核验确认。不要把从管理器导入/导出的 builtin 派生包用于比赛输出。

### T-POST（真实赛后截图识别）

使用独立隔离的 POST 软件进程，将用户提供的结算截图通过 WGC 作为 SmartBP 输入；在后台真实点击识别并等待真实字段重建，然后显示 builtin `GameDataWindow`。后台识别可重复录制；前台透明窗口需另开独立 WGC 捕获。窗口保持静止时 WGC 可能没有持续帧，因此每次重录都要核对可解码帧数，不能只看 FFmpeg 退出码：

```powershell
dotnet run --project tools/PromoCapture --no-build -- scenario T-POST <PID> .capture/environments/POST "../Screenshot OBS-2026-10-10 21-09-53.png" captures/validation/T-POST-RECORD-XX-BASE.mkv captures/validation/T-POST-RECORD-XX-FRONT.mkv
dotnet run --project tools/PromoCapture --no-build -- windows <PID>
dotnet run --project tools/PromoCapture --no-build -- capture-window <PID> <GameDataWindow-HWND> 6 captures/validation/T-POST-RECORD-XX-FRONT.mkv false
pwsh -File tools/PromoCapture/ProbeRecording.ps1 -Path captures/validation/T-POST-RECORD-XX-BASE.mkv
pwsh -File tools/PromoCapture/ProbeRecording.ps1 -Path captures/validation/T-POST-RECORD-XX-FRONT.mkv
```

有效实机证据：`T-POST-RECORD-08-BASE.mkv`与独立录制的`T-POST-WGC-FRONT-OVER-SOURCE.mkv`。OCR实际生成48行与5行表格重建；姓名/角色映射存在错误、部分数据为空，不能以模拟字段或叠字伪造识别准确率。现有GameDataWindow画面只清楚显示Hunter统计和空白求生者数据；不要把两条不同时间录制的素材表述为同一同步镜头。
