# Phase 2.2 实际采集与索引进度

日期：2026-12-10。此文件下方保留Phase 2.1基础设施和历次实机记录；当前有效take及其限制以本文末尾的“Phase 2.2收尾”及 `planning/AssetList.json`、`planning/ShotList.json` 为准。素材视频、音频和截图仍由Git忽略。

## 当前可剪辑素材

- 队伍JSON、颜色和上下场：`T-TEAM-WGC-08`，后台参考与1440×810透明前台两轨，真实导入和名单业务事件有侧车。
- 地图BP：`T-MAP-WGC-05`；指定角色禁选、拼音检索：`T-BP-WGC-07`；引导与InfoBar退场：`T-GUIDANCE-WGC-02`；天赋肌肉记忆点击：`T-TALENT-05`。
- Designer v3画布/绑定：`T-DESIGN-BUILTIN-03`；动画节点及播放：`T-ANIMATION-AUTO-19`；布局包真实导出/导入并回切builtin：`T-PACKAGE-BUILTIN-09`。
- ScoreV2：`T-SCORE-03`；真实赛后OCR：`T-POST-WGC-03`（仅识别到监管者数据，求生表空、姓名/角色有误，不伪称完整结果）。
- 插件：`T-PLUGIN-WGC-02-ENABLE`与`T-PLUGIN-WGC-03`；社区市场项：`T-PLUGIN-WGC-01-MARKET`。经典模式EN/zh-CN/ja-JP分别有 `T-CLASSIC-WGC-02/03/04` shell；切换操作take为 `T-CLASSIC-WGC-01-EN-TOGGLE`。
- 完整阵容前台参考：`T-MATCH-FULL-02`；启动动画候选：`T-STARTUP-11`，仅保留候选，不把静态区间称为连续60动态帧。
- WGC源窗口都保持产品实际尺寸与比例，再放入1920×1080/60fps主画布；影片源宽高比不强制一致。视频不烘焙系统/Codex鼠标，透明前台用BGRA/Alpha，操作轨迹留在cursor侧车。

## 当前必须保留的素材边界

- SmartBP中文take `T-SMART-WGC-21`是英/日演示回放的业务来源，不等于新版用户指定的MAIN阵容，也不是完整无误的388秒识别承诺。A14保持partial。
- 英文/日文SmartBP使用官方本地化真实界面、中文游戏录像和T21真实识别事件回放；没有宣称对应语言OCR成功。A28/A29及S18–S24按 `live-ocr` / `recognition-replay` 区分。日文take的游戏播放器在219.230秒停住；后续事件时钟偏差已记录，成片应直接共用原始中文MP4，不使用该take GAME轨。
- 赛后截图OCR确实有误识与空值；保留失败的数据语义，A21为partial。启动动画和少数窗口层素材的源分辨率/动态帧率低于主画布，按原比例作小画面或短插镜，不拉伸冒充4K源。
- 隔离采集构建包含PromoCapture Development Bridge插件，最终插件列表镜头必须裁掉该行；正常发行程序与相邻软件/文档仓库没有改动。

## 旧待办区

Phase 2.1工具和录制能力说明仍在下方历史日志中。历史记录的“尚未完成”条目已由后续新版WGC take替代；请以末尾收尾记录及规划索引为当前状态。

## 虚拟游戏窗口与 SmartBP 全流程验证（2026-12-09）

- 增加 `T-SMART` 场景：PromoCapture启动独立、无边框WPF `MediaElement` 窗口，把真实游戏录像按原生1920×1080播放；SmartBP以WGC选择此窗口作为输入。这样无需游戏进程或虚构OCR输入，也能重放真实禁选/选角画面并让真实识别流程工作。
- 输入录像为 `E:\_PersonalStuff\ASG\bpsys\OBS-2026-02-28 22-30-48.mp4`，本次从100秒开始播放。后台和透明BP前台分开以FFV1/BGRA、WGC、CFR 60录制，两个文件写独立时间戳与SmartBP识别日志，后期用事件文件里的绝对开始时间校准。没有使用DXGI桌面合成。
- 验收素材为被Git忽略的 `captures/validation/T-SMART-17-BACKEND.mkv` 与 `T-SMART-17-FRONT.mkv`，均完整解码。后台960×1080、80.134秒、4808帧；前台960×540、76.867秒、4612帧，观察帧率均60FPS。另抽取前台帧验证Alpha范围0–255，透明留白像素Alpha为0；白色Game标签是绘制内容，大片留白是透明区域，最终底色取决于后期合成背景。
- `smartbp-status`及识别日志确认：正确选择 `[PromoCapture.exe]: PROMO_SMARTBP_GAME_SOURCE`、WGC方式、自动应用开启。Paddle实际识别游戏内禁选与求生者选角（日志含逐区原文、角色映射及置信度），并把隔离比赛状态从 `PickSur` 推进至 `DistributeChara`；识别结果写入共享比赛数据。当前输入画面没有与隔离名单完全相同的角色/选手，因此成员ID无法可靠映射；自动流程按产品保护规则没有猜填玩家归属。此片段适合展现“游戏画面→SmartBP识别→后台状态更新”，但不应伪称为最终指定阵容的素材。
- 两次诊断失败分别由错误桥接目录和状态对象含不可JSON序列化的 `IntPtr` 引起；修正命令路径与仅记录可序列化摘要后，T-SMART-17场景正常退出、状态日志完整、双路文件均完整解码。Build成功；Bridge构建仍有SDK内 `System.Diagnostics.EventLog` 10/11引用冲突警告，与运行时无关，后续可在采集环境整理。
- SmartBP视频输入与透明前台分轨已验证。仍需另录用户指定角色禁选阵容的完整真实操作、赛后图识别操作镜头与设计器动画/事件触发器素材，再完成场景清理复位与整阶段验收。

## 对局引导双路录制（2026-12-09）

- `T-GUIDANCE`已从一次性状态断言改为UI点击后的轮询确认。实际流程完成Game 2下半引导的 `BanSur/0 → BanHun/1 → PickSur/2`，共享状态确认先知、古董商、跛脚羊已写入；动作节点间隔在本次母带中保留，后续可拆镜头卡节奏。
- 组合素材 `captures/validation/T-GUIDANCE-03-BASE.mkv` 与 `T-GUIDANCE-03-FRONT.mkv` 均完整解码。BASE为1920×1080、26.317秒、1521帧，实测约57.8FPS；FRONT为720×405、26.25秒、1575帧、60FPS且Alpha范围0–255。BASE用黑色底遮住屏幕外部窗口，仅作为时间同步参考；后期使用FRONT透明图层覆盖其中已压平的前台区域。
- 单独WGC录制静态后台窗口会超时不出帧；将其作为透明窗口唯一采集方式并不稳妥。此处使用DXGI制作隔离的参考底片，同时把透明BP窗口交给独立WGC录制，透明前台最终仍以Alpha素材为准。这避免先前桌面底色透过窗口造成的白色异常。
- T-GUIDANCE-01/02为失败诊断，不用作素材：前者未等待异步步骤状态；第二次暴露静态后台WGC无可解码帧。T-GUIDANCE-03才是该流程的有效录制。

## 指定阵容与比分素材（2026-12-09）

- 新增可重复的 `T-MATCH-FULL` 场景。隔离桥接按真实业务服务初始化队伍和对局，采集前从共享数据逐项核对阵容：Game 2下半、Wolves vs Gr、杂技演员/空军/大副/气象学家 vs 歌剧演员；当前求生者禁选先知/古董商/幸运儿/病患、监管者禁选跛脚羊；全局禁选咒术师/教授/逃脱大师/魔术师与喧嚣；地图月亮河公园。
- 同一快照核对ScoreV2显示：当前小比分Wolves 3–1 Gr；大比分Wolves W0 D0、Gr W1 D0。主队总小分6、客队6是历史记录累计，不替代前台当前局3–1。场景启动原生产品倒计时，让真实前台自然播放并产生可捕获帧。
- 有效素材 `captures/validation/T-MATCH-FULL-02-BASE.mkv` 与 `T-MATCH-FULL-02-FRONT.mkv` 完整解码。BASE为1920×1080、15.484秒、实测58.8FPS；FRONT为720×405、14.9秒、60FPS、Alpha为0–255。帧截图 `T-MATCH-FULL-02-FRONT-08s.png` 可见完整比分和队伍阵容，透明通道已核对。前台画面的Game标签是白色绘字，留白Alpha为0；后期垫底素材决定透明区域的显示颜色。
- 独立单帧WGC对完全静态前台会因没有新合成帧而产生空文件；此场景由产品倒计时带动自然刷新后录制，验证了完整角色与比分画面。失败尝试 `T-MATCH-FULL-01` 与 `T-MATCH-FULL-FRONT.mkv` 不作为素材。

## 动画节点编辑器素材复核（2026-12-09）

- 忽略目录中已有 `captures/validation/T-ANIMATION-02.mkv`，本次已复核操作时间戳、执行日志和抽帧。它展示真实 `CharacterSwapAsSource` 动画图，拖入Delay节点并连接 `Parallel.Branch2 → Delay.In`，再运行原生预览；右下执行日志出现 `flow.start`、`flow.parallel`、`action.setProperty`。
- 完整解码记录为1920×1080 FFV1、20.584秒、1235帧、59.998FPS；预览节点于12.46秒开始，17.72秒停止。该文件是有效动画编辑器操作证据，无需重录；本次指定阵容和引导采集未保存或改动该动画布局。

## 天赋选择真实点选（2026-12-09）

- 初版`T-TALENT-04-BASE.mkv`和`T-TALENT-03-FRONT.mkv`均不作有效素材：前者多点了两枚非目标天赋，后者WGC收尾超时导致容器未封口。
- 修正后`T-TALENT-05-BASE.mkv`通过产品“天赋特质”页，以真实鼠标依次点杂技演员左膝跳反射、右回光返照。隔离演示状态按用户统一天赋预设准备其余三名求生者与歌剧演员；前后台快照确认值正确，目标的两次点击真实写入业务状态。
- 母带1920×1080、10.867秒、640个解码帧、实测约58.9FPS，完整解码且结束码0。两次点击事件和最终比赛快照记录于被Git忽略的同名`.events.json`。FPS低于60目标，做策划复核和剪辑源可用，最终正片素材仍需达到60FPS验收。
- 天赋页与前台角色卡之间不声称有原生天赋图标联动；S13只在后台十字选中态与真实前台角色卡间匹配剪辑，S49复用静态选中态。对局引导另由T-GUIDANCE实录承担。

## ScoreV2局内比分操作与前台联动（2026-12-09）

- 新增 `T-SCORE` 场景。以隔离桥接构造MAIN-SCORE-PRE：Game 1 狼队3:5负，G2上半未记录，当前G2下半为空；通过UIA定位真实ScorePage三跑RadioButton并物理点击。
- 点击后共享状态确认本半场结果`Escape3`、Wolves当前局3 / Gr当前局1；已录入的系列结果仍为Wolves W0 D0、Gr W1 D0，没有把G2另一半虚构为已结束，也没有结算G2系列胜场。
- 有效素材 `captures/validation/T-SCORE-03-BASE.mkv` 及 `-FRONT.mkv` 均完整解码。BASE 1920×1080、17.034秒、991帧、约58.18FPS；FRONT 720×405、16.017秒、961帧、59.999FPS，WGC保留BGRA且Alpha范围0–255，透明留白Alpha为0。前台抽帧显示当前比分3–1、两队W/D和倒计时。
- S38使用BASE的操作区，S39使用FRONT已更新前台，S50复用FRONT收尾；素材和分轨在`ShotList.json`标注。S45/S46的经典模式镜头仍待采集。
- 两个失败尝试 `T-SCORE-01/02` 仅为诊断，不复用：第一次通用导航文字与标题重复；第二次发现分数RadioButton没有可用名称，已改按实测控件边界选取并在第三次成功。


## 指定阵容禁选与拼音选角（2026-12-09）

- `T-BP-02`已完成真实界面采集：Ban页依次提交先知、古董商、幸运儿、病患及监管者跛脚羊；角色页以拼音检索提交杂技演员、空军、大副、气象学家和歌剧演员。事件日志中的业务快照逐项确认选择结果，队伍为Wolves vs Gr、Game 2下半、月亮河公园，并核对四个求生者全局禁选与喧嚣全局禁选。
- 后台参考录屏 `captures/validation/T-BP-02-BASE.mkv`：1920×1080、53.134秒、3094帧、约58.23FPS，完整解码。透明前台 `T-BP-02-FRONT.mkv`：WGC、FFV1/BGRA、720×405、52.284秒、3137帧、59.999FPS，完整解码；后期在1920×1080主画幅合成，作者署名继续后期添加。
- 同次采集的DXGI轨只用于后台操作参考；透明前台始终独立用WGC捕获，避免桌面背景透入。后台实测帧率未达60FPS，正式剪辑应插帧或重采。素材关联已写入AssetList、ShotList和Storyboard：`T-GUIDANCE-03`承担引导步骤，`T-BP-02`承担阵容禁选与拼音选角，两个场景以剪辑匹配衔接。
- 规划主画幅统一修正为用户确认的1920×1080。

## Phase 2.1早期待办（历史）

此处原先列出的素材缺口已在后续WGC复采和本文件末尾Phase 2.2收尾段逐项处理；当时的录制结论仅作为历史。

## 地图 BP 实际选图与禁用（2026-12-09）

- `T-MAP-03`完成真实地图BP页操作：选中月亮河公园；以Gr为操作队伍禁用军工厂、圣心医院。Bridge只把隔离比赛初始化为空地图BP并提供MapV2前台入口；UI通过实际下拉项与地图卡片完成选图/禁用，MapV2状态快照确认Picked、IsBanned及OperationTeam。
- 后台参考轨 `captures/validation/T-MAP-03-BASE.mkv`：1920×1080、19.6秒、约58.827FPS，完整解码。MapV2前台 `T-MAP-03-FRONT.mkv`：WGC、FFV1/BGRA、原生1270×170、12.317秒、739帧、约59.998FPS，完整解码。抽帧确认被禁用的两张地图呈红色状态、月亮河公园标示Wolves。
- MapV2包的WindowSettings原始1270×170且Canvas 1905×255。T-MAP-02强制720×405时内容变形，弃用；`CaptureStage`现在接受单次捕获的前台目标矩形，T-MAP-03按7.47:1原始比例摆放。此布局背景完整不透明，alpha为255，不走透明合成。
- A09已标为captured_verified，S06/S08/S48已关联T-MAP-03前台轨。正片将地图输出处理为横向地图条/局部放大，不能把该窄幅拉伸至16:9。

## InfoBar镜头与关闭（2026-12-09）

- 产品源码确认 `SharedDataService.NewGame()` 会显示成功InfoBar；MainWindow以BannerPresenter播放原生顶部揭示动画，InfoBar本身提供 `CloseButton`。实机截图确认提示位于主窗口右上方，UIA可识别关闭按钮。
- `UiSession`现会在常规BO3场景操作前清理残留InfoBar；对局引导场景在录制开始后再次创建演示对局，捕捉原生入场动画，短暂停留后调用关闭按钮的UIA InvokePattern，再等到退场完成才点“开始对局引导”。避免提示盖住后续操作。
- `T-GUIDANCE-INFOBAR-TRACE-05`已trace-only完整跑通。事件顺序：InfoBar出现0.43秒、关闭完成1.33秒、Game2SecondHalf状态确认1.34秒、引导步骤依次确认2.54/11.16/16.68秒、流程完成23.21秒；前后台两份事件日志均确认出现→关闭→引导顺序。S09调整为1.8秒以纳入完整退场动画；S10压至1.7秒，后续镜头总时间保持不变。Trace-only没有视频媒体，旧T-GUIDANCE录屏仍需按新版动作重录。
- 实机操作先将指针移至关闭X，再调用该按钮UIA InvokePattern；直接SendInput点击未能关闭浮层，UIA调用后确认原生BannerPresenter在约167ms内完成退场。其他准备流程会在进入页面前清理残留InfoBar。
- 当前隔离MAIN布局包已重新激活 `builtin`；两套用户提供的切换示例BPUI不用于任何演示或正式画面。


## 内置BPUI包管理操作与实录（2026-12-09）

- 为包管理准备独立 `.capture/environments/PACKAGE`，避免MAIN隔离配置中用户提供的示例包进入列表；真实页面确认只存在builtin及由builtin新建的演示副本。
- `T-PACKAGE` 现在真实执行：从builtin创建临时副本、在管理器内切回builtin、导出副本、将文件导入并确认覆盖、取消“激活导入包”，最终再核对活动包标签为`(builtin)`。不录制临时副本的赛事前台；所有前台输出Scenario均增加活动builtin UI核验。
- 有效管理器母带：`captures/validation/T-PACKAGE-BUILTIN-09.mkv`。WGC单窗1280×720 FFV1、21.5秒、1290帧、60.0FPS；FFmpeg完整解码通过。抽帧确认界面干净，能看到真实包名称、导出成功、导入状态和builtin活动标签；本Profile未导入或使用`acs2sp_ui_1.0`、`igal_3_bpui`。
- `T-PACKAGE-BUILTIN-01`、`-02`、`-04`、`-05`、`-06`、`-08`均为诊断/失败尝试，禁止作为母带。其中01/02/04/06有未封口视频轨，05/08曾因虚拟化列表定位或待处理导入对话框中断。`-07`虽完整解码，但是桌面全屏画面，含操作系统界面与360安全提示，不作为素材。最终仅采用09。
- 包管理导出验证使用软件真实UI，生成文件位于Git忽略的`captures/validation/`；profile内留下若干builtin派生副本用于重复操作，不涉及任何用户数据目录或相邻仓库。

## 录屏内容抽检补充（2026-12-09）

- `T-DESIGN-BUILTIN-01.mkv`已确认来自builtin Designer，展示真实拖拽/选中态，WGC 1280×720、约17.1秒、59.998FPS，完整解码。数据绑定输入发生在真实属性编辑器，但文本框较窄且焦点停在字符串末尾，完整路径目前不能清晰读出；A15维持partial，需调整焦点和构图后重录绑定镜头。
- InfoBar新版`T-GUIDANCE-INFOBAR-TRACE-05`仅验证操作顺序，没有产生媒体；完整可用录屏仍需重录并保留“新对局已创建”入场、停留及关闭退场动画。


## InfoBar与Designer可读性实录更新（2026-12-09）

- InfoBar有效母带为T-GUIDANCE-INFOBAR-08，替代06/07迭代。S09/S10素材源时间戳修正到BASE轨3.60–7.07秒、15.22–19.74秒；ShotList同步指向INFOBAR-08。流程实录和事件状态确认均通过。
- InfoBar拍摄时移至真实求生者禁用页，避免布局包管理器中出现示例包列表；后台WGC单窗排除了桌面通知。提示完整展开后可读停留约1.2秒，移动到关闭X并UIA关闭，保存原生退场。
- Designer重录T-DESIGN-BUILTIN-03.mkv：1280×720 WGC、FFV1/BGRA、22.634秒、60FPS并完整解码。抽帧确认SurPick0真实拖拽、选中框和吸附反馈；实际拖动PropertyPanelSplitter拓宽右侧属性区，完整CurrentGame.SurPlayerList[0].PictureShown路径在录屏中清晰可读。退出放弃编辑，未保存活动布局。A15已从partial改为captured_verified。

## builtin BPUI约束与动画编辑器采集检查（2026-12-09）

- 按用户最新要求复核所有会输出赛事前台的Scenario：`Team`、`Map BP`、`Manual BP`、`Guidance`、`Match Full`、`Talent`、`Score`、`Designer`、`Animation`、`SmartBP`、`Postgame`均在开录前通过真实UI核验活动包为`(builtin)`；非builtin会直接中止。包管理场景只从builtin建立隔离副本用于文件导入/导出操作，绝不捕获该副本的赛事输出，结束前再次确认builtin。
- 用户提供的`acs2sp_ui_1.0`和`igal_3_bpui`不进入演示前台、不作为录制内容，也不用于署名镜头。可保留在工作区作为用户的切换参考文件；采集流程不加载、不激活、不选择它们。
- 动画节点真实操作有效母带为`captures/validation/T-ANIMATION-BUILTIN-03.mkv`。自动打开动画编辑器的尝试失败，原因是WPF行为卡与编辑按钮的UIA树不完整；尝试导致的临时新行为已通过真实“放弃修改”流程撤销，未保存到builtin。从内置Designer手动打开`CharacterSwapAsSource`后，运行`T-ANIMATION <pid> <graph-hwnd> <output>`即可自动录制并完成鼠标拖节点、端口连线和原生预览；命令退出时自动关闭动画编辑器及Designer并放弃修改。

## InfoBar成片动作确认、POST OCR实录（2026-12-09）

- 用户明确要求将“新对局已创建”作为实际动画镜头：最终可用素材为`T-GUIDANCE-INFOBAR-08-BASE.mkv`与`T-GUIDANCE-INFOBAR-08-FRONT.mkv`。不是只做trace或让提示残留在页面；提示入场后完整停留约1.2秒，真实指针移到关闭X，再由UIA InvokePattern关闭，录入原生退场动画，然后才进入引导。后台1200×1080 H.264、27.767秒、1666帧；前台720×405 FFV1/BGRA、26.784秒、1607帧；两轨均完整解码，观察帧率约60FPS。结束时无InfoBar残留。
- 历史素材：`T-POST-RECORD-08-BASE.mkv`为1920×1080 H.264、16.017秒、961帧，捕获48行OCR文本/5行角色重建；`T-POST-WGC-FRONT-OVER-SOURCE.mkv`为独立1440×810 FFV1/BGRA、3.317秒。它们不同步且没有新版轨迹侧车，已不作为S40/S41候选。
- 新版`T-POST-WGC-02`同次输出三条轨：SOURCE 1920×1080 H.264、118.584秒、6992帧、58.962FPS；BACKEND 1010×800 H.264、40.717秒、2354帧、57.814FPS；FRONT 1440×810 FFV1/BGRA、13.017秒、749帧、57.540FPS。三段均完整解码，分别配`.events.json`/`.cursor.json`，抽帧未见鼠标图像或Codex覆盖层；事件UTC/单调时钟标记识别开始、OCR结果及GameDataWindow出现时间。
- 真实识别产生48行文本与5行玩家/角色重建，玩家名/部分角色误识、统计列有空值。最终builtin GameDataWindow只显示Gr监管者的蜘蛛统计（33次命中等），求生者表格仍空。S40/S41改为真实OCR进行状态和可见的监管者结果快速镜头，不伪称完整准确回填；`AssetList`、`ShotList`、`Storyboard`已切换到T-POST-WGC-02，未沿用旧take的源时间码。
- POST识别Scenario按`-BACKEND`文件名生成统一takeId，并在同次场景里分别WGC记录源图、后台和结果窗。隔离profile的GameDataWindow通过桥接命令关闭，未留窗口挡住后台。

## WGC静态窗口刷新、队伍演示与进程重启（2026-12-09）

- 定位到单窗WGC在静态透明窗口停止提交新合成帧后会卡住的原因。采集器对目标HWND周期调用`RedrawWindow`并同步`DwmFlush`，只请求重新绘制现有UI，不改业务状态。静态builtin BP窗口实测`WGC-REFRESH-DWM-CHECK.mkv`为720×405 FFV1/BGRA、8.2秒、492帧、60FPS CFR；FFmpeg只报告4个重复帧，录制按时封口。集成到`Recording`后也以相同规格实测`WGC-REFRESH-60-CHECK.mkv`，后续T-TEAM-04无超时且前台文件封口。
- `T-TEAM-04`真实UI连续母带完成Wolves与Gr JSON导入，主队色输入`#FF337FB9`，Wolves名单上/下场，并按规划操作Gr_mlx下场→Gr_Jin上场→Gr_mlx回场。事件日志确认业务快照，抽帧看到Wolves三名上场角色和Gr_mlx。后台1920×1080 H.264、51.6秒、3036帧、约58.8fps；builtin前台WGC原生720×405、FFV1/BGRA、51.534秒、3092帧、60FPS CFR，FFmpeg有225个重复帧。帧率接近但未完全达到60个独立帧/秒，A08仍标partial_capture。
- 自动化工具增加`restart <PID> <exe> <dataRoot>`，仅重开带隔离标记且Core哈希匹配的capture runtime；自动关闭只会点击产品文本精确为“是否确认退出”的确认按钮，碰到别的对话框会停止。以真实MAIN进程执行launch PID 47400→restart PID 18324，确认旧进程退出且新PID有“后台管理”窗口；Profile保持`.capture/environments/MAIN`。补充`double-click`与坐标双击命令，普通click、拖拽、组合键和窗口位置命令在代码与实机记录中可用。

## 采集画面尺寸与指针策略更新（2026-12-10）

- 按最新Review，常规Scenario现在保留软件各窗口创建时的实际尺寸，只移动窗口位置；不再把后台强制改成1200×1080，也不缩放Designer、动画编辑器或GameDataWindow。素材后期再按构图放入1920×1080母版。SmartBP虚拟视频源仍按真实素材尺寸打开，作为业务输入窗口。
- 新增`startup-capture <exe> <dataRoot> <output.mkv> <seconds>`：先启动桌面录制，再启动隔离软件进程；窗口使用产品默认尺寸，录制覆盖软件启动动画。旧录制文件不会自动修改，需要复录时使用新命令或更新后的Scenario。
- 桌面DDA、GDI与WGC的FFmpeg输入全部硬性禁用指针绘制/捕获；事件日志写`cursorIncluded=false`。后期再独立合成设计好的鼠标动作。
- 构建通过后会对`startup-capture`做一次隔离运行验证；旧素材的尺寸/鼠标状态仍以各自原始母带为准，不能用新设置追溯性地声称已经清除指针。

## 全链路改为WGC及启动窗口实录（2026-12-10）

- 当前`Recording`不再提供DXGI/DDA或GDI视频输入分支。产品单窗使用FFmpeg `gfxcapture=hwnd=...`（WGC窗口捕获）；启动前采集和需要多窗口/文件对话框上下文的参考轨使用`gfxcapture=monitor_idx=0`（WGC显示器捕获）；两者都显式设置`capture_cursor=0`。透明前台单独保存FFV1/BGRA，保留Alpha。FFmpeg窗口捕获要求HWND已存在，因此启动动画必须走先开录的显示器WGC；本轮没有建立虚拟显示器，也没有仿制启动动画的临时WPF Demo，直接实录产品自己的启动过程。
- 将双轨Scenario的黑色采集底板从仅覆盖前台后方改成铺满采集显示器，再把原尺寸产品窗口置于黑底之上，屏蔽窗口下方/旁侧的Codex、桌面与通知。正式UI操作由PromoCapture的SendInput和产品UIA完成；不会使用Codex Computer Use鼠标录入。独立记录的`.cursor.json`供后期重制指针，不把鼠标光标烧进视频。
- `T-STARTUP-04.mkv`是本轮真实应用启动候选：黑底WGC显示器轨，1920×1080 H.264，文件15.7秒、完整解码86帧；采集前景窗口保持创建时默认大小，事件记录的首次窗口出现时间约为首个视频帧后0.05秒，录制中无系统/Codex指针。`.cursor.json`保存1131个轨迹采样点与独立单调时钟。抽帧见真实neo-bpsys启动Splash（约3.05秒素材点出现）转入后台UI；稳定段出现网络内容`Loading Failed`，所以只将启动区间作为候选，不把长静态尾段列为正式母带。平均帧数/时长是5.48帧/秒，不能将该静态主导文件描述为60个独立帧/秒；动态启动片段需进一步按逐帧时间确认后再入时间轴。`
- `T-BP-03-FRONT.mkv`已目视抽检为真实builtin前台画面，WGC HWND、1440×810、FFV1/BGRA并保留透明通道；对应后台和前台都有`.events.json`与`.cursor.json`，角色/禁选业务操作由UIA状态快照核验。此前DXGI录制如`T-BP-02`、`T-MAP-03`等只保留作历史验证，不因代码切换而追溯改称WGC，也不作为“全WGC”正式镜头素材；重采后另起take编号。
- 真实双轨集成验证`T-TEAM-WGC-07`：完整执行Wolves/Gr JSON导入、主题色与场上轮换；`-BASE.mkv`为全屏黑底WGC monitor 1920×1080 H.264、76.267秒、4345帧，`-FRONT.mkv`为builtin独立WGC HWND 1440×810 FFV1/BGRA、75.917秒、4343帧，均完整解码。文件框抽帧确认在黑底上显示，Codex/桌面内容未露出；透明Alpha抽样0–255；两轨`cursorIncluded=false`，对应轨迹文件记录61项操作/事件和4932个点。平均56.97/57.21帧/秒，不宣称独立60FPS，后期按60FPS母版处理真实可变帧时间。
- 首次黑底双轨尝试`T-TEAM-WGC-06`因旧脚本把鼠标移到默认窗口外侧，无法滚动到客队导入按钮，流程在文件框前中止，文件只作诊断；已将滚轮位置改为目标客户区可见视口中心，并在07完整复采。窗口尺寸保持软件创建时的原值，UI滚动按当前窗口范围定位。

## 动画编辑器自动打开及原生坐标复核（2026-12-10）

- 动画场景现可由`scenario T-ANIMATION-AUTO <PID> <profileRoot> <output.mkv>`完整自动启动：检查builtin活动包、打开v3 Designer、滚动并选中内置BpWindow的SurPick0、展开“动画/行为”、打开`CharacterSwapAsSource`图编辑器；收尾时关闭节点编辑器与Designer，并放弃临时修改。动画图窗口启动前不再依赖人工操作。
- 源码XAML显示BehaviorExpander位于属性滚动区底部；实机Designer原生为1280×720，节点编辑器实际窗口为1280×760。行为卡与打开按钮虽能目视辨认，却未完整暴露UIA；脚本通过UIA滚动/选择，再按WGC截图实测窗口内的卡片和按钮位置执行SendInput。节点坐标按1280×760原生画布校准，避免把旧1920×1080坐标比例误用于响应式布局。
- 有效素材为`captures/validation/T-ANIMATION-AUTO-14.mkv`及匹配的`.events.json`、`.cursor.json`。WGC单HWND录制1280×760、FFV1/BGRA、21.567秒、60/1帧率；FFmpeg全片解码无错误。事件标记记录添加Delay节点、连接Parallel.Branch2→Delay.In及启动/停止原生预览；抽帧目视确认端口线实际连接，执行日志无不兼容提示。视频本身禁用鼠标绘制；轨迹侧车记录1313个采样点、14个输入动作，屏幕坐标和录制局部坐标均与目标HWND关联。
- `AUTO-10`/`AUTO-12`仍用旧1920×1080缩放坐标；`AUTO-13`显示端口不兼容错误。它们明确为诊断素材。AUTO-14脚本以ExitCode 0完成并关闭了Designer/节点图；当前尚未把整段录屏标成60个独立的新鲜帧/秒，具体动态帧时间仍以WGC采集时间戳为准。
- 导航菜单滚动现在优先使用UIA ScrollPattern，减少鼠标坐标落在屏幕边界之外导致的`SetCursorPos`失败。建立Designer UIA树时增加短暂重试，覆盖WPF窗口刚创建时的间歇性UIA连接超时。
- 新增仓库根`README.md`说明WGC窗口/显示器捕获边界、原生尺寸规范、无光标视频及轨迹侧车、真实启动捕获流程、自动动画采集命令和已验证媒体。

## WGC对局引导与InfoBar重录（2026-12-10）

- 有效双轨素材：`captures/validation/T-GUIDANCE-WGC-01-BASE.mkv`和`-FRONT.mkv`。全程分别捕获真实后台HWND与builtin透明BP前台HWND；后台1010×800 H.264、27.167秒；前台1440×810 FFV1/BGRA、26.850秒。两轨均完整解码，保留各自原生宽高比。
- BASE/FRONT分别配`.events.json`与`.cursor.json`；后台轨1773个鼠标轨迹采样/19个动作，前台轨1659个采样/19个动作。事件与轨迹使用各自WGC首帧的单调时钟起点，实测媒体起点约差0.966秒；配对时应按sidecar时间戳校准，不能直接套旧录屏时间。
- 后台事件标记：InfoBar可读出现2.33秒、UIA关闭4.40秒；BanSur 5.64秒、BanHun 13.97秒、PickSur 19.19秒。2.8秒抽帧显示真实“新对局已创建”InfoBar，关闭后抽帧确认无残留。前台抽帧显示内置BP的队伍、阵容、地图和Game2下半布局，Alpha采样范围0–255。
- 两条视频均为指定HWND WGC源、`cursorIncluded=false`；实际输入仍由SendInput/UIA完成。视频抽帧未见Windows或Codex鼠标、点击提示、桌面通知或黑色遮罩进入窗口图像。此母带覆盖S09/S10；S11/S12拼音选角仍由角色BP母带承接。
- `planning/ShotList.json`和`Storyboard.md`已将S09/S10切到该take，并分别记录BASE与FRONT的素材源区间；`AssetList`已把A26范围收窄为引导镜头并标为captured_verified。更长前台停留不是本轮成片需求。

## WGC刷新策略对照与真实启动候选（2026-12-10）

- 对WGC窗口源做刷新开关A/B时发现分支条件耦合错误：`PROMOCAPTURE_DISABLE_REFRESH=1`曾令窗口源请求落入显示器捕获分支。失败诊断 `T-ANIMATION-AUTO-15.mkv`因此实际录到整块桌面（1920×1080，含Codex/其它窗口），尽管元数据误写为`wgc-window`；明确弃用。修正后，窗口捕获与是否运行RedrawWindow/DwmFlush循环独立决策，并已Build 0警告/错误。
- 修正后的无刷新录制 `T-ANIMATION-AUTO-16.mkv`确实是1280×760 WGC HWND，抽帧确认完整动画编辑器、Delay节点、有效连线，画面未烘焙鼠标或桌面。然而无刷新时仅收到143帧，文件未正常封口，ffprobe报EOF前截断、事件退出码-1；仅诊断。保留刷新时的 `T-ANIMATION-AUTO-14.mkv`有1250帧/21.567秒，FFmpeg平均写入63fps（墙钟速度1.09×），UI交互与预览无错误。刷新环在当前机器保障WGC连续取帧，默认保留；均不能仅凭流名义60fps宣称全程每秒60个新帧。
- 按进程启动前开录重采 `T-STARTUP-05.mkv`：WGC monitor 1920×1080，H.264，95帧/17.25秒，完整解码；显示器黑底隔离其它桌面，使用真实neo-bpsys Splash及默认1010×800后台，Startup事件准确记录窗口出现时间，配套 `.events.json`/`.cursor.json`。抽帧可见Splash和后台稳定画面，未见桌面、系统/Codex光标或点击覆盖。平均5.51帧/秒，较长静态/重复段明显，列作额外候选而非60FPS验收母带；不改52镜时间轴。
- 更新 `planning/AssetList.md/.json` 将A27关联到T-STARTUP-05；既往T-STARTUP-04（Loading Failed）和两条刷新诊断不作为正式候选。根README补充采集原则与当前验证状态。

## SmartBP新版WGC同步与游标验收（2026-12-10）

- 本轮应用户要求将采集方案统一为WGC：软件已有HWND时按独立窗口录制；启动动画在窗口创建前由WGC显示器源开录；显示器参考轨仍属于WGC。未建立虚拟显示器，也未制作替代启动画面的临时WPF Demo。透明BP前台仍以WGC HWND / BGRA独立录制。WGC视频与静态截图输入都显式禁用系统鼠标绘制，真实输入由PromoCapture SendInput/UIA执行，另录`.cursor.json`。
- 调整`SmartBpVideoSourceWindow`为待命状态：真实比赛MP4定位到指定偏移后暂停，只有SmartBP已开始WGC源捕获且全流程识别确认启动后才放行播放。这样后台导航、内置包校验和模型加载耗时不会提前消耗录像；`.events.json`记录播放放行时间，`.source.json.state`记录播放器时钟。
- SMART隔离环境原来没有配置可用OCR模型，导致按钮提示“请先下载并切换可用的OCR模型”。本轮仅在`.capture/environments/SMART`配置已选的`zh-cn-v5-mobile`并把现有模型缓存复制到该环境的AppData，不更改主程序或相邻主仓库。随后`T-SMART-WGC-10`真实识别启动成功。
- 当前有效的代表性SmartBP采集是`captures/validation/T-SMART-WGC-10-BACKEND.mkv`（WGC HWND，1010×800，FFV1/BGRA，153.984秒，8758个解码帧，完整解码，平均56.876个解码帧/秒）和`T-SMART-WGC-10-FRONT.mkv`（WGC HWND，1440×810，FFV1/BGRA，149.300秒，8338个解码帧，完整解码，平均55.847个解码帧/秒）。两轨独立录制，开始/首帧/媒体时间需按各自sidecar对齐。`.events.json`记录流程启动、视频放行及SmartBP识别快照；鼠标侧车分别记录9183和9322个采样点、34个动作。多处抽帧可见真实builtin前台、后台页面状态变化及“已同步到Step 6 PickSur[3]”进度提示；抽检画面未见系统指针、Codex光标、点击提示或调试标记，透明前台Alpha保留。
- `T-SMART-WGC-10`的业务快照由Game2SecondHalf / BanSur推进至step 7 / DistributeChara，确认了WGC源捕获、Paddle OCR、自动应用和引导联动。录像源的实际角色/队员不等于目标宣传片阵容；部分映射与MAIN指定选手不完全一致，不能作为目标阵容的最终出镜母带或宣称全388秒赛事无缝识别。A14仍为`partial_capture`。
- `T-SMART-WGC-08`（95秒偏移、45秒窗口）完成WGC双轨和真实OCR，但引导只停在BanSur，诊断；`T-SMART-WGC-09`（100秒偏移、60秒窗口）阶段识别仍有时序偏差、引导未推进至目标终点，诊断；`T-SMART-WGC-06`有OCR未就绪/源捕获未就绪弹窗，诊断。较早的`T-SMART-17`曾推进到DistributeChara，但无新版光标侧车，归档为历史验证。均由A14明确标注，不再默认作为正式候选。
- 抽帧核对文件：`captures/validation/SMART10-BACKEND-70.png`、`SMART10-BACKEND-120.png`、`SMART10-FRONT-70.png`、`SMART10-FRONT-120.png`。输出记录全部使用原生HWND尺寸；1920×1080只用于母版和WGC显示器参考轨。

## 启动素材复采与事件/轨迹时间基准修正（2026-12-10）

- 复核启动母带时间戳时发现，先前将首条FFmpeg `-progress`报告当成首帧时刻，会令事件和游标时间整体提前；`T-STARTUP-09`后台可见事件旧值为媒体-0.03秒，但抽帧稳定后台实际约在第4秒。现`Recording`、`CursorTimeline`统一以FFmpeg进程启动单调时钟为媒体零点，progress时刻/时间仅保存为诊断值。新`T-STARTUP-10`侧车记录后台出现媒体3.754秒，抽帧第4秒已经稳定显示后台，映射相符。旧录制侧车未追溯重写；新采集才应用修正。
- 启动采集第一次二次运行`T-STARTUP-06`发现脚本遗留了上次启动进程，输出只包含“程序已在运行”警告，列为失败诊断。已修改`startup-capture`：开录前检测同runtime残留进程并中止；录制封口后按产品正常退出流程关闭本次进程。`close`现在识别精确中文及英文退出确认文本，不会响应其它模态窗口。T-STARTUP-10运行回传`launchedProcessClosedAfterCapture=true`，进程PID在检查时已退出。
- 为稳定首页外观，仅在忽略的`.capture/environments/STARTUP-TAKE/AppData/Config.json`把`ShowAfterUpdateTip`设为false，折叠首页更新说明（其中有远端`Loading Failed`文本）；没改产品源码/正常安装配置。新候选`captures/validation/T-STARTUP-10.mkv`是WGC显示器1920×1080 H.264、18.95秒、138帧，完整解码；抽帧验证黑底→原生Splash→原生1010×800后台稳定画面，未见桌面或光标覆盖。Splash动画主体约媒体3–4秒，按PTS保留VFR，全片7.28个解码帧/秒；尚未达到“稳定60个独立动态帧/秒”验收，仍是额外候选，不进入52镜时间轴。关联`.events.json`、`.cursor.json`，Asset A27已切至T-STARTUP-10。
- 时间零点修正后以真实节点拖拽场景复采`T-ANIMATION-AUTO-18.mkv`：WGC HWND原生1280×760 FFV1/BGRA、21.117秒、1229解码帧，完整解码，58.20个解码帧/秒；事件/光标侧车1275个样本、14个动作。拖拽Delay节点的光标button-down/up为媒体4.337/6.093秒，连接端口为8.509/10.259秒；抽帧时间序列显示拖入节点、完成连线及运行预览依次发生。视频元数据`cursorIncluded=false`，窗口独立捕获且无Codex覆盖层。对照旧脚本的进度报告时刻，本次样本的FFmpeg进程启动与首次progress相差485.95毫秒；侧车不再用该progress延迟推移媒体零点。
- `dotnet build tools/PromoCapture/PromoCapture.csproj --no-restore`通过，0警告/0错误。启动与动画两段均用`ProbeRecording.ps1`完整解码并实际查看抽帧；旧52镜没有因此盲目重录。

## WGC全链路采集复核与素材索引更新（2026-12-10）

- 采集工具现将WGC首个实际视频帧作为每条媒体自己的0秒。`Recording`在输出视频滤镜中以`showinfo`取得首帧HostTicks；events/cursor仍保留FFmpeg启动单调时钟作诊断，首帧前动作可为负媒体秒。每个窗口独立录制时必须以各自`firstVideoFrameHostTicks`和UTC映射，不能直接对齐两个文件的媒体秒。`CursorTimeline`标签已改为首帧时间基准。
- 常规产品窗口不统一缩放或最大化；录制文件使用WGC HWND原生尺寸。启动时目标HWND尚不存在，使用启动前已经运行的WGC显示器捕获并在黑底上保留真实软件窗口。没有建立虚拟显示器，也没有制作仿制启动画面的WPF Demo。FFmpeg video/screenshot输入仅使用`gfxcapture`；系统鼠标绘制关闭。真实鼠标操作继续用SendInput/UIA，独立轨迹记录在`.cursor.json`。
- 启动候选`T-STARTUP-11.mkv`：真实软件进程、WGC显示器、1920×1080 H.264、17.150秒/130帧，全片完整解码。抽帧确认黑底→产品Splash→默认1010×800后台，无桌面/光标叠层。Splash媒体3.450–4.500秒采到55帧，平均帧间隔19.4ms、最大66ms；全片VFR均值7.58帧/秒主要因为静止段未填重复帧。启动段动态接近60fps但仍有间隔，保留额外候选，不改52镜时间轴。新脚本拒绝同runtime残留进程并在收尾正常关闭本次启动进程。隔离STARTUP profile仅折叠更新提示；不改正常配置或产品代码。
- 动画母带更新为`T-ANIMATION-AUTO-19.mkv`：真实自动打开Designer与动画图，拖入Delay、连接`Parallel.Branch2→Delay.In`并运行预览。WGC HWND 1280×760 FFV1/BGRA，20.934秒/1212帧，完整解码，约57.896FPS。抽帧及事件/动作顺序核对通过；`.cursor.json`1273采样、14动作，视频无光标。S29–S32已改用新首帧时间码；退出时放弃编辑，没有保存builtin布局。
- 引导母带更新为`T-GUIDANCE-WGC-02`。两路WGC HWND分别为后台1010×800 H.264、27.417秒/1555帧/56.717FPS，以及builtin前台1440×810 FFV1/BGRA、27.334秒/1554帧/56.852FPS；完整解码与抽帧核验通过。InfoBar真实入场、停留及UIA关闭退场：后台打开2.753秒、关闭4.881秒；其后BanSur 6.213秒、BanHun 14.776秒、PickSur 20.114秒。前台事件按自己的首帧分别为1.423、3.551、4.883、13.446、18.784秒。视频无鼠标/Computer Use图像，轨迹侧车保留真实操作。S09/S10与Asset A26已切到该母带新范围。
- 赛后识别新版`T-POST-WGC-03`：SOURCE WGC HWND 1920×1080 H.264、117.184秒/6856帧/58.506FPS；BACKEND原生1010×800 H.264、39.484秒/2252帧/57.036FPS；FRONT原生1440×810 FFV1/BGRA、12.984秒/743帧/57.224FPS；三轨全片完整解码并目视抽帧。`.events/.cursor`各以本轨WGC首帧起算。真实OCR为48行文本、5行角色数据；玩家名/部分角色错误，数值缺失。结果窗实际展示Gr监管者蜘蛛统计，求生者表为空。S40改为BACKEND 4.036–37.470秒，S41为FRONT 0.857–10.861秒；ShotList/Storyboard/AssetList均更新，不复用旧`T-POST-WGC-02`的时间码，不伪造识别完整。
- SmartBP场景`SmartBpVideoScenario`新增独立`-GAME.mkv` WGC HWND输出，使真实输入游戏源与后台、builtin透明前台分别留轨，三轨都有独立首帧、events、cursor。`T-SMART-WGC-12`从用户真实录像100秒偏移开始播放80秒。GAME 1920×1080 H.264、158.117秒/8235帧/52.082FPS；BACKEND原生1010×800 FFV1/BGRA、157.384秒/8706帧/55.317FPS；FRONT原生1440×810 FFV1/BGRA、152.467秒/8218帧/53.900FPS，三轨完整解码。GAME文件媒体时间71.824秒标记实际放行播放；源时间100–180秒，先等待识别准备，故游戏媒体与源视频时间按`.source.json.state`/events映射。三轨均`cursorIncluded=false`，每轨有约54–60Hz样本和34个输入动作。抽帧确认真实游戏Ban/Pick与前台内容变化，无系统/Codex鼠标和调试覆盖。
- SmartBP最终真实状态是Game2SecondHalf、`DistributeChara`、step 7；自动识别推进到角色分配，但角色应用为心理学家重复、守墓人和机械师，猎手仍未识别，玩家/角色映射与指定宣传阵容不同。故A14仍是`partial_capture`，S20–S22标部分可用、保持镜头级入出点待逐帧复核；源视频210–230秒的猎手确认段未被本take覆盖，S23/S24仍计划中。不得称为完整赛事无误识别，也不把预设状态当成识别结果。
- 三轨WGC实测动态帧数约52–57FPS，低于成片60FPS目标；保持原始时间戳，不做插帧或CFR重复帧伪装。不得将容器声明`60/1`写作60个独立新帧/秒。代表性操作、引导、前台、动画、SmartBP、POST素材均已抽帧检查，更新了根`README.md`、工具`README.md`、AssetList、ShotList和Storyboard。所有本地媒体、截图及Probe输出仍被Git忽略。

## SmartBP后段三轨WGC复采（2026-12-10）

- 按审核意见，宣传片采集统一使用WGC：软件窗口使用`gfxcapture=hwnd`，需要窗口尚未创建或保留桌面上下文时使用`gfxcapture=monitor_idx=0`。素材仍按应用窗口自己的原生宽高比例保存；1920×1080仅为最后合成画布。普通窗口采集效果对应OBS的单窗口捕获，不会把其它桌面窗口录入；独立Popup若未被目标HWND包含，需用独立WGC窗口或WGC显示器补拍。启动Splash先录WGC显示器，再启动真实进程，未虚构启动动画。
- 新增真实源区间复采`T-SMART-WGC-13`：GAME 1920×1080 H.264，236.650秒/11771帧/49.740FPS；BACKEND 1010×800 FFV1/BGRA，236.550秒/13016帧/55.024FPS；FRONT 1440×810 FFV1/BGRA，233.017秒/12045帧/51.692FPS。三路独立WGC HWND、各自首帧媒体零点、events/cursor侧车，完整解码并抽帧。识别确实推进到Game2SecondHalf/PickHunTalent并输出厂长；求生者仍重复心理学家、漏排记者，不能用作目标阵容正式素材。
- 新增早段和显式身份诊断`T-SMART-WGC-16`：GAME 1920×1080 H.264，257.317秒/12034帧/46.767FPS；BACKEND 1010×800 FFV1/BGRA，257.234秒/13801帧/53.652FPS；FRONT 1440×810 FFV1/BGRA，253.850秒/12557帧/49.466FPS。试录在PromoCapture隔离演示夹具给样例选手配置源视频身份ID，未修改主程序；重录后仍有角色重复及猎手映射问题，因此该take仅为诊断，身份假设已随Sidecar/业务状态快照保留。
- `T-SMART-WGC-14/15`为更早区间尝试，保留诊断；15的FRONT长文件探测被主动终止，不作为完整解码素材。已有WGC录制均关闭系统鼠标绘制，抽帧未见系统鼠标、Codex Computer Use光标、点击提示或调试标记；游戏源画面本身已有内容不做修饰。真实操作轨迹在各自`.cursor.json`，业务触发记录在`.events.json`。
- ShotList/Storyboard将S19–S24的来源更新至新take，但SmartBP镜头精确剪辑入出点仍标为待逐帧挑选。A14依然`partial_capture`；没有将T13/16当成完整目标阵容或整场识别素材。动态帧率实测46.8–55.0FPS，低于60FPS目标，保留VFR原始时戳，不插帧、不补重复帧。已同步根README、工具README、AssetList与结构化ShotList；媒体仍在Git忽略目录。

## 全源区间 WGC 采集诊断（2026-12-10）

- 依用户要求确认正式录屏全走WGC：已创建的产品窗口按HWND单窗捕获，透明赛事前台保留BGRA；启动动画因Splash出现前还没有HWND，先开WGC显示器源，再启动真实产品。未建立虚拟显示器，也未用临时WPF Demo仿制或拼贴启动画面。所有正式视频禁用系统光标绘制，真实操作由PromoCapture SendInput/UIA执行，轨迹另存`.cursor.json`。普通窗口捕获方式与OBS的窗口捕获类似，可单独指定HWND，不会把其它窗口压进素材。
- 新增`T-SMART-WGC-17`从用户给定真实比赛录像源0秒连续播放到388秒结束的三轨诊断。完整解码：GAME WGC HWND 1920×1080 H.264，466.417秒/23662帧/50.731FPS；BACKEND WGC HWND原生1010×800 FFV1/BGRA，466.400秒/25520帧/54.717FPS；builtin FRONT WGC HWND原生1440×810 FFV1/BGRA，463.617秒/24335帧/52.489FPS。每轨均有`.events.json`和`.cursor.json`，用各轨WGC首帧时钟对齐；后台含78条5秒间隔的游戏状态快照及真实视频源时钟。抽查130、175、275秒三轨画面；front抽样Alpha最小0、最大255。画面未见鼠标或Computer Use覆盖。
- 该完整源区间实际自动识别推进至Game2SecondHalf / PickHunTalent，但结束时求生者阵容为心理学家、守墓人、心理学家、记者，猎手厂长；存在重复/错配，且未推进到后续实战/赛后数据。T17仅证明全区间三轨能采到和对齐，不是无误识别母带；A14继续为`partial_capture`，既有52镜镜头与时间码不更改。
- 新take文件都在忽略目录`captures/validation/T-SMART-WGC-17-{GAME,BACKEND,FRONT}.mkv`；抽帧在`.capture/frames/`，不纳入Git。索引已在`planning/AssetList.md/.json`标为诊断素材。静止区间可以少帧，但动态采集实测约50.7–54.7个解码帧/秒，低于60FPS成片规格；保持实际PTS，不插帧或用重复帧掩盖。

## SmartBP角色错位复现与原因定位（2026-12-10）

- 在原先每5秒游戏状态快照基础上，PromoCapture仅为BACKEND事件侧车增加每5秒一次的SmartBP诊断日志尾部（每个日志字段最多12000字符），同步记录真实源视频Position、识别开关和LastError。此改动只作用于宣传片采集器，不改软件业务源码；三路视频仍为独立WGC HWND录制，视频不含鼠标图像，轨迹另存侧车。
- `T-SMART-WGC-18`播放源录像0–约228.45秒。ffprobe流信息/包数为GAME 1920×1080 H.264 303.000秒/14384包，BACKEND 1010×800 FFV1/BGRA 302.867秒/16052包，FRONT 1440×810 FFV1/BGRA 299.117秒/14876包；流名义60/1不代表60个独立新帧/秒，本次未做全片解码验收。抽取三路媒体约253.7秒画面及FRONT约258.6秒画面复核，图像干净，但SmartBP角色状态已经错位。
- 同步日志定位到源约109.9秒：`picked_sur` OCR四槽行夹进一个置信度0.14的误识别“华车”，行内文本由4项变5项；识别器不再使用四个角色框锚点而回退到全局X范围槽位推断，日志实际写出Psychologist/Gravekeeper错后一槽。源约180秒四名角色再次被正确识别；此时GameGuidance已经进入锁定的`DistributeChara`，只补出一项Gravekeeper交换，后续校正没有应用，第三槽保留Psychologist。该因果链来自OCR行、槽位分配、应用事件与最终共享比赛状态的同轴侧车，可重复复核。
- 这是主软件SmartBP识别/自动应用行为，不是采集窗口映射或WGC画面裁切问题。按照本工程不得改主程序的约束，没有伪造/预填角色状态，也没有修改相邻仓库；A14与52镜仍保持partial/待修正素材状态。T18只作诊断，不加入正式镜头时间码。

## 原生窗口 WGC 正式采集核验（2026-12-10）

- 按用户要求，地图BP与角色BP正式候选改为**后台管理 HWND + 赛事前台 HWND 两条独立WGC录制**，不压成桌面参考轨；各窗保持软件原生大小。独立前台保留BGRA Alpha，最终1920×1080只作为合成画布。
- 地图 take `T-MAP-WGC-05`：真实UI选择月亮河公园，将军工厂和圣心医院分给Gr禁用，状态由隔离MAIN共享快照核验。后台`captures/validation/T-MAP-WGC-05-BACKEND.mkv`为1010×800、FFV1/BGRA、16.567秒、990帧、59.757FPS；MapV2前台`...-FRONT.mkv`为1270×170、FFV1/BGRA、14.684秒、877帧、59.725FPS。两轨全片解码；前台Alpha全片范围239–255，BGRA已保留但背景基本不透明。画面无光标，真实点击/拖动轨迹和时间基准侧车齐备。
- 阵容 take `T-BP-WGC-07`：使用builtin BPUI，真实操作先知/古董商/幸运儿/病患Ban、跛脚羊Ban、拼音提交杂技演员/空军/大副/气象学家及歌剧演员。完整比赛快照核对Wolves–Gr、Game 2下半、月亮河公园、全局禁用咒术师/教授/逃脱大师/魔术师/喧嚣及所有指定角色；该BP take发生在本局比分录入前，分数为0–0，ScoreV2后续take另显示3–1及Wolves 0胜0平 / Gr 1胜0平。后台`...-BACKEND.mkv`为1010×800、FFV1/BGRA、68.334秒、4058帧、59.385FPS；透明前台`...-FRONT.mkv`为1440×810、FFV1/BGRA、66.017秒、3916帧、59.318FPS。两轨全片解码，Alpha抽样0–255，核对帧中没有鼠标或桌面覆盖。S11/S14使用后台轨，S12/S16使用前台轨；ShotList按每轨WGC首帧及独立events侧车更新源时码。
- 轨迹侧车分别为每条媒体同名前缀`.cursor.json`与`.mkv.events.json`，记录屏幕/目标窗口坐标、按键、实际动作及目标HWND，媒体零点是该轨首个WGC视频帧时钟；跨窗合成按两轨首帧ticks/UTC校时，不直接将同一数值媒体秒视为同时刻。无光标画面来自WGC HWND单窗捕获和禁用鼠标绘制，操作仍使用真实SendInput/UIA。未用虚拟显示器或仿制启动动画。
- 四条有效轨迹侧车分别含985/857个Map操作位置样本、4287/4159个阵容操作样本，实测采样约63.8–64.1Hz；输入事件轨同步记录真实点击、滚轮和UIA调用，视频不含光标覆盖。
- 取证分类：旧`T-MAP-03`/`T-BP-02`含DXGI底片，保留作历史诊断；`T-MAP-WGC-04`与`T-BP-WGC-05`显示器轨抽帧发现露出桌面，禁用其BASE正式引用；`T-BP-WGC-06`在采集开始前等待UIA前台页签超时，无素材文件。新版Scenario已为Map与Roster后台显式传入WGC HWND，并让builtin活动包已在当前管理页时直接校验，避免重复切页签导致UIA超时。地图桌面漏入片段继续保留供诊断，不覆写。
- 可复用命令（每次换新take名，不覆盖旧素材）：
  ```powershell
  dotnet build tools/PromoCapture/PromoCapture.csproj --no-restore
  dotnet tools/PromoCapture/bin/Debug/net10.0-windows/PromoCapture.dll launch .capture/runtime/neo-bpsys-wpf.exe .capture/environments/MAIN
  dotnet tools/PromoCapture/bin/Debug/net10.0-windows/PromoCapture.dll scenario T-MAP <PID> .capture/environments/MAIN captures/validation/T-MAP-WGC-XX
  dotnet tools/PromoCapture/bin/Debug/net10.0-windows/PromoCapture.dll scenario T-BP <PID> .capture/environments/MAIN captures/validation/T-BP-WGC-XX
  ```
- `dotnet build tools/PromoCapture/PromoCapture.csproj --no-restore`成功，0警告、0错误。未修改或提交相邻neo-bpsys-wpf/文档仓库；正式母带与大型媒体仍在Git忽略目录。


## 全WGC采集路径及SmartBP局部素材复核（2026-12-10）

- 依用户要求，所有视频采集都走FFmpeg WGC。已有产品窗口各自按HWND独立录制，含透明赛事前台的BGRA/Alpha；Splash窗口创建前没有可捕获HWND，`T-STARTUP-11`在进程启动前使用WGC显示器源，录制真实产品启动过程并保留默认后台窗口尺寸。无需虚拟显示器，也没有用临时WPF Demo复刻/拼贴启动动画。显示器捕获只用于该启动窗口前阶段及必要的桌面上下文参考素材；其它普通产品素材优先独立HWND。
- `T-SMART-WGC-19`从真实录像 `E:\_PersonalStuff\ASG\bpsys\OBS-2026-02-28 22-30-48.mp4` 源170秒待命，等WGC输入和全流程识别启动后才放行，最终源时钟到234.35秒。游戏源、后台、builtin赛事前台分别由独立WGC HWND捕获，不把多窗口桌面压平。媒体与事件/轨迹都以各自WGC首帧为零点并保存共享单调时钟，源播放放行媒体时码分别为76.390/75.001/73.380秒；不能直接使用跨轨相同媒体秒同步。
- 全片解码成功并逐轨抽帧。GAME为1920×1080 H.264、141.050秒、7482帧、53.045FPS；BACKEND为原生1010×800 FFV1/BGRA、141.150秒、7826帧、55.445FPS；FRONT为原生1440×810 FFV1/BGRA、135.534秒、7325帧、54.045FPS，单帧Alpha抽样范围0–255。动态实际帧率低于60，不插帧、不CFR补重复帧掩盖采集速度。
- 目视GAME媒体85/135秒、BACKEND媒体85/120/135秒、FRONT媒体85/120/132/134秒。没有Windows鼠标、Codex Computer Use指针、点击提示、其它覆盖层或调试标记。真实交互仍由PromoCapture SendInput/UIA进行，侧车分别记录34个动作与7883/8373/8233个轨迹样本（55.89/59.32/60.74Hz），包括屏幕/录制区域坐标和各HWND的首帧时钟。
- BACKEND源179.72秒快照认出的四名角色为心理学家、守墓人、机械师、记者；之后引导从DistributeChara经过求生天赋到PickHun，源229.58秒识别厂长。FRONT源约228.6秒抽帧有四名求生者和厂长入场；GAME后段画面进入监管者天赋阶段。全段没有走完后续天赋/比赛/赛后识别，宣传片指定阵容也与该真实录像不同，因此A14保留`partial_capture`。S20–S24切换至T19分轨新候选，精确剪点仍需后续逐帧挑选；未改现有52镜时长。
- A14/AssetList、S20–S24 ShotList与Storyboard以及根README现包含准确路径、原生尺寸、帧率、Alpha、共享时钟、游标侧车及限制。采集媒体继续在Git忽略路径。本次没有修改neo-bpsys-wpf或用户文档仓库。


## SmartBP延长WGC复采并核验引导步进（2026-12-10）

- 为捕获T19结束后马上发生的步骤推进，从同一真实源区间重新播放，新增`T-SMART-WGC-20`，三路仍为GAME/后台/builtin透明前台各自独立WGC HWND。源录像170秒开始，最终源时钟241.155秒；自动识别启动且窗口源WGC已运行后再放行。不同轨首帧独立，播放放行媒体点为GAME 77.826秒、BACKEND 76.426秒、FRONT 74.741秒；媒体源/事件/轨迹依每轨`firstVideoFrameHostTicks`对齐，不混用媒体零点。
- 完整解码通过：GAME原生1920×1080 H.264，148.867秒/7582帧/50.931FPS；BACKEND原生1010×800 FFV1/BGRA，148.950秒/8152帧/54.730FPS；builtin FRONT原生1440×810 FFV1/BGRA，144.984秒/7696帧/53.082FPS，Alpha抽样0–255。实际FPS低于60，未插帧/补CFR重复帧。目视抽帧GAME媒体143秒、BACKEND媒体141/144秒、FRONT媒体140/144秒，未见系统或Codex指针、点击提示、桌面覆盖或自动化调试标记。
- `.events.json`和`.cursor.json`均存在；每条轨34个动作，轨迹采样8032/8862/8223点（约53.96/59.49/56.72Hz）。BACKEND源179.90秒业务快照准确识别/应用心理学家、守墓人、机械师、记者；源229.79秒识别厂长；源234.87秒引导由PickHun推进到Step10 `PickHunTalent`。抽帧确认游戏源处于猎手天赋选择画面，builtin前台展示四名求生者和厂长原生输出/入场。没有手工填入角色或角色状态。
- 后续快照仍停留在`PickHunTalent`，没有录到选择/确认猎手天赋后的其余比赛流程与赛后画面。它证实角色映射及引导推进改善，但仍是局部采集，A14继续`partial_capture`。S20–S24采用T20实际分轨时码；旧T19保留为较短有效局部take；未更改52镜成片时间轴。README与AssetList/ShotList/Storyboard已改为最新take。


## SmartBP真实录像剩余区间完整WGC复采（2026-12-10）

- 新增take `T-SMART-WGC-21`，从用户真实素材源170秒开始，播放至播放器报告的388秒结束。SmartBP启动WGC输入采集和全流程识别后才放行播放；游戏源、后台、builtin透明前台各用独立WGC HWND。首帧时钟分轨：GAME/BACKEND/FRONT播放放行媒体时间73.536/72.179/70.562秒，`firstVideoFrameHostTicks`为1307464501236/1307478071827/1307494240112；多轨不得直接比较相同媒体秒。
- 三轨全片解码通过：GAME 1920×1080 H.264，295.250秒/16090帧/54.496FPS；BACKEND原生1010×800 FFV1/BGRA，295.384秒/16711帧/56.574FPS；FRONT原生1440×810 FFV1/BGRA，292.650秒/16133帧/55.127FPS，Alpha抽样0–255。每轨34个动作，轨迹样本17115/17740/18021点（约58/60/62Hz）。抽帧未见系统/Codex指针、点击提示、桌面或调试覆盖。FPS按实测记录，低于60；没有插帧或CFR填充重复帧。
- 44组后台业务快照确认四求生者保持心理学家、守墓人、机械师、记者，监管者厂长，无SmartBP错误。引导依次经过DistributeChara、PickSurTalent、PickHun，源234.87秒到Step10 PickHunTalent。只读检查相邻主仓GameRule.json：Game2SecondHalf.WorkFlow的最后一个动作就是PickHunTalent，因此它是规则末步，不是缺失下一条BP步骤。
- 源388秒（文件时长388.949秒）仍是对局中游戏画面，没有结算/赛后统计；停止回放后SmartBP回到待启动页，复位尾帧不作镜头。长区间证明SmartBP在用户录像剩余全段持续维持正确角色/监管者映射并到达规则末步，但不含赛后识别；A14仍为partial_capture，赛后OCR使用T-POST-WGC-03真实截图。S20–S24切到T21实际分轨时码；T20/T19保留同源短版。本次未修改相邻软件/文档仓库。


## Phase 2.2收尾：英日SmartBP与全镜头索引更新（2026-12-10）

### 英文及日文SmartBP采集

- 源码调查确认软件界面语言由Config `Language`选择（`en_US`/`ja_JP`），OCR模型可独立固定中文V5模型；但识别文本解析通过活动语言的CharacterList名称匹配，当前名称表不能将中文识别名转换成英文/日文角色内部ID。真实英文/日文页读到中文游戏画面但角色解析无结果。因此使用方案B，不修改正式软件行为。
- `data/smartbp-recognition-replay.json`来源于中文版成功take `T-SMART-WGC-21`的真实业务快照和源片时间点。隔离PromoBridge按语言无关的 `Character.ImageFileName` / `GameProgress`调用真实选择与对局引导服务。没有构造OCR文本、置信度或伪造日志；视频模式清楚标为 `recognition-replay`。
- 英语take `T-SMART-WGC-29-EN`：真实WGC GAME 1920×1080 167.717s/8389帧，BACKEND 1080×810 BGRA 167.684s/9109帧，FRONT 1440×810 BGRA 164.950s/8502帧。三轨完整解码通过，前台Alpha抽样0–255。五事件均实际通过业务服务应用；按原播放器位置触发的实测事件源时码相对T21阈值约晚4.6–4.8秒，精确值已写入轨道侧车及A28。视觉抽帧核验英文SmartBP页面和builtin前台。
- 日语take `T-SMART-WGC-32-JA`：GAME 1920×1080 135.017s/6938帧，BACKEND 1080×810 BGRA 176.884s/9864帧，FRONT 1440×810 BGRA 174.350s/9371帧。三轨完整解码通过；前台Alpha抽样0–255。视觉抽帧核验日语SmartBP页、实际引导步骤和builtin前台。五个事件均通过真实业务服务应用；播放器在源219.230秒停住，最后两个事件以源释放时钟继续回放，侧车delta分别为-10.693s、-15.718s。因此成片共享原始MP4相应源秒，不能用日文GAME轨。
- 两个take所有视频均 `cursorIncluded=false`，cursor轨迹独立存储且未发现采样错误。EN/JA不是语言OCR验证。用户无需补提供外语游戏录像。
- `T-SMART-WGC-23-EN`/`26-JA`是实时OCR角色映射诊断；`T-SMART-WGC-30-JA`仅回放1/5事件；`T-SMART-WGC-33-EN`在验证定时回放时播放器停在188.882秒。这些均不作为最终素材。

### 清理过期占位与镜头映射

- S02–S05已改用T-TEAM-WGC-08实录及BASE/FRONT各自时间轴。S06–S08改为T-MAP-WGC-05；S11–S16按T-BP-WGC-07、T-TALENT-05与T-MATCH-FULL-02实际轨道更新；S25–S32分别落到T-DESIGN-BUILTIN-03与T-ANIMATION-AUTO-19。
- S34–S37采用T-PACKAGE-BUILTIN-09真实包操作，活动包最终回到builtin；未展示用户准备的社区BPUI。S38/S39/S50落到T-SCORE-03。S40/S41落到T-POST-WGC-03并保持OCR局限。
- A22/A23/A24从旧的待采集标记改为已有真录制：内置Game Stopwatch列表与实际前台、真实社区市场3DViewerIDV作者/版本条目、以及经典模式切换和EN/zh-CN/ja-JP shell。插件列表镜头需裁掉隔离工具PromoCapture Development Bridge这一条；社区插件只拍真实市场资料，不承诺安装运行。
- ShotList 52镜均已关联素材take或Phase 3视觉元素，并记录源时码/轨道文件；S52仍为Remotion尾板资产。AssetList、Storyboard和索引说明已同步。源视频、录屏、侧车、截图保持.gitignore排除。
- 本次变更仅限宣传片仓库：`tools/PromoCapture`隔离采集脚本/Bridge、`data/smartbp-recognition-replay.json`和规划/进度文档。未改相邻neo-bpsys软件业务源码、用户文档或MotionDirection。


## V13 制作迁移、真实立绘样片与中文粗剪（2026-12-10）

- V13原稿 SHA-256 `43c677512bfd05719e78dd236814b1d1ed774200840eddd584bfe32673f73fe2` 与工作区 `review(3).html` 完全相同；D01–D30帧区间来自同基准提取JSON，60fps、`[0,5761)`、96.016667秒。已将 Chapter→Scene→Shot→Motion 迁入当前规划，旧N/S take证据、资产ID、英日历史矩阵和Windows Motion技术研究分别保留归档。
- 新分镜、素材/三语轨道矩阵、V13中文/EN/JA画面文字和补录要求见 `planning/ShotList.json`、`planning/AssetList.json`、`planning/Storyboard.md`。音乐沿用推荐EDL，未更改；仍需人工听审。
- 真实中文候选复用启动、导入/色盘、地图、BP/引导、ScoreV2、SmartBP OCR、赛后识别、Designer/节点、包管理、经典后台和前台素材。所有跨窗首帧时钟仍按各自 WGC ticks/event 对齐，不能直接用相同媒体秒。EN/JA SmartBP为真实业务事件回放而非外语OCR；经典shell三语已有。
- 从隔离产品运行时取得杂技演员真实 `surHalf/杂技演员.png`（560×622）与`surBig/杂技演员.png`（554×724）。生成 `.capture/delivery/D12-D13-acrobat-alpha-prototype.mkv`：1920×1080、FFV1/BGRA、60fps、240帧/4秒；首帧Alpha实测0–255，保留透明区。起始/抬起/交接/落版/终点参考帧在同目录。它是按V13运动制作的真实立绘层技术样片，不含WPF背景clean plate，也不是最终过场素材；仍需补两张匹配clean plate及真实CutScene天赋输出轨。
- 生成 `.capture/delivery/neo-bpsys-v3-zh-roughcut-v13.mp4`：960×540、60fps、5761帧/96.016667秒。30个镜头段源自本地中文真实录屏与已制作图形；7个尚缺完整镜头显示清楚的待补卡。`.capture/delivery/roughcut-source-report.json`记录每镜素材、真实PTS与仅供粗剪浏览的未核定片头源点。粗剪无音乐，未冒充正式成片。
- D27插件段的独立矢量图层和D30文字尾板草稿分别为 `planning/PluginEcosystemV13.svg`、`planning/BrandEndcardV13.svg`，只作为后期图层，不冒充软件UI。

### 仍需补录

- PU01 / D26：隔离 MAIN-SCORE 上启用 ACS2SP，WGC单独录真实右侧前台；现有ACS2SP take是Game1空槽或带作者字。
- PU02 / D03、D09、D21–D23、D29：英文/日文可读UI短动作与产品输出；沿用现有本地化SmartBP、经典模式，不录外语游戏源。
- PU03 / D25：中文成功导入画面；复用已存在的中文导出与启用及英文完整管理操作。
- PU04 / D04：四名选手依次点击上场；T-TEAM-WGC-08仅有换人/下场动作。
- PU05 / D12–D14：临时布局副本隐藏杂技演员主图后，分别录主BP/CutScene clean plate；补后台天赋点击与过场输出的同步真实轨。
- PU06 / D20：T-DESIGN-BUILTIN-03是Designer HWND录屏，从窗口已经打开后开始；需用真实主程序窗口补父窗点击和Windows原生开窗过程，必要时另录干净WGC参考轨。

## D20/D21 Designer隔离复录（2026-12-10）

- 将现有 `MAIN` profile 完整复制到 `.capture/environments/MAIN-V13-PU06`，从隔离runtime启动真实 neo-bpsys WPF，并使用已存在的 `T-DESIGN-AUTO` 操作和 WGC 工具链；没有修改主程序或采集工具。场景结束后 Designer 按现有流程关闭并放弃布局临时修改。
- 新take `captures/validation/T-DESIGN-V13-01.mkv`：1280×720 FFV1/BGRA、60fps、22.784秒/1287帧；`.events.json`及独立`.cursor.json`齐全，正式画面不烧录光标。事件记录真实SurPick0控件拖动4.158–6.639秒及既有数据绑定20.650秒。代表帧确认真实前台Designer UI。
- ShotList现用1.5–1.6秒Designer可见帧作为D20局部候选、4.1–6.7秒真实拖动作为D21候选，依各轨 WGC 首帧和事件时钟同步。此take在Designer窗口已出现后才开始采集，没有父后台点击/原生开窗过程，也无resize手柄事件，故D20仍缺 PU06、D21仍缺 resize；不将这些动作记为已完成。
- 并行录制的显示器参考轨 `T-DESIGN-V13-PARENT-02.mkv` 已抽查起始、操作中和结尾帧：画面只有后台管理主窗，且整屏包含Codex桌面/侧栏，没有Designer原生窗口出现过程；因此拒绝进入镜头映射，也不作裁切掩盖。该WGC轨仅保留在忽略的validation目录作为失败采集证据。隔离实例已关闭，原`MAIN` profile未触碰；PU06仍需能同时看见后台点击与Designer原生出现的干净窗口录制。

## D20补录光标污染复核（2026-12-10）

- `T-DESIGN-V13-PARENT-08.mkv`曾由显示器WGC录到真实后台页、CUA按钮点击及Designer弹出，但屏幕像素中的指针是Computer Use注入光标，不是实体鼠标指针。cursor侧车在媒体18.293秒记录点击（屏幕坐标747,489）。整条显示器轨以及派生的`D20-clean-parent-open-v1.mp4`、`D20-native-open-v2.mp4`全部拒绝用于镜头或粗剪；不能因点击事件存在而忽略画面指针污染。
- 同一会话的`T-DESIGN-V13-PARENT-08-DESIGNER.mkv`是独立真实Designer HWND WGC：1280×720、60fps、10.9秒、`cursorIncluded=false`，无桌面背景/光标，可用作D20稳定态补充。它开始于窗口已打开后，不含父页点击或原生开窗，因此PU06仍未完成。
- 隔离进程PID 14144已通过现有关闭流程退出，没有保存布局修改；`MAIN` profile未改。交付只引用上述clean HWND轨；所有录屏和预览仍在Git忽略目录。

## PU03 / D25 中文builtin派生包成功导入（2026-12-11）

- 从独立 `PACKAGE-V13-PU03` profile 启动真实中文后台管理器；列表核验无 `igal_3_bpui`、`acs2sp_ui_1.0`，只使用应用内置布局方案复制得到的 `user-layout-scheme-15`。执行创建副本、恢复builtin、导出、导入同PackageId并确认替换、取消激活、确认导入条目及builtin最终活动；未触碰MAIN profile。
- 最终take `captures/validation/T-PACKAGE-ZH-PU03-03.mkv`：FFV1/BGRA，1080×810、60fps、24.267秒；窗口WGC `cursorIncluded=false`；events/cursor sidecar齐全。导出成功事件mediaPTS 10.601s；导入确认18.149s、成功条目18.149s、builtin恢复20.140s、场景结束22.174s。D25中文两段取10.4–11.8s与18.3–21.1s，合计4.2秒。只有隔离profile里生成的`.bpui`留在ignored validation目录，不提交。
- 初次尝试曾运行过期PromoCapture二进制，事件标注旧的IGL/ACS2SP工作流，素材拒收；更新工具后遇到本地化弹窗标题“布局包已存在”，仅补充该标题识别再重录。第二次不完整take停在重复包确认，不使用。工具源码只改 `WaitDialog` 的中文标题匹配。
- 复核发现旧 `T-BPUI-SWITCH-01`画面可见ACS2SP/IGL示例包，旧 `T-BPUI-SWITCH-03`的事件确实执行了IGL/ACS2SP激活，因此D25不再引用它们；按V13把后者留给D26实际布局切换。D25中文粗剪改为只用上述builtin派生包真实动作。窗口本身没有并行前台输出，日本语包管理器UI仍缺；PU03解决的是中文导入成功素材。

## D04 / PU04 复核既有四人上场事件（2026-12-11）

- 对照T-TEAM-WGC-08两轨事件JSON与帧接点，确认原始记录已依次点击Wolves_487、Wolves_Jelly、Wolves_XMX、Wolves_DKing上场。BASE事件PTS为29.670/33.010/36.615/39.644s；FRONT媒体时钟分别为28.286/31.626/35.231/38.260s，首帧HostTicks可解释差值；前台名单从1名到4名依次出现。此前“仅替换/下场”结论错误，PU04不需补录。
- D04仅162帧/2.7秒，粗剪从四次真实状态变化各取短段并硬切，保留后台按钮行与同步前台名单；不叠加光标。52.739s之后DKing下场属于另一动作，不纳入D04。

## PU01 / D26 ACS2SP同MAIN-SCORE真实前台（2026-12-11）

- 在隔离副本 `.capture/environments/MAIN-V13-PU01` 复用MAIN-SCORE业务状态，使用PromoCapture UIA启用本地ACS2SP包；截图核到四名Wolves角色、Gr、月亮河公园、第二局下半场、3–1及W0D0/W1D0。作者字仅为布局自身作者信息，没有后期烧录。
- 以目标HWND `BP 主窗口` 独立WGC采集 `captures/validation/T-PACKAGE-ACS2SP-MAIN-SCORE-PU01-01.mkv`：1440×810 FFV1/BGRA、60fps、10.984s文件；窗口采集元数据 `cursorIncluded=false`，稳定段PTS 1.0–5.5s供D26剪辑；事件与光标采样侧车保留，媒体不入Git。未使用Computer Use。
- 已在隔离副本恢复并核实活动包为 `内置布局方案 (builtin)` 后关闭进程。ShotList/AssetList新增同数据终态源，该次验证先补足同数据ACS2SP稳定输出；后续同步三布局补录见本节之后的追加记录。

## PU01追加 / D26三布局同步双窗实录（2026-12-11）

- 在相同隔离副本与MAIN-SCORE数据下，PromoCapture操作布局包管理器真实选择并确认 builtin→IGL→ACS2SP→builtin；同时分别对后台HWND与前台HWND做WGC窗口采集，未使用Computer Use。管理器源 `T-PACKAGE-LAYOUT-TRIO-PU01-03-MANAGER.mkv` 为1080×810，前台源 `...-FRONT.mkv` 为1440×810，均FFV1/BGRA 60fps、events/cursor sidecar齐全、capture.cursorIncluded=false。
- 两路媒体零点HostTicks分别99461165491与99461170098，相差0.4607ms；对照代表帧，builtin前台稳定3.0–4.5s、IGL 8.0–9.5s、ACS2SP 12.0–13.5s，管理器所选/活动状态与前台输出一致。D26 roughcut按V13左右双窗并置，每段1.5s，源分段与两轨零点同步信息写入 `.capture/delivery/roughcut-source-report.json`。
- 结束时隔离实例活动包恢复为 `内置布局方案 (builtin)`，再关闭；原MAIN profile未触碰。PU01中文三套布局同步画面已完成验证；D26仍标partial，仅因EN/JA本地化布局轨未录。
- 署名核对：V13预期显示“制作：安勒个德啊”与“制作：矢量工作室灯泡、林枫”；ACS2SP本地包名为`acs2sp_ui_1.0-矢量工作室灯泡设计、林枫制作.bpui`、manifest Author为“矢量工作室”，实际前台未显示该署名。按真实画面约束不改包名、不制作覆盖层，标为署名素材缺口。

## PU02 / D26 英文与日文UI同数据补录（2026-12-11）

- 隔离副本设置语言为 `en_US`、`ja_JP`，保留MAIN-SCORE相同阵容与比分；原生PromoCapture UIA操作真实切换布局并对管理器/前台HWND分别做WGC双轨录制。EN有效take为 `T-PACKAGE-LAYOUT-TRIO-PU02-EN-02-MANAGER/FRONT.mkv`，JA有效take为 `T-PACKAGE-LAYOUT-TRIO-PU02-JA-02-MANAGER/FRONT.mkv`，均FFV1/BGRA 60fps、cursorIncluded=false。EN两轨mediaZeroHostTicks差0.16ms；JA差2.08ms。取builtin PTS 2.0–3.5、IGL EN 6.0–7.5 / JA 5.0–6.5、ACS2SP 14.0–15.5s作连续段。
- JA语言设置原文提示准确性不保证；用户布局包名称/说明仍显示来源语言。该素材是实际ja_JP界面，不宣传为完整日文化。V13署名与本地ACS2SP manifest/文件名有出入，真实ACS2SP前台未显示指定位置署名，故不改包、不做后期文字覆盖。
- EN-01取段因漏执行 `prepare MAIN-SCORE` 而显示空 Free Game 且没有布局切换；JA-01未先激活后台窗口，源轨全程builtin，记为archive-only。复核JA-02原始帧确认后端标题、侧边导航、布局包页均为ja_JP本地化；用户包内容保留源语言。剩余PU02为D03、D09、D21–D23、D29的英日UI；既有SmartBP与经典shell不重录。

## PU03 / D25 日文builtin派生包补录（2026-12-11）

- 将隔离的PACKAGE-V13-PU03副本启动配置设为 `ja_JP`，不读取或导入用户提供的BPUI；使用软件内置方案创建副本。PromoCapture现有包场景补齐日文导航/标签/系统对话框定位，仍经真实产品UI操作和WGC窗口采集。
- 最终有效源 `captures/validation/T-PACKAGE-JA-PU03-04.mkv` 为1080×810 FFV1/BGRA 60fps，24.1s，`capture.cursorIncluded=false`。事件已记录builtin活动、派生副本创建、切回builtin、导出成功、同包导入确认、取消立即激活、导入条目可见、恢复并确认builtin及`scenario-complete`。
- D25取PTS 10.4–11.8s（导出完成后稳定列表）与18.3–21.1s（导入成功、builtin恢复），合计4.2s。前三次调试take因日文对话框标题未匹配或前一异步导入仍开着而归档，不选作镜头。
- 日文导航及包管理主要控件已本地化；公告内容、部分操作提示、包内用户标题/说明仍以中文或英文显示。只按实画面标注为日文软件UI，不声称所有内容均已翻译；未录并行前台输出。

## PU02 / D03 英文与日文主题色双窗补录（2026-12-11）

- T-TEAM既有场景增加可选隔离profile路径并识别EN/JA真实前台窗口标题、前台窗口页签及“Enter/Exit”“入場/退場”名单标签；默认旧调用仍指向MAIN，但本轮使用独立TEAM-V13-PU02-EN/JA副本，未改原MAIN profile。
- 英文有效take `T-TEAM-PU02-EN-03`、日文有效take `T-TEAM-PU02-JA-02` 均完成json-teams-and-colors-verified、home-theme-color-applied及scenario-complete。后台1080×810与透明前台1440×810均为WGC FFV1/BGRA，60fps，`cursorIncluded=false`；输入文件选择器有独立窗口轨。
- D03用英文后台PTS 27.1–28.6 / 前台25.5512–27.0512；日文后台26.8–28.3 / 前台25.3483–26.8483。源轨分别按firstVideoFrameHostTicks和home-theme-color-applied事件对齐。画面显示空阵容的队伍主题色反馈，匹配V13镜头。
- EN前一条残片只完成颜色后在中文上/下场标签处中止，JA前一条在日文重复页签处中止；失败素材归档，不用于分镜。仍缺D09拼音/名字查找、D21 resize、D22字号、D23图层重排与D29多语MAIN-SCORE前台。


## V14 MAIN-MRC 迁移与三语复采（2026-12-11）

- 归档V14导演HTML与提取后的30镜/8章时间轴；核对D01–D30帧区间仍为[0,5761)、60fps。只变更MAIN阵容为官方MRC示例与SurPick0机械师，Wolves profile/媒体/日志仍保留为历史。
- 新profile `MAIN-MRC`、`MAIN-MRC-EN`、`MAIN-MRC-JA`和`MAIN-MRC-TRANSITION`。三语T-TEAM有效take为`T-MRC-TEAM-04`、`T-MRC-TEAM-EN-03`、`T-MRC-TEAM-JA-01`；事件侧车核验色盘色相真实拖动/恢复#FF3F4581、MRC/Gr导入及四名队员真实上场。EN-02固定屏幕偏移失败take不选用。色盘popup是独立WPF窗口，事件有效但popup视频未独立采集。
- 中文MRC BP `T-MRC-BP-02`、引导`T-MRC-GUIDANCE-01`、ScoreV2 `T-MRC-SCORE-01`及完整前台`T-MRC-MAIN-FULL-01`均为真实产品WGC/SendInput，配套事件/光标sidecar。英文完整前台有效take`T-MRC-MAIN-FULL-EN-04`、日文`T-MRC-MAIN-FULL-JA-02`，同MRC 3–1终态。T-MATCH-FULL新增三语标题/按钮识别；不改正式软件。
- `T-MRC-TALENT-04`、`T-MRC-TALENT-EN-02`、`T-MRC-TALENT-JA-01`当前有效D14：先真实点击机械师膝跳与回光，再独立WGC录CutSceneWindow与后台HWND，均为MRC 0–0；首帧时钟差zh 1.749ms/en 1.266ms/ja 1.542ms。迁移诊断`T-MRC-TALENT-03` FRONT实际是BP Main Window，保存但不视为D14来源。
- 真实机械师Half/Big PNG原尺寸、RGBA/alpha/hash、原生主BP/CutScene帧、仅清空SurPick0目标图的Clean Plate v2及当前WPF布局/DPI已准备，详情见`planning/MechanicTransitionAssetsV14.md`；最终运动实现另行负责。
- 新版zh粗剪静音/候选音乐版在`.capture/delivery/neo-bpsys-v3-zh-roughcut-v14-mrc-{silent,with-music}.mp4`，960×540、60/1、5761帧、96.016667秒。主BP/天赋/Score与完整前台使用MRC实录；D12/13、D26、D28是明示占位；D22/23沿用已有明示缺口。D27 SVG已校正，不使用箭头/中央汇聚盒。音乐依旧待人耳审听。
- 还缺D03 popup独立画面、D07–D11英日、D15英日专用ScoreV2操作、D26 MRC三语同步布局双窗、D28不含旧MAIN的Classic实录，以及D22/23真实Designer操作。逐镜状态见`planning/V14MrcMigration.md`与ShotList；媒体和sidecar始终留在忽略目录。



## V14 MAIN-MRC 补录收尾（2026-12-11晚）

本节覆盖较早的“V14迁移”待录列表；有效媒体及侧车留在Git忽略的`captures/validation/`。Windows WGC窗口采集显示`cursorIncluded=false`，所有跨窗口时间按事件与各自`firstVideoFrameHostTicks`校准。

### 已新增/确认的有效take

- **D03三语颜色popup：**中文`T-MRC-TEAM-PU-D03-ZH-02`、英文`T-MRC-TEAM-PU-D03-EN-01`、日文`T-MRC-TEAM-JA-02`各含BACKEND/FRONT/COLOR-POPUP。真实PortableColorPicker popup HWND的色盘拖动PTS：ZH 2.5532s、EN 2.4598s、JA 2.5522s；后台同事件PTS ZH 33.3116、EN 37.5865、JA 36.0296；透明前台响应PTS ZH 31.7115、EN 36.1679、JA 34.7584。三语均从`#FF3F4581`拖至`#FF813F47`，空名单前台反馈并恢复原MRC色。每流时间零点HostTicks在ShotList写明。
- **D04中文上场：**复用`T-MRC-TEAM-04`母带。后台MRC_XiaoD/HuaC/Nanako/XiaoX上场点击PTS依次38.2167/41.8427/45.3980/49.1089；前台名单响应PTS 36.9815/40.6074/44.1628/47.8737。ShotList按人逐段映射双轨；没有重复录已满足动作。
- **D05–D10中英日地图/BP：**地图EN `T-MRC-MAP-EN-03` (MoonlitRiverPark 6.9456s、禁 ArmsFactory 9.2056s、SacredHeartHospital 11.2781s)；JA `T-MRC-MAP-JA-01` (7.2749/9.4347/11.5435s)。旧中文`T-MAP-WGC-05`抽帧无Wolves队名、队徽、选手字样，继续复用。地图前台本地化片及三语MRC BP板都单独映射。
- **D07–D10本地化引导/角色BP：**EN `T-MRC-GUIDANCE-EN-01`、JA `T-MRC-GUIDANCE-JA-01`有后台引导与前台当前/全局禁用状态。角色BP使用ZH `T-MRC-BP-02`、EN `T-MRC-BP-EN-01`、JA `T-MRC-BP-JA-04`；每语四个真实检索/提交和前台反馈已拆段。ZH query jxs/kj/dafu/qixiangxuejia；EN Mechanic/Coordinator/First Officer/Meteorologist；JA kkgsh/kgn/ittoukoukaishi/kishougakusha。JA的kkgsh真实结果是机械师（機械技師），不是杂技演员。
- **D15英日ScoreV2：**`T-MRC-SCORE-EN-03`、`T-MRC-SCORE-JA-03`均含后台和透明前台独立轨。真实Run及3–1结果可用；后台/前台结果事件PTS分别EN 5.7017/4.5073s、JA 5.8214/4.2500s。比分契约MRC 3–1，系列MRC W0D0 / Gr W1D0。
- **D20/D21三语Designer：**有效take组为ZH `T-DESIGN-V14-ZH-02`、EN `T-DESIGN-V14-EN-01`、JA `T-DESIGN-V14-JA-01`；三段分别录真实父窗按键、原生Designer HWND稳定画面、斜向拖动与右下缩放手柄。D21事件区间ZH 3.5312–8.8398s、EN 3.4395–8.7791s、JA 3.4335–8.7835s。中文代表帧显示SurPick0宽高141×161→205×208.5。操作均用PromoCapture/SendInput；关闭时放弃活动布局更改。
- **D26同数据三语三布局：**ZH `T-MRC-LAYOUT-TRIO-ZH-01`、EN `...EN-01`、JA `...JA-04`各有MANAGER/FRONT双轨，同MAIN-MRC-SCORE状态真实builtin→IGL→ACS2SP；操作/可见前台事件和两条流各自HostTicks见ShotList。操作完成后profile恢复builtin。原D26 EN/JA Wolves来源转历史。署名“制作：安勒个德啊”及“制作：矢量工作室灯泡、林枫”只加入前台预览下方后期独立文字层，不改BPUI。
- **D28三语Classic：**`T-MRC-CLASSIC-ZH-02`、`T-MRC-CLASSIC-EN-01`、`T-MRC-CLASSIC-JA-01`隔离profile真实录原生classic HWND；快照均为MRC/Gr、Game2SecondHalf、3–1与系列比分。现代后台参考替换成同语种MRC ScoreV2素材，旧Wolves modern/classic片移到legacySources。

### 实际剩余缺口和失败记录

- **D11：**三语`T-MRC-BP-*`确认MRC四名求生者及歌剧演员监管者，倒计时也录到；实际进入游戏加载/原生对局仍没有证据，当前只作候选，不标完成。
- **D22：**尝试将真实文字控件Timer字号从当前实际值调大；本地化属性面板的字号属性行未被PromoCapture UIA可靠检索，未接受或保存字号修改。诊断take `T-DESIGN-V14-JA-02/03/04-D22-FONT`不进入正式素材。异常后曾出现原生“未保存の変更”框，流程现在在`finally`中先识别打开的模态框、点击“変更を破棄/放弃修改”并等待设计器关闭，之后才退回主窗口；不会将布局保存。D22仍缺有效镜头。
- **D23：**没有完成真实图层列表重排并确认画布遮挡关系变化的有效take。
- **D24：**已有中文`T-ANIMATION-AUTO-19`真实Delay节点拖入/连线；英日局部化节点操作本轮未采。
- D12/D13由独立机械师转场任务负责；D27使用定稿C方案后期动效，不录插件UI。未重制粗剪、未开正式Remotion成片。

代表帧联系表：`.capture/delivery/v14-mrc-review-contact.png`；源图`captures/validation/review-frames/`。正式逐镜时码/状态见`planning/ShotList.json`和`planning/V14MrcMigration.md`。
