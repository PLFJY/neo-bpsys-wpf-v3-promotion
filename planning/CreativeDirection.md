# neo-bpsys 宣传片：创意方向（Review 3）

> 2026-12-09 · 人工 Review 稿 · **70.60秒 / 52镜 / 3840×2160 / 60 FPS / 16:9 / 无旁白**。
> 原曲继续连续使用69.90–140.50秒。此次重写功能编排，不进入采集或视频实现。

## 核心方向

这是一部功能宣传片。让观众记住具体的操作优势、可编辑的前台和真实识别能力：导入队伍就能配置上场，拼音检索迅速定位角色，按游戏里的方位选择天赋，对局引导把当前步骤、计时和待选位置亮出来，操作落到赛事前台；前台的布局、绑定和动画可以编辑，布局包可以分享切换；智慧BP把真实游戏禁选写入软件。

全片采用产品演示蒙太奇。操作特写、完整前台、编辑画布、节点图和真实游戏确认交叉出现，用输入→结果、同形构图、原生动画动作点衔接。没有固定角色视角，也不做贯穿全片的一镜到底。不同功能可以使用不同演示配置，场景切换要让观众看懂，不把不同比赛伪装成同一次操作。

开场直接给狼队/GR完整赛事前台，然后进入队伍导入、主题色、上下场和地图；接着开始对局引导，人工下一步带出待选框呼吸，再进入拼音与天赋的真实操作。短暂音乐抽空给歌剧演员入场，第一次Drop落到完整指定阵容。之后以独立BO5录像证明智慧BP，再进入v3画布、绑定、事件、节点连线和实际输出。布局包接住编辑成果，比分、赛后数据、插件和经典模式补齐产品的使用面，最后回看熟悉元素并让完整前台停留。

## 三组素材语境

| 语境 | 用途 | 固定数据 |
| --- | --- | --- |
| MAIN | 队伍、对局引导、手动BP、天赋、前台、布局包、比分、经典模式 | BO3模式第2局下半；狼队求生VS GR监管；月亮河公园 |
| SMART | 智慧BP角色全流程识别演示 | 独立BO5第5局下半，示例蓝/红队；指定OBS录像实际阵容与里奥的回忆 |
| POST | 赛后OCR与统计前台 | 指定截图中的蜘蛛、医生、入殓师、佣兵、木偶师；独立数据样本 |

MAIN求生为**杂技演员、空军、大副、气象学家**；当前求生禁用**先知、古董商、幸运儿、病患**；全局求生禁用**咒术师、教授、逃脱大师、魔术师**。监管选择**歌剧演员**，禁用**跛脚羊**，全局禁用**喧嚣**。小比分**狼3 / GR1**；大比分**狼W0 D0 / GRW1 D0**。成员沿用主仓库Wolves/Gr JSON

这些是展示快照，片子不承诺按比赛时间完整推进。MAIN比赛导入、地图准备与后半BP之间可作时间省略；SMART用完整窗口与示例队名建立换场边界；POST用“赛后数据识别”及新角色表格建立另一独立样本。不能把POST统计回填到MAIN，不能把SMART录像换字冒充狼队比赛。

## 节奏曲线

| 成片秒 | 原曲秒 | 内容与节奏 |
| --- | --- | --- |
| 0–8.133 | 69.900–78.033 | 输出、队伍配置与地图采用紧凑操作/结果切换 |
| 8.133–11.633 | 78.033–81.533 | 开始对局引导1.4秒；人工下一步→计时/高亮→前台呼吸2.1秒 |
| 11.633–23.317 | 81.533–93.217 | 拼音检索与天赋各约2.8秒，穿插禁用、全局行和监管入场；roll不逼所有镜头加速 |
| 23.317–26.150 | 93.217–96.050 | 第一次Drop完整前台停留，指定阵容清楚可辨 |
| 26.150–34.550 | 96.050–104.450 | 独立智慧BP：游戏Ban/选人/监管确认，穿插后台自动应用和前台 |
| 34.550–47.150 | 104.450–117.050 | v3编辑器、拖动、图层/绑定、事件、2.1秒连线、700ms预览与保存后输出 |
| 47.150–56.950 | 117.050–126.850 | 包导出/导入/切换、比分、赛后识别；操作与数字变化交替 |
| 56.950–63.950 | 126.850–133.850 | 内置插件→实际秒表→社区条目→重启后的经典平铺后台 |
| 63.950–68.500 | 133.850–138.400 | 四个0.35秒熟悉对象回闪，完整前台停3.15秒形成反差 |
| 68.500–70.600 | 138.400–140.500 | 音乐回落，产品名2.1秒；末0.8秒淡出 |

## 产品研究与镜头取舍

以本地软件提交`c96c04fd433a7abb2b880b353ae85dfaef732f93`为准，文档提交`fce4ccac47061750d3a88efe083d851a2461acad`用于语境和参考。已读业务代码、XAML、布局、行为图、文档与内置资源；此次补核队伍导入/主题色、拼音控件、天赋方位、包管理、经典模式和内置插件。未启动软件验证采集效果。

| 特点 | 实际机制与画面决定 | 镜头 |
| --- | --- | --- |
| 队伍配置 | JSON读取Team并保留当前阵营；主题色有归一和防抖提交；IsOnField控制上场。拍导入→名单、色盘→真实队色、Gr两监管上下场后恢复。R13/R30 | S02–05 |
| 地图与角色BP | 地图手动选禁，当前/全局禁选分离；CharacterSelection提交业务状态并排真实前台动画。第2局下半规则4Sur/1Hun禁用、4Sur/1Hun全局吻合用户指定。R01/R07/R08 | S06–10、S14–15 |
| 对局引导 | MAIN在G2下半开始，先禁求生→禁监管→选求生；拍真实开始、下一步、动作名/计时/高亮变化和前台PickSur[0,1]呼吸。只前进一步；人工控制，与后段智慧BP自动应用分开。R06/R07/R19/R37 | S09–10，接S11–12 |
| 拼音检索 | 支持角色名、全拼、首拼前缀；空格执行检索，Enter/Tab提交。用完整zajiyanyuan确保杂技匹配，不把实时过滤当既有行为。R31 | S11–10 |
| 天赋方位 | 大天赋按游戏习惯排列：求生上飞轮、左膝跳、右回光、下化险。真实点击左→右显示肌肉记忆，不需要口号说明。只展示大天赋，不伪造整棵人格树。R32 | S13 |
| 智慧BP | 选Provider、选择真实窗口、显式自动应用；OCR解析固定区域/槽位，业务服务提交；引导追赶不能跨越最早未完成步骤。指定录像用独立队名，逐段证明自动写入。R02–05 | S18–22、S40 |
| v3编辑器 | 独立窗口；画布、图层、几何、TextBinding、保存重载。预览是固定HomeTeam/AwayTeam、幸运儿/厂长，不伪装直播比赛。R15/R16/R20/R26 | S25–26 |
| 动画编辑器 | 现有Selection.CharacterPick触发器与过滤保留；副本EnterGraph五节点，不读取Event字段，支持真实连线、700ms播放与保存后触发。R17–19 | S29–31 |
| 前台动画 | 选择/地图等原生进入、裁切和呼吸行为是视觉主体。编辑结果另触发空槽→杂技，不用同角色无效重选假装播放。R01/R19 | S01、S08、S12、S16–15、S24、S33、S51 |
| 布局包 | 在前台管理中真实导出.bpui、隔离配置导入、切换激活。builtin/Promo-B用同一比赛数据比较；B包需后续做可辨排版差异。R33 | S34–35 |
| 比分控制 | ScoreV2记录半场阵营映射，整局结果需两半齐。G1按GR胜准备，G2只记当前狼三跑，保留指定小比分与大比分；不通过旧Team.Score伪造。R09–11 | S38–37 |
| 赛后数据 | 新截图独立准备角色匹配，完整帧表格OCR回填Player.Data，接GameData前台；快速过。不能从这张表推断并自动写3:1。R05 | S40–39 |
| 插件生态 | 内置Game Stopwatch与TeamJsonMaker可明确命名；拍真实秒表工作，再展示真实社区作品详情。ExamplePlugin是开发示例，不冒充社区。已从真实目录选定3DViewerIDV / paperwings；采集时复核版本；安装通常重启。R24/R35/R36 | S42–42 |
| 经典模式 | 是既有操作的平铺后台，设置变更需重启。开关→明确跳切→重启后窗口，使用相同MAIN数据；不演成实时换肤。R34 | S45–44 |

“智慧BP全流程”在本片指该录像的角色Ban/Pick阶段贯穿展示。当前没有地图识别、天赋识别、出生点识别、自动切屏或无人值守导播。不能通过略去手动步骤来夸大引导自动完成。G5默认16Sur/4Hun历史全局槽位在录像中不可见，不补造历史。是否对该片段识别稳定，需要下一阶段实机检查；本稿没有提前承诺成功率或毫秒延迟。

### 对局引导的采集连续性

S09拍首步BanSur[0,1]，S10从已填好跛脚羊的BanHun[0]开始，下一步进入PickSur[0,1]。两镜之间完成先知/古董商和监管禁用的操作可以省略等待，但必须完整留在T-MANUAL-BP母带。不能演成一次下一步跨两步，也不能把Ban阶段虚构成有前台待选呼吸。S11紧接高亮槽位输入拼音；以后按真实规则推进，再拆天赋/禁用镜作蒙太奇。启动前清理旧暂存记录并检查4/1全局列表，启动后再次复核。

## 视觉与镜头语言

沿用实际WPF后台的灰黑、产品图标红、前台纸张纹理和角色原画；主队色取两份JSON的青灰与粉色。大面积完整前台承担视觉质感，操作窗口保持正视。软件已有颜色、选中态和动画足以突出焦点，不添蓝紫光效、扫描线、粒子或虚构流动数据。

转场以硬切为主：文件名→同一队名、色盘→队色、下一步→真实计时/高亮→待选框呼吸、输入确认→卡入场、天赋方位→真实图标、Set端口→连接结果、500→700→真实播放、导出文件→导入列表、三跑按钮→比分输出。连续操作来自同一母带的全貌与局部，允许剪掉等待；鼠标在输入/拖拽/点击时出现，前台停留时隐藏。软件原生动画、节点连线与关键输入1倍速。

画布预览与实际前台可以构图匹配，但不做持续同角色穿越或假装共享预览数据。长条地图/比分窗口保留自身比例放在16:9画幅，不拉伸；原录像与结算截图都是1080p，输出4K不声称原素材原生4K。

字幕只留S16“智慧 BP”、S25“Designer v3”、S40“赛后数据识别”和产品尾板。插件类别、开关提示、队名和版本优先使用真实UI文字。不为每个功能加标题卡，不增加泛化口号。

## 采集与后续条件

共26项素材，15组软件采集母带；已提供两队JSON、智慧BP原片和独立结算截图，当前无需再补同场游戏录像。MAIN/SMART/POST用独立配置与真实导出快照，避免角色和数据污染。UIA可用于按钮/编辑框，画布与节点端口需要真实鼠标；ProductTour默认NoOp沙盒不能直接初始化比赛。WGC已有帧捕获不等于4K60编码器；透明与三源连续捕获要在采集阶段核实。

仍待锁定：SMART录像“亡灵”与本地“博士”的名称解析、GameId准确拼写、自动应用在原片上的实际效果和引导阻塞点；3DViewerIDV目录条目的采集时版本复核；Promo-B可辨的排版差异；音乐听审。社区条目已从[默认目录](https://bpsys-plugin-index.plfjy.top/)锁定[3DViewerIDV / paperwings](https://github.com/jefcrb/3DViewerIDV)，目录0.10.1、apiVersion 3.0.0.0；采集时复核。只展示真实条目及详情，未安装验证3D输出。详细操作、素材参数与候选原片范围见另外两份Markdown及JSON。

## 设计指导

继续使用UI Humanizer的真实任务、具体文案和少装饰原则；首版已读的Product Design与Remotion指导仅用于真实参考、画幅布局、整数帧与运动节奏，本阶段不建立项目。相关文件：

- `C:/Users/PLFJY/.codex/skills/ui-humanizer/SKILL.md`、`references/text-design.md`、`presentation-copy.md`、`ui-design.md`、`wpf.md`。
- `C:/Users/PLFJY/.codex/.tmp/plugins/plugins/product-design/skills/ideate/SKILL.md`。
- `C:/Users/PLFJY/.codex/.tmp/plugins/plugins/remotion/skills/remotion-best-practices/SKILL.md`及视频布局/markup参考。
- 未找到适用于本片的独立Motion Design Skill；Figma motion API条目不适用于本项目，没有调用或宣称使用。

## 源码证据索引

- **R01 [CharacterSelection角色选择与动画队列](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/CharacterSelectionService.cs)**：SelectSurvivorAsync/CommitSurvivorPick/CommitHunterPick；选择提交、动画入队、分局暂存全局记录。
- **R02 [SmartBP协调](../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/Recognition/SmartBpAutoRecognitionCoordinator.cs)**：自动应用与引导同步均为显式设置；OCR/对账链路。
- **R03 [SmartBP操作应用](../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/Recognition/SmartBpDetectedOperationApplier.cs)**：低置信度/未解析/同槽无变化跳过；调用统一选择服务，非改前台像素。
- **R04 [SmartBP逐步追赶](../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/Recognition/SmartBpReconciliationService.cs)**：对账后逐步NextStepAsync；最早未完成槽位会阻止继续。
- **R05 [赛后OCR](../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/SmartBpService.cs)**：完整捕获帧坐标表解析、Data回填；求生者按角色匹配，未从表格自动结算比分。
- **R06 [引导与实际规则](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/GameGuidanceService.cs)**：StartGuidance设置Ban数并从记录更新生效列表；HandleStepChange提供事件与高亮。
- **R07 [GameRule配置](../../neo-bpsys-wpf/neo-bpsys-wpf/GameRule.json)**：本次G2下半4Sur/1Hun当前Ban、4Sur/1Hun全局Ban；G5下半4Sur/2Hun当前Ban、16Sur/4Hun全局Ban；它是本地配置，非官方赛规声明。
- **R08 [地图联动](../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Pages/MapBpPageViewModel.cs)**：地图引导步骤联动呼吸，选择地图与OperationTeam写共享状态。
- **R09 [ScoreV2写入](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/MatchScoreService.cs)**：SetCurrentHalfResult保存记录时主客阵营映射，重算并刷新进度显示。
- **R10 [Score后台实际入口](../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Pages/ScorePageViewModel.cs)**：标准模式Escape3/Tie等写当前半场；自由模式另走路径。
- **R11 [当前比赛保存恢复](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/SharedDataService.cs)**：ISharedDataService.NewGame保留进度/地图并克隆MatchScore；ImportGameAsync清理暂存全局记录。UI下一局的额外推进见R29。
- **R12 [全局记录生效](../../neo-bpsys-wpf/neo-bpsys-wpf.Core/Models/Team.cs)**：UpdateGlobalBanFromRecord仅把非空暂存记录复制到生效列表。
- **R13 [TeamInfo实际XAML](../../neo-bpsys-wpf/neo-bpsys-wpf/Views/Pages/TeamInfoPage.xaml)**：上场ToggleButton与成员编辑，四Sur/一Hun限制由实际业务承担。
- **R14 [游戏ID模型](../../neo-bpsys-wpf/neo-bpsys-wpf.Core/Models/Member.cs)**：GameId用于角色分配阶段匹配；为空退回Name，展示名可独立于游戏名。
- **R15 [设计器XAML](../../neo-bpsys-wpf/neo-bpsys-wpf/Views/Windows/FrontedDesignerWindow.xaml)**：图层、InteractionLayer、属性区、保存按钮均为真实控件；画布交互不是标准列表操作。
- **R16 [独立预览数据](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/FrontedDesigner/DesignerPreviewSharedDataService.cs)**：HomeTeam/AwayTeam、幸运儿/厂长、Player1–5与预览比分是固定独立数据。
- **R17 [节点连接交互](../../neo-bpsys-wpf/neo-bpsys-wpf/Views/FrontedDesigner/GraphEditor/FrontedNodeGraphEditorView.xaml.cs)**：端口CaptureMouse、拖拽、Thumb、图表坐标；不能假设UIA可直接Connect。
- **R18 [节点预览上下文](../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/FrontedDesigner/GraphEditor/FrontedNodeGraphEditorViewModel.Preview.cs)**：创建的GraphExecutionContext没有事件payload；Event条件图会提示缺上下文。
- **R19 [真实内置选择动画](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedBehaviors/BpWindow.behaviors.json)**：SurPick0过渡由Selection.CharacterPick+Sur/0过滤；内置500ms裁切/300ms透明度、引导呼吸循环均为产品自身行为。
- **R20 [实际布局与绑定](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedLayouts/BpWindow.json)**：1440×810，SurPick0为Left0/Top616/141×161；SurTeamName内容来自TextBinding。
- **R21 [ProductTour默认沙盒](../../neo-bpsys-wpf/neo-bpsys-wpf.ProductTour/ProductTourServiceCollectionExtensions.cs)**：TryAddSingleton注册NoOpGameTutorialSandboxService；没有可直接复用的真实教学比赛初始化沙盒。
- **R22 [教程目标查找](../../neo-bpsys-wpf/neo-bpsys-wpf.ProductTour/TargetElementFinder.cs)**：可借鉴名字/Tag/VisualTree/BringIntoView找元素，但教程系统不是外部UIA驱动或录像器。
- **R23 [已有窗口捕获](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/WindowCaptureService.cs)**：WGC/BitBlt、窗口枚举、最新帧缓存与预览；GetCurrentFrame非视频编码/alpha导出接口。
- **R24 [插件真实扩展点](../../neo-bpsys-wpf/neo-bpsys-wpf.ExamplePlugin/ExamplePlugin.cs)**：注册后台、XAML窗口、v3布局窗口、控件、行为事件和DI；不是运行时热加载。
- **R26 [设计器交互与保存规范](../../neo-bpsys-wpf/docs/frontend/fronted-designer-editor.md)**：TextBinding、几何、保存后重载、独立预览；结合源码核对。
- **R27 [实际能力边界](../../neo-bpsys-wpf/docs/known-limitations-and-roadmap.md)**：未实现地图/天赋识别与自动切屏；Queue/AllowParallel/AutoReverse不能仅凭枚举宣传。
- **R28 [用户指南与视觉参考](../../neo-bpsys-docs-next/src/user-guide/advanced/v3-designer.md)**：真实布局、绑定与节点图参考；截图不当成当前运行验证。

- **R29 [顶部下一局的UI分支](../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Windows/MainWindowViewModel.cs)**：NextGameAsync的确认主按钮调用StartNewGameAndAdvanceToNextGame；仅重置走StartNewGame，抑制确认时也默认推进；换边仍是独立Swap命令。


- **R30 [队伍JSON导入与主题色](../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Pages/TeamInfoViewModel.cs)**：ImportInfoFromJsonAsync读取现有Team；保留当前阵营；ColorHex归一与色盘防抖提交。

- **R31 [拼音选择器](../../neo-bpsys-wpf/neo-bpsys-wpf/Controls/CharacterSelector.cs)**：全名/全拼/首拼前缀匹配；尾部空格执行FindIndex；Enter/Tab提交Command；排斥角色跳过。

- **R32 [天赋方位控件](../../neo-bpsys-wpf/neo-bpsys-wpf/Controls/TalentPickerStyle.xaml)**：求生上飞轮、左膝跳、右回光、下化险；监管对应四方大天赋。ToggleButton直接绑定Player.Talent。

- **R33 [布局包导入导出管理](../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Pages/FrontManagePageViewModel.Packages.cs)**：包管理有实际导入、导出、激活入口；相同包ID可能询问替换，演示应隔离配置。

- **R34 [经典后台](../../neo-bpsys-wpf/neo-bpsys-wpf/Views/Windows/ClassicBackendWindow.xaml)**：平铺既有BP、天赋、比分与管理入口；与SettingPageViewModel切换需重启的设置契约合看。

- **R35 [内置比赛秒表](../../neo-bpsys-wpf/Built-inPlugins/neo-bpsys-wpf.GameStopwatch/manifest.yml)**：可明确命名的内置插件；另有TeamJsonMaker和FocusKeeper，来源是内置，不冒充社区。

- **R36 [社区插件市场](../../neo-bpsys-wpf/neo-bpsys-wpf/Views/Pages/Plugin/PluginMarketBrowseView.xaml)**：具备浏览和详情UI；2026-12-09读取默认目录，3DViewerIDV / paperwings / 0.10.1 / apiVersion 3.0.0.0；只锁定目录展示，未安装验证运行。

完整执行见[Storyboard.md](Storyboard.md)、[AssetList.md](AssetList.md)和[MusicAnalysis.md](MusicAnalysis.md)。完成修订后提交本工作区，停止等待Review。

- **R37 [对局引导启动与逐步推进](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/GameGuidanceService.cs)**：StartGuidance设置Ban数量并复制非空全局记录；NextStepAsync只推进一步；HandleStepChange导航、启动计时、等待250ms再发布步骤与高亮；G2下半前三步BanSur[0,1]→BanHun[0]→PickSur[0,1]。
