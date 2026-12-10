# Windows Motion 动效设计规范

研究基线：2026-12-10，宣传片仓库起始 HEAD `145f25412815a12a31aa281fc460c02b3a54e7ab`；分镜 `Phase 2.1 WGC capture validation`，52镜、[0,4236)、1920×1080、60 fps。本文为执行规范，不改变镜长、业务状态或素材清单。采集仍在进行，具体 take 和源入出点以最终 ShotList/AssetList 及侧车为准。画面采用真实原生窗口比例、WGC独立窗口、透明前台 BGRA/Alpha、无光标视频与独立轨迹；必要时保留可见的动态帧不足，按源 PTS 播放，不制造识别速度。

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
- [AutoSuggestBox模板](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/controls/dev/AutoSuggestBox/AutoSuggestBox_themeresources.xaml#L282-L291) 将建议列表置于Popup，并显式给ListView空的ItemContainerTransitions；该模板片段未定义逐项入场曲线，不能由控件名称推导。S11采用真实WPF搜索录屏，不模拟建议弹出。
- [SplitView左侧Overlay打开](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/controls/dev/SplitView/SplitView_themeresources.xaml#L54-L78) 的Pane X从负pane宽到0，clip X从正pane宽到0，同时遮罩opacity 0→1，均350ms、(.1,.9,.2,1)；[关闭](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/controls/dev/SplitView/SplitView_themeresources.xaml#L177-L200)反向移动并淡出遮罩，120ms同曲线。资源字典另有200/100ms名称，不能取资源名替代这个显式Storyboard时长。该具体路径对主窗镜头不作模仿。
- [Composition spring](https://learn.microsoft.com/en-us/windows/apps/develop/composition/spring-animations) 以阻尼比、周期、初速度及起终值描述物理响应；微软示例推荐值只对应特定属性和设计意图，不是全部控件的默认。影片未选择spring，避免将示例参数套在真实录屏上。另见 [关键帧与easing](https://learn.microsoft.com/en-us/windows/apps/develop/motion/key-frame-and-easing-function-animations)、[Composition时间动画](https://learn.microsoft.com/en-us/windows/apps/develop/composition/time-animations) 和 [自然运动](https://learn.microsoft.com/en-us/windows/apps/develop/composition/natural-animations)。

## Film Adaptation 与 Recipes

影片数值均为自主设计。毫秒转帧 `floor(ms*60/1000+0.5)`；83→5、150→9、167→10、250→15、333→20。关键帧以两个整数帧坐标之间的间隔计时：例如0→15为15帧间隔，结束状态从局部帧15保持；短镜确保结束帧仍位于镜内。没有足够空间时删运动而非压缩操作。画布坐标左上(0,0)，+Y向下；目标矩形由实拍确定。WGC素材为物理像素，DIP×实际DPI/96才是对应显示物理尺寸；先校准捕获边界再乘合成缩放。下述位移为1920×1080成片像素，不是源码DIP。

| Recipe | 起止、时序及使用边界（影片） |
|---|---|
| A Surface | 仅独立文字/辅助面：Y +24→0，15帧 Direct Entrance；opacity 0→1 前5帧线性；scale=1、clip不变。退出可用Y 0→−16、10帧 Direct Exit，opacity最后5帧1→0。锚点面自身中心；不对正在播放的原生UI进退叠加。S18标签可用；默认硬切。 |
| B Existing / F Focus | 同一窗或素材按焦点锚定等比缩放、平移；15–20帧 Existing，透明度1、固定裁切边界；中心随目标焦点解算，非窗口中心盲推。S26/S46，操作前或后完成并稳定，原生动画中固定镜头。 |
| C Connected | 只对同一take、同一对象实施。源矩形到目标矩形等比几何；主位移/scale 18帧(.8,0,.2,1)，回程9帧(.1,.9,.2,1)；如源目标宽高比不同，用等比缩放加clip，绝不拉伸。影片可选前进 dip：Y 0→8→0px，0/12/18帧，分别(.35,0,.55,1)/(.45,0,.55,1)，不加Z或额外scale；仅静态内容、无真实拖拽时使用。主体、clip同步；不与A叠加。跨镜如素材不连续改硬切。S25→26候选须核对同take。 |
| D Coordinated | 跟随主体的标签与画布作为整体同一矩阵；必要的独立标签延迟2帧、淡入5帧，固定终点；不能挡住文字或与主体相撞。原生元素不拆层。S18仅真实功能标签。 |
| E Reveal | 裁切仅为构图：窗口视口由源矩形等比扩至目标，15帧 Existing，opacity=1；无任意扫光。真实操作已经开始则先固定构图。S29→30可用同源画布对位，否则切。 |
| G Typography | 有文字才用；Y +12→0 /10帧 Direct，opacity 0→1 /5帧；尾板默认硬切并持续稳定，不做逐字入场。不可遮真实控件。 |
| H Cursor | 只重建真实轨迹和动作；详见下节。禁止与B/C使用不同变换。UIA Invoke不生成虚假按压或点击圈；源游戏自带指针不重复叠加。 |
| I Native | 真实启动、InfoBar、选人、地图、计时、呼吸、节点预览以1×完整播放；镜头固定、opacity=1、不叠二次运动；实际片段缺失则保留条件，不模拟。 |
| J Cut / Hold | 硬切、匹配构图和静止是正式决策；同一次业务才可暗示因果。连续母带可剪等待，不能剪掉关键动作。S47–50均硬切；无需强制运动。 |

A/D/G可在真实内容静止时组合；B/C/E同一主体一次只选一种。鼠标H跟随素材变换；I优先，J可与任何镜头边界组合。多个属性的帧数分别计算，不叠两次同一跨镜运动。绝不在S09/10 InfoBar、前台呼吸及S12/16/24/33真实入场上叠模拟进场。未来多套BPUI只在相同数据、角色和实际已验证布局间对准共同锚点硬切；社区包未提供前不改变S34–37。启动素材仅为候选开场，T-STARTUP-11为真实Splash→后台，VFR动态间隔须复核，不插入现有52镜，不重制启动。

## 光标与同步

`CursorTimeline.cs` schema 2 按约8ms循环采样（实际取决于调度），记录 `mediaSeconds`、screen、capture、每样本 targetBounds、buttons、cursorHandle、insideTarget；`NativeInput.cs` 的 SendInput 记录 button-down/up、click/double-click、drag-start/end、wheel，UIA Invoke有独立事件语义。click汇总事件可能晚于按下；用 down/up 对齐真实反馈，双击保留两组 down/up，拖拽从down到up连续，不能将汇总再当第二次点击。UIA调用没有鼠标按压时不补造点击。未被该记录器捕获的真实硬件事件不能假定完整。

每轨 `mediaZeroHostTicks` 是 FFmpeg `showinfo` 首帧日志被读取的单调时钟观测值，`firstVideoFramePtsMicroseconds` 是源PTS；缺首帧时回退启动ticks，标记低可信。日志到达有延迟，不是硬件采集时间保证；以同一可见事件逐帧校准残差，不能仅凭标记宣称帧精度。跨轨对于同一事件用各轨 `mediaSeconds=(eventTicks-zeroTicks)/frequency`，或各轨播放放行事件算相对时间，按各自PTS解码；旧take时间基准可能不同，先核对各侧车，禁止直接以同一媒体秒对齐。逐帧对照按钮反馈和前台变化，未知偏差不能通过伪造同步掩盖。

每帧按视频PTS求相邻样本在同一单调时间上的线性插值；不额外施easing、不穿越轨迹缺口或窗口跳变，缺数据则隐藏而非猜路径。`capture = screen − 当时目标客户区原点`，逐样本处理窗口移动；侧车 `initialBounds` 实际在Dispose读取，不能作为录制开始时可靠边界。屏幕/客户坐标与WGC输出边框可能不同，依实帧尺寸、DPI和可见控件校准；不要再次无条件乘DPI。将素材点先减裁切原点，再乘等比scale和加画布平移；热点而非图标左上落在采样点，素材、clip、光标共用矩阵。根据insideTarget、前景、实际动作窗口与真实进入/离开显示；无有效轨迹就隐藏或使用镜头硬切与真实控件反馈，不生成装饰性鼠标。检查被遮挡、窗口变动、双击与拖动的时间和按压/hover状态。

## 逐镜 Motion Plan

帧区间为成片半开区间；未注明的进出均为硬切（J），镜内固定构图并保留操作和可读结果，I表示原生1×，H表示仅依侧车显示，隐藏表示不合成。所有裁切以指定焦点为锚，入镜前已经确定，不占镜内操作时间。每条最终取材以最新ShotList对应状态/take核验；若缺素材，以同业务状态真实素材或静止已核验结果替代，不能捏造动作；没有可证实的结果则留待采集。镜内无另列帧数即不加后期运动。

| ID / 成片帧 | 内容与运动决策、操作/原生、鼠标 |
|---|---|
| S01 [0,66) | MAIN完整前台居中；J/I，原生入场已结束后的全貌停留，四求生与监管同权；隐藏；切S02，非同场时间承诺。 |
| S02 [66,129) | 文件名、导入按钮；J/H，真实确认和结果留足，跳过文件等待；按文件名与S03队名对位，光标确认后按真实轨迹离开。 |
| S03 [129,213) | 同母带真实名单和队徽；J/I/H，导入后真实变化保留，名单外停指针；不重做入场，切色盘。 |
| S04 [213,299) | 色盘与真实队色输出；J/I/H，短拖与提交/防抖等待保留，按事件对齐前后台；不伪装逐像素同步；缺真实绑定则不表现同步。 |
| S05 [299,362) | Gr两监管与槽；J/H，两次真实点击及替换清晰，槽作锚；结束切地图，非连续业务变形。 |
| S06 [362,404) | 军工厂禁用及地图条；J/I，暗下真实反馈完整后切；H仅真实操作区，FRONT按1270×170等比；缺对应轨则静止真实禁用状态。 |
| S07 [404,446) | 月亮河与队伍；J/I/H，真实选图后按事件切到同次MapV2输出，中心对位；不补造OCR。 |
| S08 [446,488) | 地图条等比横贯；J/I，保留真实选定动画及队名，隐藏；切输入框，不能拉伸地图条。 |
| S09 [488,596) | 后台InfoBar、关闭、引导首步；J/I/H，原生入场、停留、关闭退场后才启动引导；画面固定，不加A。侧车只能显示实际指针，UIA关闭不伪造点击；源事件跨度大于镜长；具体剪辑条件见下方“S09时间预算”，不得以牺牲原生入场或关闭退场替代。 |
| S10 [596,698) | 下一步、计时和高亮→同次前台呼吸；J/I/H，前约72帧保留一次真实推进及计时变化，余下约30帧展示真实呼吸的一部分，不声称完整周期；后台/前台各自首帧校时，不暗示跳过两步。 |
| S11 [698,867) | 拼音输入、结果和提交；J/H，输入、等待结果、Tab交接真实1×；输入框作焦点，鼠标只在实际需要时显示；缺结果则不声称成功。 |
| S12 [867,1015) | 同take后台确认→透明前台杂技卡；J/I，按各轨时钟和事件切换，保留原生落位；前台隐藏鼠标，不称S10之后连续完成。 |
| S13 [1015,1184) | 天赋十字；J/H，两个真实点击左→右及状态停留；十字中心锚，切角色卡不暗示前台有天赋图标。 |
| S14 [1184,1268) | 求生Ban与监管Ban；J/I/H，真实按压和禁用状态读清，列表位置匹配，不添加红叉；非一次五选。 |
| S15 [1268,1292) | 全局禁用真实列表；J静止24帧，隐藏；熟悉纹理短闪，不承担讲解或识别能力承诺。 |
| S16 [1292,1399) | 歌剧演员空槽→完整卡；J/I，保留原生进入，隐藏；卡片中心接S17全貌，不叠变换。 |
| S17 [1399,1569) | MAIN完整前台；J/I 170帧停留，隐藏；切SMART须明确另一场。 |
| S18 [1569,1653) | SMART开关、来源、BO5；J/H，一次真实开关；如确有标签“智慧 BP”，用G前10帧入、稳定不遮控件，原生控件不动；全窗/队名建立场景边界。 |
| S19 [1653,1695) | 游戏禁用；J/I，真实确认前后，保留源鼠标不另合成；待逐帧确定有效源点，未确认则不暗示已提交。 |
| S20 [1695,1779) | SMART后台自动写入；J/I/H，真实识别后状态与空白处静止鼠标；等待可剪，禁止手动补录；映射正确的真实take方可用。 |
| S21 [1779,1821) | 游戏求生者选择；J/I保留源鼠标，真实输入后切后台；以事件和首帧时钟对齐，不能凭相同媒体秒。 |
| S22 [1821,1947) | 同场后台槽→透明前台卡；J/I，核对角色、逐项真实落位和最后完整阵容；后台指针静止，前台隐藏；不伪装一次一键。 |
| S23 [1947,1989) | 游戏厂长确认；J/I保留源鼠标，以同一次确认接S24；未记录的后续操作不补造。 |
| S24 [1989,2073) | SMART前台厂长原生入场、四人同框；J/I，Alpha保留，隐藏；停稳后切Designer，跨数据场景不用C。 |
| S25 [2073,2157) | builtin Designer全貌、SurPick0；J/H，真实选择可读，Designer示例数据保留；切S26，同take可接C但须几何与时间核实。 |
| S26 [2157,2325) | 同take真实拖动、吸附、属性；开始前最多15帧B从全貌聚焦选框，锚点SurPick0；若动作已开始则固定构图硬切。H随同矩阵，拖拽1×、释放和宽度输入完整；不保存。 |
| S27 [2325,2367) | 图层树和选框；J/H，固定同框，单击反馈及关联可读；切绑定，不在42帧内叠推拉。 |
| S28 [2367,2430) | 绑定路径与独立预览；J/H，真实路径停读，临时修改和恢复仅在实际录到时展示；切行为面板，不声称实时比赛。 |
| S29 [2430,2472) | 现有Parallel动画图；J/H可选，图结构停读，固定画面；向S30同一图按端口位置匹配硬切，不占42帧操作预算。 |
| S30 [2472,2598) | Delay节点和Branch2→In连线；J/I/H，真实拖入、按住、端口吸附与释放连续1×，端口为锚；不添加模拟线；缺轨则依真实UI反馈、不补光标。 |
| S31 [2598,2682) | Delay属性和节点图；J/H可选，真实节点和属性停读，不输入虚构值；切真实预览。 |
| S32 [2682,2745) | 节点执行日志及预览；J/I/H仅真实操作，预览自然播放；切S33时标为不同母带的方向匹配，不能声称修改已发布。 |
| S33 [2745,2829) | 独立MAIN builtin角色入场；J/I，原生700ms动作不重做，窗口正视，隐藏；与S32仅匹配方向，非同一状态。 |
| S34 [2829,2913) | 包管理导出；J/H，真实文件名和确认可读，文件名作下镜锚；不引入社区包。 |
| S35 [2913,2976) | 隔离导入、取消激活；J/H，确认后成功列表和builtin活动状态保留；等待可剪，不宣称导入即激活。 |
| S36 [2976,3018) | 管理器切回builtin；J/H，真实点击与活动状态清楚，42帧内不加A；不显示派生包输出。 |
| S37 [3018,3102) | 已核验builtin MAIN前台；J/I，完整构图静止，隐藏；不做A/B换肤。 |
| S38 [3102,3207) | 半场三跑按钮与比分；J/H，真实一次点击、结果和队伍关系读清；不称OCR结算。 |
| S39 [3207,3270) | MAIN-SCORE真实3:1及W/D；J/I，数字和队名锚，隐藏；硬切独立POST，不能当同一局连续结算。 |
| S40 [3270,3354) | 赛后蜘蛛33→真实OCR进度；J/I/H仅实际触发，独立SOURCE/BACKEND按事件对齐；15%→45%为实录，缺失值不补。 |
| S41 [3354,3417) | 同次真实GameData监管数据；J/I，蜘蛛33可读，隐藏；错误姓名及空表不包装成全表准确，FRONT独立时钟。 |
| S42 [3417,3480) | 内置插件列表；J/H，真实选择及名称可读，避开Web Renderer；选中条位置接下一镜。 |
| S43 [3480,3564) | 比赛秒表真实开始及走动；J/I/H，按下后指针按真实轨迹离开，数字保持可读；不虚构FocusKeeper。 |
| S44 [3564,3669) | 社区市场真实3DViewerIDV详情；J/H，真实点击、作者与版本停读；采集时复核版本，不暗示安装或生成3D。 |
| S45 [3669,3711) | 经典模式开关及重启提示；J/I/H，一次真实点击和原生提示，跳切经过重启，不能做瞬变。 |
| S46 [3711,3837) | 重启后经典后台；J/H，先全貌稳定，空闲时后15帧B轻推中央（等比、中心锚、仅放大至可读），再停；若遮真实操作则省略推近。 |
| S47 [3837,3858) | MAIN角色卡回闪；J静止21帧，隐藏，匹配熟悉位置；无入退场。 |
| S48 [3858,3879) | 月亮河地图条回闪；J/I，21帧等比、横向形状对位，隐藏；无额外入退场。 |
| S49 [3879,3900) | 天赋选中态；J静止21帧，隐藏；无新点击。 |
| S50 [3900,3921) | 真实3:1数字；J静止21帧，隐藏，队伍归属正确；切全貌中心。 |
| S51 [3921,4110) | 已核验builtin完整MAIN前台；J/I，189帧稳定阅读队名、地图、Ban，隐藏；尊重音乐退出强段，不加镜头运动。 |
| S52 [4110,4236) | 产品图标、neo-bpsys及既定描述；J硬切后静止126帧，末48帧仅音频淡出；无鼠标，无额外口号。 |

跨镜C候选只在 S25→S26 同一源、同一对象且剪点经核验时使用：S25末保持源矩形，S26前18帧完成一次变换（采用C时替代B，不叠加），S25不预先重复动画；否则两镜硬切。S29→S30只做构图匹配，不冒充一条连续镜头。任何实际操作早于预计动画结束时，取消镜头运动而不移动事件或缩短操作。S47–50各21帧完全不套入退场。

### 原生呼吸和进度画面的边界

软件分镜基线 `c96c04fd433a7abb2b880b353ae85dfaef732f93` 的 `neo-bpsys-wpf/Resources/FrontedBehaviors/BpWindow.behaviors.json` 与本地软件HEAD该文件blob相同（`08dff065a52311749ec6fa67b0d230b89b23fb70`）。其中 `PickingBorderGuidanceBreathing` 在 `Guidance.StepChanged` 满足 PickSur 与对应索引时，先将边框设可见并线性opacity 0→1 /250ms，再循环1→0.25 /1000ms、0.25→1 /1000ms。具体实例和录制配置仍须核实。S10约30帧前台只表现真实周期的一部分，不加速至一个完整2秒循环，也不人为重建。软件源码是neo-bpsys项目的行为配置，不是WinUI参数。

WinUI [ProgressBar不确定进度模板](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/controls/dev/ProgressBar/ProgressBar.xaml#L95-L111) 是两个并行指标：首个0→1500ms到终点并保持至2000ms，第二个在起点保持750ms后到2000ms到终点，两者用(.4,0,.6,1)，循环；位置来自模板设置。此例说明协同与错峰，不能套用到S40的真实OCR进度或加速它。ProgressRing/AnimatedIcon取决于实际动画资源和状态，不能从ProgressBar反推。

### S09时间预算：以实际画面确定剪点

`T-GUIDANCE-WGC-02-BASE` 侧车的 `new-game-infobar-open` 为媒体2.753秒，是 `WaitForInfoBarCloseButton` 返回后的标记，**不是入场起点**；UIA close为4.335秒，`infobar-closed` 为4.881秒，启动对局引导按钮down/up约5.898/5.974秒，BanSur状态检查约6.213秒。InfoBar open标记到close标记约2.13秒，已超过S09的108帧/1.8秒，还没有包含标记前的入场和后续引导动作。不能从2.753秒直接入点后宣称完整入场，也不能把时码差当动画实际时长。标记来自脚本事件，不是帧级边界，须以视频PTS逐帧确定各起止。

只读抽取BASE画面观察：媒体2.50秒提示尚未显示，2.55秒已部分进入，2.70秒显示稳定；4.33秒仍稳定，4.50秒正在退场，4.60秒已不可见。其间存在源帧PTS与事件日志误差，以上为抽样而非逐帧边界。可先试三个1×候选片段：[2.45,3.05)约36帧（入场及阅读）、[4.28,4.70)约25帧（关闭及退场）、[5.84,6.24)约24帧（引导按钮及首步），总约85帧，尚留约23帧给边界和阅读。必须按实际视频PTS重选并核对完整动作；具体时刻不是最终剪点。仅在提示稳定等待及已关闭后的空闲内跳剪，实际光标随每段源时间重映射；不显示缺失的移动过程，也不伪造UIA按压。每段保持1×。以 `入场帧数 + 选留的稳定阅读帧数 + 关闭退场帧数 + 引导动作及结果帧数 ≤108` 为硬预算；跳剪后的指针也按原侧车分段重映射，不能凭空加按压。若逐帧复核证实这些必要片段仍不能同时容纳，保持本时间轴不变并提交人工Review：建议把超出帧数从相邻镜头借入或调整S09时长，明确影响S10及其后所有帧与音乐对位；未经批准不变更分镜，也不声称已找到可用剪点。

## Remotion 实施方式

未来项目采用 [useCurrentFrame](https://www.remotion.dev/docs/use-current-frame)、[interpolate](https://www.remotion.dev/docs/interpolate)、[Easing](https://www.remotion.dev/docs/easing)；[spring](https://www.remotion.dev/docs/spring) 仅在明确模型和参数时使用，本规范没有要求 spring。绝对帧为权威，Sequence 内局部帧要加回起点或明确使用局部坐标，不能混用。分段动画每段各自归一化和钳制；透明度、位置、尺寸、clip独立采样。不得依赖CSS transition、setTimeout、墙钟或随机状态。示意：

```ts
const enter = Easing.bezier(0, 0, 0, 1);
const existing = Easing.bezier(.55, .55, 0, 1);
const sample = (f: number, a: number, b: number, v0: number, v1: number, ease: (x:number)=>number) =>
  interpolate(f, [a, b], [v0, v1], {easing: ease, extrapolateLeft: 'clamp', extrapolateRight: 'clamp'});
// frame 是当前镜头局部整数帧。15是终点帧，之后稳定。
const y = sample(frame, 0, 15, 24, 0, enter);
const opacity = sample(frame, 0, 5, 0, 1, Easing.linear);
const dip = frame <= 12
  ? sample(frame, 0, 12, 0, 8, Easing.bezier(.35,0,.55,1))
  : sample(frame, 12, 18, 8, 0, Easing.bezier(.45,0,.55,1));
```

Bezier 的输入是时间横坐标 x：解 `Bx(t)=x` 后求 `By(t)`；不能将x直接当几何参数t。Remotion `Easing.bezier`负责此映射。目标矩形与源矩形等比时，用 `s0,s1`、同一素材局部锚点 `p` 与画布目标锚 `q0,q1`，以e分别插值 `s`、`q`，平移 `T=q−s*p`，得到 `Pcanvas=T+s*Psource`。源目标比例不一致则保持等比，以独立clip从源可见矩形过渡到目标可见矩形；不能用 `sx != sy` 扭曲真实 UI。将光标热点先转到同一素材局部坐标后应用相同矩阵和clip。透明前台保留Alpha及正确预乘语义，不能以黑底烘焙；VFR素材按PTS选择帧而不是按名义帧号假定连续。

多阶段需要每段独立曲线与帧边界；0/12/18只是影片dip参数，不是原始WinUI的绝对幅度。若以后确需物理运动，先固定模型、初始条件、阻尼和时基，逐帧确定性求值并单独审阅；不能把Remotion默认spring当WinUI。录屏播放1×且音乐是连续源区间，剪掉等待时以原事件和PTS重新建立映射。

## 交付后复核

1. 依据最新 `ShotList.json`/`Storyboard.md` 检查镜号、半开边界、take和状态，逐帧选择素材；逐帧核验所有真实操作与原生动画的完整性。S09/10 InfoBar、下一步和呼吸先于额外镜头设计。
2. SMART多轨以各自首帧及放行事件对齐，再以视觉事件校准日志延迟；确认对应同一场、角色和真实映射；不把现有局部素材说成全流程或赛后。POST独立检查识别错误与空表。
3. Designer确保仅builtin、编辑放弃；S32→33是独立片段匹配剪辑，社区BPUI仅在将来获得且确认同数据后另行审阅。核验前台Alpha、窗口比例、VFR和动态帧间隔。
4. 实际试听音乐瞬态、文字阅读时间和结尾回落；与动作冲突时保动作。核对光标热点、移动窗口和各轨事件，缺轨隐藏；原生动效期间镜头静止。
5. 研究期间读到的源码为main快照；实际SDK及发布版本可能不同。重用某个控件精确动画前重新核对对应稳定版本。未完成逐项追踪的控件与系统行为不能视为已证实。

参考入口：[Connected animation 与 coordinated](https://learn.microsoft.com/en-us/windows/apps/develop/motion/connected-animation)、[Storyboard](https://learn.microsoft.com/en-us/windows/windows-app-sdk/api/winrt/microsoft.ui.xaml.media.animation.storyboard)、[WinUI Gallery](https://github.com/microsoft/WinUI-Gallery)、[Windows App SDK](https://github.com/microsoft/WindowsAppSDK)、[Windows 开发文档](https://github.com/MicrosoftDocs/windows-dev-docs)。项目基线：`CreativeDirection.md`、`Storyboard.md`、`ShotList.json`、`AssetList.md/.json`、`MusicAnalysis.md`、`tools/PromoCapture/README.md`、`Progress.md` 及采集器源代码；它们是持续变化的只读参考。

### 补充源码路径与真实启动

- [LayoutTransition_partial.cpp Reposition](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/LayoutTransition_partial.cpp#L400-L452)：起点偏移为 start−destination，终点0；调用 ThemeGenerator 的 REPOSITION。AddDelete已安排删除后的重排时，避免另一重排覆盖；快速连续变更则可能不播放。 [Content](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/LayoutTransition_partial.cpp#L780-L855) 分 outgoing/incoming，分别交给生成器；[Entrance](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/LayoutTransition_partial.cpp#L1479-L1542) 从可配置offset到0；[AddDelete](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/LayoutTransition_partial.cpp#L2277-L2335) 在快速变化时放弃动画。这些调用点尚不足以给出生成器所有属性曲线；不把函数名或300ms内部调度常数误称最终动画时长。
- [Expander](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/controls/dev/Expander/Expander.xaml#L36-L88)：下展开Y从负内容高度→0、333ms、(0,0,0,1)，先可见；收起0→负高度、167ms、(1,1,0,1)，末帧隐藏。反方向用正高度；另一个收起分支隐藏在200ms。高度取实际模板，不是固定像素，出入不对称。[NavigationView indicator](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/controls/dev/NavigationView/NavigationView.cpp#L2375-L2397) 的跨层级指示器以边缘为中心ScaleY 0↔1、600ms；该控件专用参数不能迁移为整窗时长。
- 产品本地源码 HEAD `d26acc7cd8af5418e48fc91775cf90691c124f34` 的 `neo-bpsys-wpf/Views/Windows/MainWindow.xaml` 的 `StartupLoading` 在窗口Loaded后进度0→100历时750ms，然后loading opacity 1→0历时500ms，1.25s折叠；这描述的是后台加载层，不等同已录Splash全部运动。实际开场仍以真实take的PTS和完整运动为准，镜头固定，不人为复制进度。该文件与分镜软件基线 `c96c04f` 的blob不同，不能断言录制二进制具有相同时序；录制版本须在选片时核对。
