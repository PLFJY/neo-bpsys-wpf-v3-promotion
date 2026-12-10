# Windows Motion 动效设计规范

研究基线保留2026-12-10微软官方与固定WinUI源码研究；影片更新为2026-12-10最终重构N01–N34、[0,5761)、96.016667秒。音乐与整体策划待用户审阅；素材按原生窗口比例、WGC独立轨、BGRA/Alpha、PTS与独立光标侧车执行。本轮不实现Remotion。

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

## 逐镜 Motion Choreography（替代全部旧P/S对应）

以下均为**影片设计**，不是新增微软标准。A–J仍为上方参数库，N编号只引用新分镜。成片坐标1920×1080，矩形暂以归一化ROI表示，制作轮按每语实帧校准。姿态始终正视；单个原生动作期间机位固定。跨窗传递的是注意力，同一比赛值才允许Connected Motion，不能把不同对象变形成一个。

### 共用几何、层和时间

- 内容层顺序：统一黑/深灰底→原生媒体(含alpha)→必要的同源静态crop→真实光标→少量文字。前台用等比fit，不把透明黑当背景；MapV2 1270×170和比分长条保持比例。
- 安全区左右96、上下60px；文字通常32–44px，品牌名64px。作者行最长用32px，按实际字体宽度校准，不缩到不可读。黑底是合成底，不下载/上传包内资源。
- B Existing：15帧曲线(.55,.55,0,1)，等比画面从fit到局部（例如整体s=1→1.12）并移动锚点；opacity=1。只有同一素材的已静止内容可用；真实拖动、输入、原生动画期间不变换。
- C Connected：18帧(.8,0,.2,1)，同一队名字/图标从源rect到目标rect，x/y/等比scale/clip协同；只在不同取景的同一对象间。D Coordinated：主面0–15帧进入，配套输出延迟3帧后10帧到位；opacity前5帧独立。不得在软件已经原生进入时再入一次。
- E Gravity Dip：仅一次跨窗焦点交接，18帧，主平移按Connected，附加Y为0→8px(0–12帧，.35,0,.55,1)→0(12–18帧，.45,0,.55,1)，scale=1、opacity=1。幅度是影片像素，不是WinUI的80DIP；不要给图像再加1.1膨胀。
- F 属性焦点：同一已选控件，画布ROI→属性ROI，15帧Existing；先移动再提交。G文字：Y+12→0/10帧Direct与opacity0→1/5帧同时开始；停止后才读。无文字则无G。
- A Surface Entrance只在需要辅助面时用，当前不默认给每镜套A。H光标随同媒体矩阵；I原生1×；J硬切/停留都是正式设计，不要求每镜运动。
- 转场跨镜只执行一次；入镜前预置裁切不占操作时间。下表局部帧不含媒体剪等待的跳点；鼠标遇跳点隐藏/硬切，不补一段平滑假路径。所有动作发生帧从原事件与PTS确定，不把文字入场和鼠标点击机械绑同一鼓点。

| 镜 / 帧区间 | 逐镜编排、停稳与原生优先 |
|---|---|
| N01 [0,120) | I/J；固定画幅播放真实Splash短动作，s=1、opacity=1。无重制进度、无后期缩放；两秒不足就选择完整短动作而非截断或加速。 |
| N02 [120,360) | C/H；局部0–18帧在导入文件名与导入后相同Wolves队名之间建立锚；字形不同只用窗口焦点迁移，不拉伸文字。0–18结束后≥0.7秒读名单；中间加载等待用硬切。功能字用G一次。 |
| N03 [360,510) | D/H；0–15帧把色字段与同次前台栏组成操作/结果两面，第二面延迟3帧/10帧停稳。真实应用动作到来时镜头已固定；不可伪造色盘拖动。 |
| N04 [510,678) | J/H；固定同一成员区。Gr_mlx off与Gr_Jin on之间只剪等待，源轨迹在硬切处断开，真实切换反馈1×；不重做名单滑入。 |
| N05 [678,828) | E/H/I；先固定看月亮河真实点击；跨到长条时18帧焦点迁移+8px dip，须在原生选图反馈完成后；若不足则直接匹配硬切保留反馈，长条不拉伸。 |
| N06 [828,1068) | J/H；整个键入/空格/Tab阶段机位固定，以输入框/预览两者为ROI，保留真实字符出现。字幕0–10入后静止；搜索结果至少停0.5秒。不重造下拉。 |
| N07 [1068,1218) | J/H；四向同框，左→右真实轨迹连续，两个点击及选中态1×；不单独漂移图标。G字幕先出现，最后点击后留≥0.6秒。 |
| N08 [1218,1351) | J；当前Ban确认→全局行构图匹配硬切。每部分约1秒，行固定，不假画红叉、不做全局角色逐个飞入。 |
| N09 [1351,1458) | I；Drop第一镜固定完整猎手区域，原生进入/切换持续全镜，不叠B/C。隐藏鼠标。若动作长于1.78秒，从相邻N10借时而不是加速。 |
| N10 [1458,1632) | J；完整MAIN前台约2.9秒静止停留，保留所有指定Pick/Ban/global/map；s=fit，0–0原值，不补伪计分。 |
| N11 [1632,1872) | B/H；局部0–15帧从设计器全貌轻聚焦中央画布，之后固定；源4.100–6.588秒拖动必须完整。真实拖拽前后≥0.3秒保持，不追着鼠标运镜。 |
| N12 [1872,1932) | J；选中图层与同一控件属性同框1秒；不把1秒拿来做跨屏大移动，不虚构图层重排。 |
| N13 [1932,2052) | F/H；在源提交前用15帧从画布锚迁到右侧绑定属性，随后固定；真实绑定20.321秒提交后至少0.5秒反馈。不能让路径文字随镜头一直漂。 |
| N14 [2052,2232) | J/H；整张节点图先已建立，局部0–8帧稳态前垫，3.012–5.708秒拖放完整1×；固定镜头。不把catalog条目重新绘成宣传片节点。 |
| N15 [2232,2412) | J/H；ports ROI固定，Parallel.Branch2到Delay.In持续拖线2.685秒，首尾各保留约0.15秒。光标及暂态连线一同保真，不加后期电流。 |
| N16 [2412,2520) | I；预览控件保持固定，11.795秒真实PreviewStart与可见动画1×；没有事件payload的界面提示照实保留，不能自造成功预览。 |
| N17 [2520,2640) | I/J；与上一镜预览strip构图匹配硬切到另一内置前台实例，立绘原生裁切/透明度完整播放；不暗示临时图已上线。 |
| N18 [2640,2754) | J/H；导出确认与文件结果固定特写，最多一次硬切省略路径输入。无飞出文件纸片。 |
| N19 [2754,2850) | J/H；导入确认到包列表固定；同一列表位置保持，软件原生列表反馈不叠重排。 |
| N20 [2850,2898) | J；真实切回builtin的活动包反馈0.8秒，与后续全貌硬切；这里不承担阅读完整详情。 |
| N21 [2898,2964) | J；builtin全幅fit固定1.1秒，MAIN-SCORE同数据，复用T-MAIN-FULL-WGC-01 1440×810，禁止把旧空阵容包素材填满。 |
| N22 [2964,3057) | J/G；IGL全幅硬切（T-SCORE-03 720×405，短镜接受柔软），作者名从局部0–5帧opacity0→1（不位移，以保证1.55秒阅读）；其余帧稳定；没有作者页或独立背景。 |
| N23 [3057,3150) | J/G；ACS同一外接rect硬切，作者同0–5帧淡入，长行至少1.45秒稳定；包本身无动画也照实展示，不后期补角色入场。 |
| N24 [3150,3390) | D/G；游戏全景先显示1.5秒，SmartBP·BO5演示标签一次10帧；切后台固定自动应用开关/当前步骤区，再前台已核验Ban行；后台SmartBP页没有角色表，不造表；不长期三小窗。EN/JA回放说明保持整个SMART段；没有伪OCR扫描动画。 |
| N25 [3390,3660) | J/I；游戏→后台自动应用开关/引导状态→前台三次焦点硬切；角色只在游戏/前台排位对应，不虚构后台可见角色值；媒体时钟先校准，原生更新固定；不以过度Connected混淆读取/确认的时间。 |
| N26 [3660,3900) | I/J；游戏厂长存在→后台应用→前台原生进入。进入镜头保持静止，不用音乐节拍缩短真实延迟；等待省略在明确切点。 |
| N27 [3900,4068) | J；后台实际步骤名/计时固定2.8秒，引导变更先完成再读，不叠“天赋识别成功”文字或OBS示意。 |
| N28 [4068,4188) | J/H；ScoreV2按钮与记录表固定2秒，真实点击/记分反馈；对齐源事件最终选点。 |
| N29 [4188,4308) | J；媒体4.25–6.25秒顶栏裁切，先完整播放0–0→3–1变化再静止≥1秒；不加跨窗运镜。IGL整幅原片720×405，按真顶栏比例，不冒充长条窗口。 |
| N30 [4308,4548) | J/G；原始截图1秒，按钮0.7秒，结果1.3秒，真实输出1秒；每个镜内固定，不模拟表格逐格输入。识别等待有明确硬切；字用0–10帧一次入。 |
| N31 [4548,4818) | J；内置条目1秒→工作秒表1.5秒→市场详情2秒，三个固定视图。裁去开发Bridge。窗口比例和字体真实，不夸张放大版本号/社区作者。 |
| N32 [4818,4998) | J；0–36帧现代后台参照→重启后的经典shell144帧；固定整体形态，无实时窗口变形，不额外开关教程。 |
| N33 [4998,5370) | B；只在前台没有原生进入时0–20帧从s=1.04→1、画幅中心回稳，后约5.8秒完整展示；若计时/呼吸本身成为视觉焦点则直接固定fit。 |
| N34 [5370,5761) | G；局部0–10帧产品名Y+12→0，opacity0→1前5帧，描述同一组；之后稳定。成片93.4秒(源约277秒)后全组opacity1→0历时60帧线性，余下约1.6秒黑场与自然尾静；不在原曲回升时先淡黑。 |

### 音画与三语校准

音乐11.295秒接点以N04→N05功能/画幅变化承接；不是以切镜掩盖拼接。22.520秒Drop由N09原生进入承担，67.797秒Outro由N28记分承接。出处和声/鼓型仍要听审，镜头起点量化至最近帧，音乐样本不为了帧点反向拉伸。

三语共享上述曲线/帧数/主镜长，但同一UI的边界、DPI和译名宽度不同。ShotList的ROI只是源图归一化策划；每语先从真实帧识别目标rect，再转成统一画幅，保留scale等比，clip单独变化。未知素材源时码为null；没有有效侧车不生成路径。作者名三语同一字形/时长/位置；游戏原片共享，不共用中文后台像素坐标。

### 当前素材的限制

N23等PU01；N21/N22中文已有同数据输出，不以Game1空槽旧包片段代替；EN/JA短动作PU02未录，禁止把同中文素材配翻译字幕视作完成。T21与EN29/JA32分别是真实OCR和识别事件回放。原生VFR通常低于60个新帧/秒，用PTS采样并披露不足，不插帧或填重复帧冒充采集性能。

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

多阶段需要每段独立曲线与帧边界；0/12/18只是影片dip参数，不是原始WinUI的绝对幅度。若以后确需物理运动，先固定模型、初始条件、阻尼和时基，逐帧确定性求值并单独审阅；不能把Remotion默认spring当WinUI。录屏播放1×，音乐按MusicAnalysis的两段EDL映射，剪掉等待时以原事件和PTS重新建立映射。

### 补充源码路径与真实启动

- [LayoutTransition_partial.cpp Reposition](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/LayoutTransition_partial.cpp#L400-L452)：起点偏移为 start−destination，终点0；调用 ThemeGenerator 的 REPOSITION。AddDelete已安排删除后的重排时，避免另一重排覆盖；快速连续变更则可能不播放。 [Content](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/LayoutTransition_partial.cpp#L780-L855) 分 outgoing/incoming，分别交给生成器；[Entrance](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/LayoutTransition_partial.cpp#L1479-L1542) 从可配置offset到0；[AddDelete](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/dxaml/xcp/dxaml/lib/LayoutTransition_partial.cpp#L2277-L2335) 在快速变化时放弃动画。这些调用点尚不足以给出生成器所有属性曲线；不把函数名或300ms内部调度常数误称最终动画时长。
- [Expander](https://github.com/microsoft/microsoft-ui-xaml/blob/1b5b1a0ccc05ce5c8b5931dc303666975b57f498/src/controls/dev/Expander/Expander.xaml#L36-L88)：下展开Y从负内容高度→0、333ms、(0,0,0,1)，先可见；收起0→负高度、167ms、(1,1,0,1)，末帧隐藏。反方向用正高度；另一个收起分支隐藏在200ms。高度取实际模板，不是固定像素，出入不对称。[NavigationView indicator](https://github.com/microsoft/microsoft-ui-xaml/blob/d7b408df042e3e6396865618eebe48b760fffa6d/controls/dev/NavigationView/NavigationView.cpp#L2375-L2397) 的跨层级指示器以边缘为中心ScaleY 0↔1、600ms；该控件专用参数不能迁移为整窗时长。
- 产品本地源码 HEAD `d26acc7cd8af5418e48fc91775cf90691c124f34` 的 `neo-bpsys-wpf/Views/Windows/MainWindow.xaml` 的 `StartupLoading` 在窗口Loaded后进度0→100历时750ms，然后loading opacity 1→0历时500ms，1.25s折叠；这描述的是后台加载层，不等同已录Splash全部运动。实际开场仍以真实take的PTS和完整运动为准，镜头固定，不人为复制进度。该文件与分镜软件基线 `c96c04f` 的blob不同，不能断言全部较早take的二进制具有相同时序；本地runtime版本v3.46.1.1000-preview，仍依实际take的PTS核对。


## 制作轮复核

音乐先由用户听审；之后按N01–N34锁镜、PU01同数据、PU02本地化、PU03中文导入、源PTS与真实鼠标，逐镜检查阅读与原生动作完整性。动画图未保存与前台实例之间不建立假因果；素材不足时延长真实动作或取消后期运动。本轮未实现也未渲染Remotion。
