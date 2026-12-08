# neo-bpsys 宣传片：创意方向

> Phase 1 / 人工 Review 稿 · 2026-12-09  
> 推荐 **70.60 秒 / 48 镜 / 3840×2160 / 60 FPS / 16:9 / 无旁白**。原曲连续使用 **69.90–140.50 秒**。  
> 本目录只有策划。没有修改产品代码、初始化 Remotion、开发采集工具、制作正式素材或渲染视频。

## 创意主线

**跟着一个角色选择，看到一场比赛怎样上屏。**

先给一眼真实比赛，随后沿着“前锋”这个可辨认的视觉对象穿过队伍、地图、游戏 BP、SmartBP 识别、后台状态和真实前台。观众先看到产品确实把操作变成赛事画面，再进入 Designer：移动同一个角色框、绑定队名、连接动画节点、修改进入时间，保存后回到实际输出。

后段从游戏结算表进入真实 OCR 回填和赛后前台，再用两半场比分、下一局的全局禁选结束业务叙事。最后的短快闪回看已经出现的角色、地图、队徽和比分，回到完整前台，再落产品名。它是一场比赛的几个相互关联的时刻；不按软件侧边栏逐页介绍。

核心记忆是三件可被镜头证明的事：

- 游戏里一次确认，成为后台角色状态和前台动画。识别过程有来源、有实际写入，也有条件。
- 前台的布局和动画能在软件自己的设计器里编辑，并通过真实业务事件播放。
- 比分、比赛进度、全局禁选围绕同一比赛数据继续工作，换边后历史比分仍属于正确队伍。

## 产品研究结论

以本地源码提交 `c96c04fd433a7abb2b880b353ae85dfaef732f93` 为准；用户文档提交 `fce4ccac47061750d3a88efe083d851a2461acad` 用于操作语境与视觉参照。研究开始时两仓库 `git status --short` 均为空。没有构建或启动软件，本稿的“已实现”来自源码核对，**不等于本机运行成功验证**。

| 范围 | 已核对的实际实现 | 宣传片取舍 |
| --- | --- | --- |
| 队伍与选手 | 团队成员与上场 Player 分开；4 名求生者 / 1 名监管者；上场状态、换序、队徽、独立 GameId。见 R13–R14。 | 只拍队名确认、第四人上场；名单不做一整章，照片素材不是必要依赖。 |
| 地图 BP | 手动选/禁、队伍归属与阵营结果；地图引导步骤带动真实呼吸行为，选定后停止。见 R06–R08。 | 两镜建立操作→前台；保留纸张地图条形态，不改造成科技地图栅格。 |
| 当前 Ban / Pick / 天赋 | 统一角色选择服务提交业务状态、写暂存记录、入动画队列；天赋及闪现可人工设置。见 R01、R19。 | Ban 和相邻角色入场交叉出现；天赋只在完整前台里可见，不假装 OCR 识别。 |
| 对局引导与全局禁选 | 本地 GameRule 工作流、槽位高亮、计时、步骤事件；启动引导更新暂存全局记录。见 R06–R07、R12。 | 开头引导一次，后段用 G2 全局行回收 G1 角色；不解释全部规则。 |
| SmartBP | OCR Provider、场景/区域/固定槽位解析、候选操作、显式自动应用、引导逐步追赶；赛后另一条完整帧表格 OCR。见 R02–R05。 | 第一核心证据链；拍同次长 take 的游戏确认→OCR→后台→前台。赛后 OCR 再回扣一次。 |
| ScoreV2 | CurrentGame.MatchScore 保存两半结果与记录时阵营映射；派生 Half/Game/Match 显示，标准与自由模式分离。见 R09–R11。 | 3:1 → 换边 → 2:2 → 整局5:3，主队 W1D0；只呈现可读结果。 |
| Designer v3 | 独立窗口；画布、图层、属性、TextBinding、行为触发器、节点图、原生预览、保存校验与前台重载。见 R15–R20、R26。 | 第二核心证据链；给3秒真实拖动、约2.8秒连线与完整700ms进入结果。 |
| 前台输出 | BP、地图条、BP总览、过场、赛后数据、局内比分、全局比分均有实际 v3 布局。 | BP 和赛后数据负责美术停留；条形窗口按原比例放入16:9，不拉伸。 |
| BPUI 与插件 | 包管理可复制、激活、导出；ExamplePlugin实际注册窗口、控件、行为事件及DI。见 R24。 | 同一数据切 builtin / Promo-B；插件生态通过可运行的扩展输出体现，不快闪安装列表。 |
| Web Renderer | 实验插件，sidecar与浏览器输出、共享状态、过渡桥接存在。见 R25。 | 仅1.4秒真实浏览器镜，保留“实验性”；若未通过实机检查，整镜换真实过场窗口。 |

### 下一局的真实操作层级

服务与界面按钮分开看：ISharedDataService.NewGame保留当前进度和地图、克隆比分；顶部“下一局”确认选择“是”则会重置并推进到下一个半场，选择“仅重置”不推进，抑制确认后默认推进。换边仍须人工操作。S36/S39优先用界面推进一次，避免先改进度再误点默认下一局；G2未选图状态由地图页人工重置并设置已用永眠镇全局禁用，不归因于NewGame自动识图。见R11/R29。

### 不能由镜头暗示的能力

SmartBP 没有地图 BP 识别、天赋识别、自动画面切换或全流程自动导播。自动应用和同步引导须显式开启；未知不等于空槽；追赶不能越过最早未完成步骤。手动强制同步是另一条路径，本片主版本不用它冒充自动链路。

赛后 OCR 写 PlayerData；没有证据表明它会从这份数据表自动判断三跑并写入 ScoreV2。因此 S34 明确是一次人工比分操作。插件通常需要重启，不拍“在线安装立即热加载”；不把行为枚举中的 Queue / AllowParallel / AutoReverse 当成已实现效果。

Designer 固有预览是 HomeTeam/AwayTeam、幸运儿/厂长与 Player 1–5，还有自己的示例比分。它不是 MIST/REEF 的实时比赛镜像。节点图运行预览也不提供事件 payload；本片专门采用不读 Event 的五节点进入图，保留实际选角触发器和退出图，随后通过真实选角播放正式输出。

## 叙事与节奏曲线

| 成片位置 | 观众得到的信息 | 画面节奏与音乐关系 |
| --- | --- | --- |
| 0–9.57s，S01–S07 | 真实赛事语境、队伍/选手、手动地图与规则引导 | 短镜开场，第一条操作→前台给约3.5秒；以实际瞬态和地图矩形连接。 |
| 9.57–23.32s，S08–S14 | 游戏确认怎样经过SmartBP到前台 | 三个约2.8秒操作镜，最后给入场和抽空前的停留；不能全段快闪。 |
| 23.32–26.15s，S15 | 第一次看清完整赛事输出 | 原曲约93.216s低频重新进入规律脉冲，完整16:9展开，停约2.8秒。 |
| 26.15–45.75s，S16–S25 | 从输出回到可编辑布局，再回正式输出 | 先短建立设计器空间，再慢拖动/绑定/节点；700ms原生结果是这段的视觉回答。 |
| 45.75–51.40s，S26–S30 | 同一比赛数据能进入不同布局/输出 | 相同脸部、队名、比分做匹配剪辑；不逐项打标题。 |
| 51.40–64.80s，S31–S40 | 结算、比分与下一局仍相连 | 来源表→回填→数据前台留约5.3秒；比分用点击和数字连接，进度标签说明跨半场省略。 |
| 64.80–68.50s，S41–S47 | 回看前面已经证明的产品元素 | 六个21帧快闪后让完整数据前台静止1.6秒；不是增加六个新功能。 |
| 68.50–70.60s，S48 | 记住产品名与用途 | 原曲已自然回落，2.1秒平面尾板，最后0.8秒音乐渐隐。 |

S01 是同场比赛预示；S41–S47 是回看。中间业务段按因果顺序剪，但省略完整 BP 等待与整个下半场比赛。不能把这些省略剪成“所有步骤自动瞬间完成”的性能承诺。

```mermaid
flowchart LR
  G[真实游戏确认] --> O[SmartBP OCR]
  O --> B[后台角色状态]
  B --> F[原生前台动画]
  F --> D[设计器画布与节点]
  D --> S[保存并重载]
  S --> F2[实际前台结果]
  F2 --> P[结算表与赛后OCR]
  P --> Q[人工半场比分]
  Q --> N[下一局全局禁选]
```

## 视觉语言

色彩从已看过的实际 UI 和资源中取：后台的墨黑与深灰、白色正文和少量系统强调色；产品实际红色图标；角色原画的低饱和色；地图卡与名字条的纸张米色。比赛画面保留第五人格自身的场景、角色比例与阴影。队伍模拟色仅用于真实软件允许的队伍颜色，不把整个产品重染成统一科技风。

已观察的素材事实：

- `bp.png` 是1920×1080 RGBA，alpha范围0–255；中心是透明游戏区域，底部为角色/名字条。查看器呈现的白色不是软件白色背景。
- `mapBpV2.png` 是1905×255地图横条；MapV2窗口默认1270×170，不能当作普通16:9页面。
- 画布调整GIF为57帧/4.22秒，图层GIF为63帧/5.01秒，地图呼吸GIF为41帧/2.83秒。已抽样查看起/中/末帧；正式片不用其低帧率代替60FPS素材。
- 设计器截图显示的预览人物与队名确实是占位状态。旧版局部比分截图存在自由模式旧入口；镜头以当前标准模式XAML/代码为准。

参考：[Designer全窗](../../neo-bpsys-docs-next/src/user-guide/advanced/images/V3Designer-Overview.webp)、[真实节点图](../../neo-bpsys-docs-next/src/user-guide/advanced/images/V3Designer-AnimationGraph.webp)、[当前标准比分页](../../neo-bpsys-docs-next/src/user-guide/images/ScoreSystem-ScorePageStandard.webp)。

### 镜头语法

一个镜头只要求认出一个变化。窗口保持平视；横向小移、等比裁切和2%–6%的缓推负责引导视线，不做大角度旋转。角色画面完整保留入场终点；不用后期元素盖住软件自身的动画。

连接优先级：同一对象位置 → 同一框形/行线 → 同一动作方向 → 简单硬切。图标、地图、比分可以快速切，长路径和节点属性需要停留。连续操作从一次长母带拆出，不为每镜另外造一个鼠标动作。

外部相机可在12–24帧内轻缓起停，尽量单调收敛；不要所有元素使用弹簧。可见点击前后留约0.2–0.4秒认知余量；指针不绕圈、不点两次、不增加点击光环。前台和游戏动作镜默认无后期鼠标。

700ms进入图是产品布局中的动画参数，片中1倍速播放；相机不“补演”这一效果。原版角色选择动画和地图呼吸照原行为录制，避免时间重映射损坏动作。

## 文案

主版本只有“演示赛事”“SmartBP”“Designer v3”“Web Renderer · 实验性”和品牌尾板文字。前两项产品名出现一次即撤，不为每段补标题和描述。尾板为：

> neo-bpsys  
> 第五人格赛事导播系统

没有下载地址、版本发布日期或CTA，因为这些尚未由用户指定。备用游戏结算截图才显示“游戏结算样本”，不能混充同一场实战。大部分时长完全无额外字幕，真实界面已有的功能名称、过滤器和比赛进度仍保留。

## 制作约束与可替换镜头

基础版使用 builtin 和后续通过真实设计器完成的 Promo-B 副本；不把尚未取得的社区BPUI放进必需条件。S29可被已验证的社区包替换；S01可被合适的历史赛事动作替换，其他镜头数据仍统一。

主方案依赖一份有效的同场游戏来源（A23），可为原片或可访问游戏环境。若原片阵容不同，应在录前一次性调整全部模拟数据和关联镜头，而不是修改游戏像素。没有有效BP原片时，SmartBP主链不能假装完成；可退到明确标注的样本/手动选择版本，但须重新Review该叙事变化。

后续采集先验证三件事：SmartBP对选定源的真实识别；五节点预览→保存→真实触发；4K60多窗记录与透明度。这里只标注可行性，不实施这些验证或采集。

## 本次使用的设计指导

已阅读并应用 UI Humanizer 的任务中心、少装饰、具体文案与 WPF核对原则；参考本地缓存 Product Design 的“先看真实参考、沿用既有产品语言”；Remotion 的视频布局和frame驱动时间原则用于安全区、可读性和整数帧分镜。

相关路径：

- `C:/Users/PLFJY/.codex/skills/ui-humanizer/SKILL.md` 与 `references/ui-design.md`、`text-design.md`、`presentation-copy.md`、`wpf.md`。
- `C:/Users/PLFJY/.codex/.tmp/plugins/plugins/product-design/skills/ideate/SKILL.md`：只采用参考图/源码先行原则。本次不生成新UI设计图，也不进入其原型制作工作流。
- `C:/Users/PLFJY/.codex/.tmp/plugins/plugins/remotion/skills/remotion-best-practices/SKILL.md` 与 `remotion-create/video-layout.md`、`remotion-markup/REFERENCE.md`：仅用于前期时间/排版设计，不执行scaffold或渲染。
- 当前检索到的 Motion Design 相关专用条目是 `figma-use-motion/SKILL.md`，范围限Figma节点API；本任务无Figma画布，未调用这些API。没有找到可直接用于此宣传片的独立 Motion Design Skill。动效设计依据真实Behavior实现及上述Remotion指导，不虚构已使用的工具或Skill。
- 文档语气沿用用户任务书的具体动作、明确边界与Review结构；用户原文已提供足够写作风格依据。

## 源码证据索引

- **R01 [CharacterSelection角色选择与动画队列](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/CharacterSelectionService.cs)**：SelectSurvivorAsync/CommitSurvivorPick/CommitHunterPick；选择提交、动画入队、分局暂存全局记录。
- **R02 [SmartBP协调](../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/Recognition/SmartBpAutoRecognitionCoordinator.cs)**：自动应用与引导同步均为显式设置；OCR/对账链路。
- **R03 [SmartBP操作应用](../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/Recognition/SmartBpDetectedOperationApplier.cs)**：低置信度/未解析/同槽无变化跳过；调用统一选择服务，非改前台像素。
- **R04 [SmartBP逐步追赶](../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/Recognition/SmartBpReconciliationService.cs)**：对账后逐步NextStepAsync；最早未完成槽位会阻止继续。
- **R05 [赛后OCR](../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/SmartBpService.cs)**：完整捕获帧坐标表解析、Data回填；求生者按角色匹配，未从表格自动结算比分。
- **R06 [引导与实际规则](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/GameGuidanceService.cs)**：StartGuidance设置Ban数并从记录更新生效列表；HandleStepChange提供事件与高亮。
- **R07 [GameRule配置](../../neo-bpsys-wpf/neo-bpsys-wpf/GameRule.json)**：G1上半4Sur当前Ban/0Hun当前Ban；G2上半4Sur/1Hun全局Ban；它是本地配置，非官方赛规声明。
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
- **R25 [Web Renderer插件](../../neo-bpsys-wpf/Built-inPlugins/neo-bpsys-wpf.WebRenderer/WebRendererPlugin.cs)**：管理页、sidecar、状态发布与过渡装饰器；实验性，WPF仍持有业务提交。
- **R26 [设计器交互与保存规范](../../neo-bpsys-wpf/docs/frontend/fronted-designer-editor.md)**：TextBinding、几何、保存后重载、独立预览；结合源码核对。
- **R27 [实际能力边界](../../neo-bpsys-wpf/docs/known-limitations-and-roadmap.md)**：未实现地图/天赋识别与自动切屏；Queue/AllowParallel/AutoReverse不能仅凭枚举宣传。
- **R28 [用户指南与视觉参考](../../neo-bpsys-docs-next/src/user-guide/advanced/v3-designer.md)**：真实布局、绑定与节点图参考；截图不当成当前运行验证。

- **R29 [顶部下一局的UI分支](../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Windows/MainWindowViewModel.cs)**：NextGameAsync的确认主按钮调用StartNewGameAndAdvanceToNextGame；仅重置走StartNewGame，抑制确认时也默认推进；换边仍是独立Swap命令。

完整逐镜操作见 [Storyboard.md](Storyboard.md)；时间与音乐证据见 [MusicAnalysis.md](MusicAnalysis.md)；演示数据、采集路线和外部依赖见 [AssetList.md](AssetList.md)。到此停在人工Review，未授权进入下一阶段。

