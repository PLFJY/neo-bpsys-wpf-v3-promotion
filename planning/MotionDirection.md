# Windows Motion 动效设计规范

研究基线保留2026-12-10微软官方与固定WinUI源码研究；影片逐镜视觉/时序继续采用V13 D01–D30；本次V14仅把MAIN阵容和角色示意源改为MRC/机械师、[0,5761)、96.016667秒。音乐与整体策划待用户审阅；素材按原生窗口比例、WGC独立轨、BGRA/Alpha、PTS与独立光标侧车执行。本轮不实现Remotion。

## 设计判断与来源等级

硬切是主要语法；空间运动只为识别同一对象、转移焦点或保留操作关系。自然的停稳和清楚的文字优先于运动数量。赛事前台、启动及节点预览是内容本身，保持 1× 和原有节奏。少量文字沿现有功能命名，不加营销口号、虚构 UI、粒子、透视、强运动模糊或多余装饰。UI Humanizer 用于文字和层级；Windows Motion用于后期，Apple式产品片用于剪辑节奏；两者不改变真实业务。

下文分别标记 **规范**（微软设计文档）、**源码**（固定 commit 的实现，不等同所有 Windows 版本）、**示例**（仅示范）和 **影片**（本片设计，并非微软标准）。动态参考的官方页面文字和示意说明已阅读；当前研究未可靠逐帧观看官方 GIF/视频，不声称目视分析其动态。音乐约170 BPM、一拍约21.18帧；网格和下拍尚待听审。只让关键动作或切点贴近实际音乐起音，不将每一动画强制拉成整拍。

## Windows Reference

微软 [Motion in Windows](https://learn.microsoft.com/en-us/windows/apps/design/signature-experiences/motion) 的属性表（毫秒；不量化、不随音乐改变）：

| 用途 | 曲线 cubic-bezier | 时长 ms | 属性 |
|---|---|---:|---|
| Direct Entrance | (0,0,0,1) | 167 / 250 / 333 | 位置、缩放、旋转 |
| Existing Elements | (0.55,0.55,0,1) | 167 / 250 / 333 | 位置、缩放、旋转 |
| Direct Exit | (0,0,0,1) | 167 | 位置等，必须同时淡出 |
| Gentle Exit | (1,0,1,1) | 167 | 位置、缩放 |
| Bare Minimum | linear | 83 | 透明度 |
| Strong Entrance | 分三段：(0.85,0,0,1)、(0.85,0,0.75,1)、(0.85,0,0,1) | 167 / 167 / 333 | 位置、缩放，Elastic In |

Strong Entrance 的三段曲线和时长不能推出中间值、过冲幅度或距离；官方表未规定这些值。本片不使用该弹性方案。规范强调快速响应、停稳、空间方向和对象完整性；从入口处进出，同一来源的层保持方向一致；已有对象连续变换而非重新入场。前进可有轻微重力感，返回更直接、更快；避免碰撞和无目的微交互。内容变化、焦点变化与用户动作相对应，多个元素协同而非各自炫技。参见 [timing and easing](https://learn.microsoft.com/en-us/windows/apps/design/motion/timing-and-easing)、[directionality and gravity](https://learn.microsoft.com/en-us/windows/apps/design/motion/directionality-and-gravity)、[motion in practice](https://learn.microsoft.com/en-us/windows/apps/develop/motion/motion-in-practice)、[page transitions](https://learn.microsoft.com/en-us/windows/apps/develop/motion/page-transitions)、[content transitions](https://learn.microsoft.com/en-us/windows/apps/design/motion/content-transition-animations)。实践页150px/300ms等属于示例，非全局默认。

## WinUI 3 实现证据

研究浅克隆 `microsoft/microsoft-ui-xaml` **main d7b408df042e3e6396865618eebe48b760fffa6d**（开发分支），并对照稳定版 WinAppSDK 2.7.0 的 WinUI 标签 `winui3/release/2.7.0`、commit `1b5b1a0ccc05ce5c8b5931dc303666975b57f498`。2.7.0 是2026-11-17稳定版（[微软渠道](https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/stable-channel)）。两个树的路径分别为仓库根和 `src/`：ComboBox、Expander、ProgressBar、ThemeTransitions、ThemeGenerator、Direct/Gravity配置文件的blob逐字相同；因此下文这些文件所述实现也出现在[稳定版源码](https://github.com/microsoft/microsoft-ui-xaml/tree/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src)。其他文件存在差异，仍只按固定main引用，不推断整个文件与稳定版一致。下列链接固定各自标示的 commit；XAML 时间单位为秒、无量纲比例；导航 XAML 坐标为布局坐标/DIP，Composition offset 为视觉坐标，实际像素须结合 root scale。不可直接当作成片像素。函数和资源的参数只说明对应代码路径。

- [Common_themeresources_any.xaml L620–624](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/controls/dev/CommonStyles/Common_themeresources_any.xaml#L620-L624)：FastOutSlowIn=(0,0,0,1)，Normal 250ms、Fast 167ms、FastAfter 168ms、Faster 83ms。此文件未找到 `ControlSlowOutFastInKeySpline`，不补造数值。
- [ComboBox L396–405、L518–526、L723–728](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/controls/dev/ComboBox/ComboBox_themeresources.xaml#L396-L405)：OverlayOpeningAnimation 的 opacity 0→1 /250ms、OverlayClosingAnimation 的 opacity 1→0 /167ms，均用全局 (0,0,0,1)；展开/收起分别调用 SplitOpen/CloseThemeAnimation，Offset及长度来自 TemplateSettings；选中按压 Pill 的 ScaleY 到0.625、167ms、(0,0,0,1)，见 [资源](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/controls/dev/ComboBox/ComboBox_themeresources.xaml#L326-L330) 和 [状态](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/controls/dev/ComboBox/ComboBox_themeresources.xaml#L723-L728)。这是控件局部反馈，不是整窗缩放标准。
- [EntranceNavigationTransitionInfo::CreateStoryboards](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/dxaml/phone/lib/ThemeTransitions.cpp#L3178-L3222)：前进离开 opacity 1→0 /150ms，入页先等150ms、opacity离散变1，Y 140→0 /300ms；返回离开 Y 0→140 /150ms，最后隐藏；返回入页等150ms再 opacity 0→1 /300ms。入曲线(.1,.9,.2,1)，出(.7,0,1,.5)。与设计示例150px不同，不能抹平。
- [SlideNavigationTransitionInfo](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/dxaml/phone/lib/ThemeTransitions.cpp#L1542-L1592)：水平分支离开150、进入300ms，先出后入；FromLeft下前进出+150、入−200，FromRight符号反转，返回取反关系，入出曲线同上，opacity在阶段边界离散切换。不是整片统一推拉预设。
- [DrillIn](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/dxaml/phone/lib/ThemeTransitions.cpp#L2858-L3021) 和 [时长常量](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/dxaml/phone/lib/ThemeTransitions.h#L326-L333)：前进入 scale .94→1 /783ms、opacity 0→1 /333ms；前进出 1→1.04、opacity 1→0 /100ms；返回入1.06→1、opacity 0→1 /333ms；返回出1→.96、opacity 1→0 /100ms。缩放曲线前进(.1,.9,.2,1)、返回入(.12,0,0,1)，opacity (.17,.17,0,1)。该函数将 transformOrigin 设为(0.5,0.5)并应用于目标；长入场不是本片默认。
- [ConnectedAnimationService](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/components/animation/ConnectedAnimationService.cpp#L26-L28)：默认300ms，(.8,0,.2,1)，TimeSpan单位100ns。 [核心执行](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/components/animation/ConnectedAnimation.cpp#L500-L674) 分开计算 offset 和 scale：目标未裁矩形宽高/源宽高，位置取未裁矩形；clip四边按源和目标裁切计算，目标 inset 除 scale；可按配置组合效果属性，CrossFade/Opacity另有路径。coordinated对象的起始矩形由主体映射计算，见 [L757–786](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/components/animation/ConnectedAnimation.cpp#L757-L786)。这不授权对软件画面非等比拉伸。
- [ConnectedAnimationComponent](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/components/animation/ConnectedAnimation.cpp#L595-L674) 可分别覆盖OffsetX、OffsetY、Scale和CrossFade；同一CrossFade component也作用于clip inset及交叉淡化/opacity分支。未提供自定义分量时回退默认插值；[StartCustomAnimation](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/components/animation/ConnectedAnimation.cpp#L1381-L1412) 向自定义动画传 `StartingValue`、`FinalValue`，因此不能假设自定义component继承默认时长和曲线。配置效果Offset与主Offset相加，效果Scale与主Scale相乘；影片只借鉴关系，并不模拟快照或交叉淡化来遮掩不同业务对象。
- [Gravity GetEffectPropertySet](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/dxaml/xcp/dxaml/lib/GravityConnectedAnimationConfiguration_partial.cpp#L10-L18)：附加 offset (0,0,0)→(0,80,32)→0，峰值归一化时间 .66；上升(.35,0,.55,1)，回落(.45,0,.55,1)。它是固定幅度，并非按距离改变；仅当主变换没有尺寸变化时额外 scale 1→1.1→1。主平移与 dip 分开叠加，默认时长/主曲线由 service提供；源码未证明该幅度适合视频。
- [Direct](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/dxaml/xcp/dxaml/lib/DirectConnectedAnimationConfiguration_partial.cpp#L13-L31)：代码 `200 * 10000` 为200ms，注释却写150ms；曲线(.1,.9,.2,1)。[官方配置表](https://learn.microsoft.com/en-us/windows/apps/develop/motion/connected-animation#configure-connected-animation)写150ms且忽略 service duration/easing；Gravity尊重 duration、主平移尊重 easing但 dip 自有曲线；Basic尊重二者。保留差异，不以注释覆盖代码。影片返回选9帧（150ms），非宣称源码200ms。

`NavigationThemeTransition`、Entrance/Content/Reposition/Popup/AddDelete ThemeTransition、NavigationView/Frame、Flyout、Dialog、InfoBar、TeachingTip、列表/Repeater、Expander、TabView、SplitView、Progress/AnimatedIcon 的完整运行参数在本次证据中未逐条还原；不能用 API 名称推断各自曲线。遇到真实控件，保留录屏；若重新实现需针对具体版本继续追踪，不能把上述 ComboBox 或导航值套用。XAML [动画概览](https://learn.microsoft.com/en-us/windows/apps/develop/motion/xaml-animation)、[Composition](https://learn.microsoft.com/en-us/windows/apps/develop/composition/composition-animation)、[XAML API](https://learn.microsoft.com/en-us/windows/windows-app-sdk/api/winrt/microsoft.ui.xaml.media.animation) 和 [Composition API](https://learn.microsoft.com/en-us/windows/windows-app-sdk/api/winrt/microsoft.ui.composition) 区分 storyboard、关键帧、隐式与物理动画；本片不凭默认 spring 伪装为 WinUI。

### 补充执行路径：主题资源与控件

- `NavigationThemeTransition::CreateStoryboard` [L122–269](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/dxaml/phone/lib/ThemeTransitions.cpp#L122-L269) 只处理 Frame 内 Page 的 load/unload，优先采用 Frame 导航时显式传入的定义，否则查 Page.Transitions、Frame.ContentTransitions，未指定时选择 EntranceNavigationTransitionInfo；首次前进页面一般不播放，但显式 transition 路径可能覆盖这一判断。随后按前进/返回及进入/离开分派四种 trigger。Frame/NavigationView 的选择状态不等于页面过渡。
- `ThemeGenerator::AddTimelines` [L622–780](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/dxaml/xcp/dxaml/lib/ThemeGenerator.cpp#L622-L780) 打开系统 `Animations` 和 `timingfunction` 主题，通过 `GetThemeAnimationProperty`、`GetThemeAnimationTransform`、`GetThemeTimingFunction` 获取逐项 transform、时长和贝塞尔数据，再生成平移、缩放、裁切和透明度轨。故 Entrance、Content、Reposition、Popup、AddDelete 走此路径时，其运行值属于当时系统主题数据，固定源码快照本身不能证明具体时长或曲线；系统版本和主题须另行测量。不是声称这些动画没有公开接口，也不是猜测闭源常数。[Popup 路径](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/LayoutTransition_partial.cpp#L1124-L1186) 分别请求 show/hide；load传入可配置起始偏移，unload传零偏移，可能对关联overlay生成独立轨。
- [ContentDialog 实现](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/LayoutTransition_partial.cpp#L2356-L2423) / [常量](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/ContentDialogOpenCloseThemeTransition_Partial.h#L29-L33)：中心(0.5,0.5)，打开scale 1.05→1 /250ms，关闭1→1.05 /167ms，均(0,0,0,1)；内容和可用的遮罩各自opacity 0↔1、线性83ms，和缩放并行。该实现是特定控件，不是赛事画面的套用模板。
- [MenuPopup](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/LayoutTransition_partial.cpp#L514-L647) / [常量](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/MenuPopupThemeTransition_Partial.h#L23-L24)：打开250ms用(0,0,0,1)，内容Y从 `openedLength*closedRatio*方向符号` 到0，clip Y从相反值到0；边框ScaleY从 `1−closedRatio` 到1，Top方向设置中心Y为openedLength；关联overlay线性83ms淡入。关闭主体线性83ms淡出并处理被中断时的clip，不是简单反放入场。这里的长度是布局单位，须由实际控件提供。
- [PickerFlyout](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/LayoutTransition_partial.cpp#L671-L765) / [常量](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/PickerFlyoutThemeTransition_Partial.h#L17-L20)：clip origin (0,0.5)，展开250ms、收起167ms，clip ScaleY依 openedLength、offsetFromCenter 和 closedRatio（开0.50、关0.15）计算，clip TranslateY立即设为offset；关闭opacity先保持84ms、再线性淡出83ms；打开立即不透明。不同于普通Popup。无必要时不复制此复杂运动。
- [TeachingTip](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/controls/dev/TeachingTip/TeachingTip.cpp#L1640-L1733) 使用Composition向量关键帧，默认展开300ms、收起200ms；展开scale起点 `min(.01,20/宽),min(.01,20/高)` 到1，收起从1到 `20/宽,20/高`；同时独立动画化Z translation，展开曲线(.1,.9,.2,1)、收起(.7,0,1,.5)，时长可被覆盖。[常量](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/controls/dev/TeachingTip/TeachingTip.h#L234-L235)和[曲线](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/controls/dev/TeachingTip/TeachingTip.h#L304-L307)。这不是本项目WPF InfoBar的参数。
- [AnimatedIcon 状态切换](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/controls/dev/AnimatedIcon/AnimatedIcon.cpp#L315-L472) 从动画资源marker查起终点，时长为素材Duration×片段比例÷播放倍率×durationMultiplier；有完整片段时线性推进进度，缺marker可能直接切状态，小于20ms或系统禁用动画时直接到终点。它不是一个全局固定的微交互曲线。[ProgressRing](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/controls/dev/ProgressRing/ProgressRing.cpp#L42-L51) 从模板取得AnimatedVisualPlayer并设置资源；[TabView模板](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/controls/dev/TabView/TabView.xaml#L64-L73) 使用AddDelete、Content、Reorder、Entrance transitions，后者禁用stagger；相关系统主题参数仍按前述边界处理。对本片，这支持保留真实图标、进度及列表反馈，不能套用人为的统一弹性入场。
- [AutoSuggestBox模板](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/controls/dev/AutoSuggestBox/AutoSuggestBox_themeresources.xaml#L282-L291) 将建议列表置于Popup，并显式给ListView空的ItemContainerTransitions；该模板片段未定义逐项入场曲线，不能由控件名称推导。N06采用真实WPF搜索录屏，不模拟建议弹出。
- [SplitView左侧Overlay打开](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/controls/dev/SplitView/SplitView_themeresources.xaml#L54-L78) 的Pane X从负pane宽到0，clip X从正pane宽到0，同时遮罩opacity 0→1，均350ms、(.1,.9,.2,1)；[关闭](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/controls/dev/SplitView/SplitView_themeresources.xaml#L177-L200)反向移动并淡出遮罩，120ms同曲线。资源字典另有200/100ms名称，不能取资源名替代这个显式Storyboard时长。该具体路径对主窗镜头不作模仿。
- [Composition spring](https://learn.microsoft.com/en-us/windows/apps/develop/composition/spring-animations) 以阻尼比、周期、初速度及起终值描述物理响应；微软示例推荐值只对应特定属性和设计意图，不是全部控件的默认。影片未选择spring，避免将示例参数套在真实录屏上。另见 [关键帧与easing](https://learn.microsoft.com/en-us/windows/apps/develop/motion/key-frame-and-easing-function-animations)、[Composition时间动画](https://learn.microsoft.com/en-us/windows/apps/develop/composition/time-animations) 和 [自然运动](https://learn.microsoft.com/en-us/windows/apps/develop/composition/natural-animations)。

## Film Adaptation 与 Recipes

影片数值均为自主设计。毫秒转帧 `floor(ms*60/1000+0.5)`；83→5、150→9、167→10、250→15、333→20。关键帧以两个整数帧坐标之间的间隔计时：例如0→15为15帧间隔，结束状态从局部帧15保持；短镜确保结束帧仍位于镜内。没有足够空间时删运动而非压缩操作。画布坐标左上(0,0)，+Y向下；目标矩形由实拍确定。WGC素材为物理像素，DIP×实际DPI/96才是对应显示物理尺寸；先校准捕获边界再乘合成缩放。下述位移为1920×1080成片像素，不是源码DIP。

| Recipe | 起止、时序及使用边界（影片） |
|---|---|
| A Surface | 仅独立文字/辅助面：Y +24→0，15帧 Direct Entrance；opacity 0→1 前5帧线性；scale=1、clip不变。退出可用Y 0→−16、10帧 Direct Exit，opacity最后5帧1→0。锚点面自身中心；不对正在播放的原生UI进退叠加。N24标签可用；默认硬切。 |
| B Existing / F Focus | 同一窗或素材按焦点锚定等比缩放、平移；15–20帧 Existing，透明度1、固定裁切边界；中心随目标焦点解算，非窗口中心盲推。操作前或后完成并稳定，原生动画中固定镜头。 |
| C Connected | 同一素材或不同窗口/母带均可：先核对真实可对应的角色、地图、队徽、名称或控件；视觉关联不等于业务事件连续。源矩形到目标矩形等比几何；主位移/scale 18帧(.8,0,.2,1)，回程9帧(.1,.9,.2,1)；如源目标宽高比不同，用等比缩放加clip，绝不拉伸。影片可选前进 dip：Y 0→8→0px，0/12/18帧，分别(.35,0,.55,1)/(.45,0,.55,1)，不加Z或额外scale；只作用于后期的整体层，原生入场或真实拖拽期间不加dip。主体、clip同步；不与同层A叠加。不同素材仅在身份可验证、源画面有足够handle时使用；否则用同锚点硬切，不冒充实时联动。 |
| D Coordinated | 主体和附属真实窗口可分别变换：主体先动，辅助面延迟2–4帧并以独立透明度/位移进入；同窗口内不可分割的像素共享矩阵，独立WGC轨保留自身矩阵与时间基准。标签只标识真实功能，不挡操作。 |
| E Gravity / Reveal | 当前影片E统一为18帧Connected主平移+8px Gravity Dip，具体见下节。裁切只为构图、独立clip，不拉伸窗口；真实动作期间固定。 |
| G Typography | 有文字才用；Y +12→0 /10帧 Direct，opacity 0→1 /5帧；尾板按N34入场后持续稳定，不做逐字入场。不可遮真实控件。 |
| H Cursor | 只重建真实轨迹和动作；详见下节。禁止与B/C使用不同变换。UIA Invoke不生成虚假按压或点击圈；源游戏自带指针不重复叠加。 |
| I Native | 真实启动、InfoBar、选人、地图、计时、呼吸、节点预览以1×完整播放；镜头固定、opacity=1、不叠二次运动；实际片段缺失则保留条件，不模拟。 |
| J Cut / Hold | 硬切、匹配构图和静止是正式决策；同一次业务才可暗示因果。连续母带可剪等待，不能剪掉关键动作。无需强制运动。 |

A/D/G可在真实内容静止时组合；B/C/E同一主体一次只选一种。鼠标H跟随素材变换；I优先，J可与任何镜头边界组合。多个属性的帧数分别计算，不叠两次同一跨镜运动。InfoBar、前台呼吸、N09/N16/N17/N26等原生入场期间不叠模拟进场。三套BPUI只在相同MAIN-SCORE数据下保持整幅构图硬切，社区包作者仅后期文字；启动采用真实Splash完整短动作。具体逐镜约束如下。

## 光标与同步

`CursorTimeline.cs` schema 2 按约8ms循环采样（实际取决于调度），记录 `mediaSeconds`、screen、capture、每样本 targetBounds、buttons、cursorHandle、insideTarget；`NativeInput.cs` 的 SendInput 记录 button-down/up、click/double-click、drag-start/end、wheel，UIA Invoke有独立事件语义。click汇总事件可能晚于按下；用 down/up 对齐真实反馈，双击保留两组 down/up，拖拽从down到up连续，不能将汇总再当第二次点击。UIA调用没有鼠标按压时不补造点击。未被该记录器捕获的真实硬件事件不能假定完整。

每轨 `mediaZeroHostTicks` 是 FFmpeg `showinfo` 首帧日志被读取的单调时钟观测值，`firstVideoFramePtsMicroseconds` 是源PTS；缺首帧时回退启动ticks，标记低可信。日志到达有延迟，不是硬件采集时间保证；以同一可见事件逐帧校准残差，不能仅凭标记宣称帧精度。跨轨对于同一事件用各轨 `mediaSeconds=(eventTicks-zeroTicks)/frequency`，或各轨播放放行事件算相对时间，按各自PTS解码；旧take时间基准可能不同，先核对各侧车，禁止直接以同一媒体秒对齐。逐帧对照按钮反馈和前台变化，未知偏差不能通过伪造同步掩盖。

每帧按视频PTS求相邻样本在同一单调时间上的线性插值；不额外施easing、不穿越轨迹缺口或窗口跳变，缺数据则隐藏而非猜路径。`capture = screen − 当时目标客户区原点`，逐样本处理窗口移动；侧车 `initialBounds` 实际在Dispose读取，不能作为录制开始时可靠边界。屏幕/客户坐标与WGC输出边框可能不同，依实帧尺寸、DPI和可见控件校准；不要再次无条件乘DPI。将素材点先减裁切原点，再乘等比scale和加画布平移；热点而非图标左上落在采样点，素材、clip、光标共用矩阵。根据insideTarget、前景、实际动作窗口与真实进入/离开显示；无有效轨迹就隐藏或使用镜头硬切与真实控件反馈，不生成装饰性鼠标。检查被遮挡、窗口变动、双击与拖动的时间和按压/hover状态。

## V13 逐镜应用（制作版）

按HTML原稿构图和焦点关系制作；recipe列为镜头运动方法，不是重新策划。源动作期间优先稳定相机；跨素材匹配剪辑使用明确的空间锚点。

| D镜 | 帧区间 | 锚点/焦点 | 运镜与层级应用 |
|---|---:|---|---|
| D01 | [0,120) | splash | 品牌 / Splash → 居中后台，不展示前台 |
| D02 | [120,270) | file-dialog | 后台斜视选择 JSON，导入后回正；选手未上场 |
| D03 | [270,402) | team-color | 后台色盘与空阵容前台同屏；拖动色盘，同步改变队伍主题色 |
| D04 | [402,564) | roster-list | 保持双窗；逐个点击上场，选手名单逐个出现 |
| D05 | [564,693) | map-strip | 后台导航锚点不动；前台改为独立地图条 |
| D06 | [693,858) | map-to-bp | 地图放大、整组上移；斜角中景后恢复双窗 |
| D07 | [858,936) | guidance-step | 主 BP 左，后台右；真实引导状态 |
| D08 | [936,1026) | ban-lists | 从双窗进入当前/全局禁用近景，再沿前台表面下探至角色槽位 |
| D09 | [1026,1209) | character-search | 前两位首拼、后两位全拼；文字持续；JA/EN 按词表 |
| D10 | [1209,1351) | hunter-slot | 同级匹配至监管者空槽，展开更宽的槽位，保留后台检索 |
| D11 | [1351,1470) | opera-entrance | 原生歌剧演员入场后拉远至用户调整构图 X−135/Y−82/×0.76，延续下一镜 |
| D12 | [1470,1530) | portrait-half | 主图独立、解除 clip、旧板退向右 |
| D13 | [1530,1650) | portrait-big | 面部配准；新板入场；BigImage 落版 |
| D14 | [1650,1824) | talent-cutscene | 过场缩右、后台左入、整体下移留字 |
| D15 | [1824,2160) | score-output | 保留后台位置，过场右退、独立记分输出右入 |
| D16 | [2160,2304) | smartbp-title | 文字独占 → 缩向左上，开关进入 |
| D17 | [2304,2646) | game-recognition | 游戏源/输出相互呼应，后台设置保持真实 |
| D18 | [2646,2850) | applied-characters | 厂长入场；三窗口揭示，停稳 |
| D19 | [2850,3150) | post-match-table | 独立截图；全自动识别，剪去等待 |
| D20 | [3150,3300) | designer-entry | 后台 X−93/Y−51/×0.78；点击打开 v3 设计器，Windows 原生窗口动效 |
| D21 | [3300,3504) | designer-canvas | 斜向拖动角色控件，再拖缩放手柄 |
| D22 | [3504,3630) | designer-property | 聚焦队名字号 40→64；画布中的文本同步放大，保留属性列 |
| D23 | [3630,3768) | designer-layers | 同一设计器向左侧图层列表移动，拖拽调整层级；保留画布 |
| D24 | [3768,4068) | animation-graph | 完成图层调整后进入节点窗口；Delay 拖入及连接 |
| D25 | [4068,4320) | package-manager | 以builtin派生包真实导出、导入成功状态建立稳定管理器；中文与日文均可用两段PTS 10.4–11.8s、18.3–21.1s；禁用光标叠加，不伪装并行前台 |
| D26 | [4320,4590) | three-layouts | 稳机左右并置真实管理器/前台；三语言分别取builtin→IGL→ACS2SP同步状态，不重绘布局署名 |
| D27 | [4590,4860) | plugin-ecosystem | C · 用途图形依次出现、缩小归位、汇聚成完整构图 |
| D28 | [4860,5040) | classic-shell | 设置 → 重启后经典界面，明确剪辑 |
| D29 | [5040,5430) | full-front | 回到 MAIN-SCORE，缓慢揭示完整阵容 |
| D30 | [5430,5761) | brand | 前台收束，品牌与网址留屏 |
