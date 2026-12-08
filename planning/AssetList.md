# neo-bpsys 宣传片：素材需求与采集可行性

> Phase 1 / 2026-12-09 / 人工Review稿  
> **26项素材需求，15项待采集软件母带/输出组。** 已有4项来源包，其中A04仅参考；A23是主方案唯一硬性外部内容依赖。  
> 这是素材规划，不代表已采集、制作或跑通全部功能。结构化同稿见 [AssetList.json](AssetList.json)，关联镜头见 [ShotList.json](ShotList.json)。

## 获取方式总表

| 类别 | 数量 | 素材编号 | 对用户的要求 |
| --- | --- | --- | --- |
| 1 可直接从软件或文档仓库提取 | 4 | A01、A02、A03、A04 | 由仓库提取或后续代理完成 |
| 2 运行软件 / UI Automation / 鼠标模拟采集 | 11 | A07、A08、A09、A10、A11、A12、A13、A15、A16、A19、A20 | 由仓库提取或后续代理完成 |
| 3 现有业务服务、DI与插件接口初始化或触发 | 5 | A06、A14、A17、A21、A22 | 由仓库提取或后续代理完成 |
| 4 真实游戏录像或游戏环境 | 2 | A18、A23 | 一份同场游戏原片或可访问游戏环境 |
| 5 用户可选提供的社区BPUI、历史赛事录像 | 2 | A24、A26 | 可选，不影响基础版 |
| 6 后续由Remotion生成 | 2 | A05、A25 | 由仓库提取或后续代理完成 |

`existing`是已有文件；`existing_reference_only`只作构图参考；`capture_pending`未录制；`planned`是后续准备；`external_needed`未取得外部源；`source_partially_available`仅有备用样本；`optional_external`不构成基础版依赖。JSON中空来源路径表示没有文件，不是已成功下载。

素材shotIds包含支持性关联；实际入画依赖以每镜assetIds为准。例如A03支持真实前台运行，快闪仍优先裁A10/A15/A21录屏，不把原画资源拼成虚构软件画面。A24/A26是替换项，不在基础版镜头assetIds中。

## 统一模拟赛事数据

### 固定身份与比分

演示赛事 **DEMO-01**，BO3，使用本地GameRule配置，不宣称复现某届官方规则。画面S02只出现一次“演示赛事”，避免把虚构战队当客户案例。

| 身份 | 队伍 | 首发求生者（按0–3槽位） | 监管者 | Logo |
| --- | --- | --- | --- | --- |
| HomeTeam | 雾港 MIST | 0 MIST·岚 / 前锋；1 MIST·川 / 击球手；2 MIST·禾 / 调香师；3 MIST·汐 / 魔术师 | MIST·夜 / 摄影师 | A05 M透明字标 |
| AwayTeam | 赤岸 REEF | 0 REEF·澜 / 佣兵；1 REEF·岸 / 祭司；2 REEF·朔 / 先知；3 REEF·舟 / 古董商 | REEF·烬 / 蜘蛛 | A05 R透明字标 |

| 成员 | 暂定GameId | 用途与规则 |
| --- | --- | --- |
| MIST·岚 | `MIST_Lan` | 展示名固定；A23确定后替换为原片实际游戏ID，所有相关镜统一更新。 |
| MIST·川 | `MIST_Chuan` | 展示名固定；A23确定后替换为原片实际游戏ID，所有相关镜统一更新。 |
| MIST·禾 | `MIST_He` | 展示名固定；A23确定后替换为原片实际游戏ID，所有相关镜统一更新。 |
| MIST·汐 | `MIST_Xi` | 展示名固定；A23确定后替换为原片实际游戏ID，所有相关镜统一更新。 |
| MIST·夜 | `MIST_Ye` | 展示名固定；A23确定后替换为原片实际游戏ID，所有相关镜统一更新。 |
| REEF·澜 | `REEF_Lan` | 展示名固定；A23确定后替换为原片实际游戏ID，所有相关镜统一更新。 |
| REEF·岸 | `REEF_An` | 展示名固定；A23确定后替换为原片实际游戏ID，所有相关镜统一更新。 |
| REEF·朔 | `REEF_Shuo` | 展示名固定；A23确定后替换为原片实际游戏ID，所有相关镜统一更新。 |
| REEF·舟 | `REEF_Zhou` | 展示名固定；A23确定后替换为原片实际游戏ID，所有相关镜统一更新。 |
| REEF·烬 | `REEF_Jin` | 展示名固定；A23确定后替换为原片实际游戏ID，所有相关镜统一更新。 |

地图为永眠镇（`EversleepingTown`），MIST选择；红教堂（`TheRedChurch`）由REEF禁用。第1局上半MIST求生、REEF监管。当前Sur Ban为祭司、先知、佣兵、古董商，当前Hun Ban为空，符合本地G1配置。第一对自动Pick是前锋/击球手，后续调香师/魔术师与蜘蛛按实际工作流完成。

天赋提前人工配置：本演示四Sur使用BorrowedTime + KneeJerkReflex；监管者Detention + TrumpCard，特质Blink。A23若可见实际天赋不同，录前统一改成真实源，不声称SmartBP识别这些值。无需额外拍一个天赋教程章节。

| 半场 / 进度 | 求生 / 监管 | 录入结果 | 主队MIST / 客队REEF | 大比分 |
| --- | --- | --- | --- | --- |
| Game1FirstHalf | MIST / REEF | Escape3 / 三跑，手动 | 3 / 1 | 尚未完成整局，双方W0D0 |
| Game1SecondHalf | REEF / MIST | Tie / 平局，手动 | 2 / 2 | 两半完成后主W1D0、客W0D0 |
| 第1局合计 | 按主客历史归属 | 自动派生 | 5 / 3 | MIST赢第一局 |
| Game2FirstHalf | MIST / REEF | 未录入 | 新局半场Result为null；不要把历史5:3当本局当前小比分 | 历史W1D0 / W0D0保留 |

下半阵容固定为REEF的佣兵/祭司/先知/古董商，对MIST摄影师；视频不展开此段BP，只用真实进度和队伍方向表明省略了一整个下半比赛。角色名字来自演示方案，不与第一半的场上同一队员混淆。

第2局地图先人工重置地图BP，再将已用永眠镇设全局禁用，本局尚未选图；NewGame不自动清图。第2局：MIST上一局四Sur和REEF蜘蛛进入全局禁用；当前Pick为空。按本地G2配置SurGlobalBan=4、HunGlobalBan=1。暂存记录与生效列表不能混为一列：角色选择服务先记录，NewGame/启动引导更新生效；快照导入会清暂存，详见后面的采集顺序。

### 赛后数据

主版只用A23同场结算帧的真实OCR值，不能为了凑以下数字修改游戏图。当前仓库的原始备用样本确实是前锋/击球手/调香师/魔术师对蜘蛛，数值如下；如使用，S31标“游戏结算样本”，不声称与开头同一次实战。

| 求生角色 | 破译% | 砸板 | 救人 | 治疗 | 牵制秒 |
| --- | --- | --- | --- | --- | --- |
| 前锋 | 143 | 1 | 1 | 1 | 64 |
| 击球手 | 252 | - | - | - | 40 |
| 调香师 | 7 | 3 | - | - | 136 |
| 魔术师 | 111 | - | 3 | - | 68 |

监管者蜘蛛：剩余密码机0、破坏板子7、命中27、恐惧震慑1、击倒11。源文件为 [SmartBp-MatchStatisticsSample.webp](../../neo-bpsys-docs-next/src/user-guide/images/SmartBp-MatchStatisticsSample.webp)。未识别空列沿PlayerData实际空值语义处理；DecodingProgress内部不含百分号。**这些统计不能证明三跑结果**，比分镜头仍是独立的演示赛事人工结果操作。

### 状态快照与布局版本

以下是策划状态，不是可直接导入产品的JSON Schema。下一阶段以真实软件导出保存。

| ID | 进度 / 阵营 | 定义 |
| --- | --- | --- |
| D0 | Game1FirstHalf；MIST Sur / REEF Hun | 录前基础：4名主队求生者、1名客队监管者；上场前3人，第四人用于S03；Pick空、比分未记录。 |
| D1-MAP | Game1FirstHalf；MIST Sur / REEF Hun | 永眠镇已选、红教堂已禁、双方首发阵营确定；角色Pick仍空。 |
| D1-BAN | Game1FirstHalf；MIST Sur / REEF Hun | 祭司/先知已Ban；引导进入PickSur[0,1]，全局禁用计数0。 |
| D1-PRE | Game1FirstHalf；MIST Sur / REEF Hun | 与D1-BAN相同；SmartBP开始前；前两Pick空；启动识别设置已准备。 |
| D1-PAIR | Game1FirstHalf；MIST Sur / REEF Hun | 前锋/击球手自动写入0/1；引导按完成槽追赶到BanSur[2]，不跳过缺失步骤。 |
| D1-FULL | Game1FirstHalf；MIST Sur / REEF Hun | 完成四Sur+蜘蛛，后两Ban补齐；人工设置天赋/闪现，停止计时；暂存Game1全局记录；比分均未结算。 |
| D1-REPLAY | Game1FirstHalf；MIST Sur / REEF Hun | D1完成态的演示重放：录前让0位为空，再选前锋；正式镜头仅展示保存后L-B动画结果。 |
| D1-POST | Game1FirstHalf；MIST Sur / REEF Hun | 当前角色与D1-FULL一致，Data由真实结算帧OCR回填；比分尚未手动录入。 |
| D2 | Game1FirstHalf；MIST Sur / REEF Hun | 人工录入Escape3；第一半主3客1，大比分仍0:0。 |
| D3-PRE | Game1SecondHalf；REEF Sur / MIST Hun | 通过UI下一局推进G1下半后手动换边，保持第一半3:1；本半结果未录入，首发角色按固定下半阵容。直接NewGame服务调用须自行设进度。 |
| D3 | Game1SecondHalf；REEF Sur / MIST Hun | 本半Tie(2:2)，整局主5客3，MIST W1D0 / REEF W0D0；两半阵营历史不随换边改变。 |
| D4 | Game2FirstHalf；MIST Sur / REEF Hun | 新局当前Pick空；G1历史5:3与整场大比分主W1D0客W0D0保留，第2局半场Result未录入；SurGlobalBan4/HunGlobalBan1；G1主队四Sur与客队蜘蛛生效。 |
| P0 | 布局/预览/品牌；HomeTeam Sur / AwayTeam Hun | 产品固有隔离预览；幸运儿/厂长/Player1–5，非模拟赛事快照。 |
| P1 | 布局/预览/品牌；HomeTeam Sur / AwayTeam Hun | P0，加几何与TextBinding编辑；图层操作最终复位。 |
| P2 | 布局/预览/品牌；HomeTeam Sur / AwayTeam Hun | P1，加五节点700ms进入图；先保存图，再保存布局为L-B。 |
| L-B | 布局/预览/品牌 | 布局保存产物，不是比赛状态；正式赛事仍为DEMO-01。 |
| BRAND | 布局/预览/品牌 | 实际产品图标与文字尾板，无比赛状态。 |

| 布局 | 来源 | 明确变化 |
| --- | --- | --- |
| L-A / builtin | 内置原版 | 不修改内置原版 |
| L-B / Promo-B | 内置用户副本；后续通过设计器编辑 | SurPick0.Left 0→4；Width 141→133，保持中心，不能遮挡相邻框；SurTeamName使用TextBinding.Sources[0].Path=CurrentGame.SurTeam.Name；保留CharacterPickTransition触发器与退出图；进入图改为不读取Event的五节点700ms ClipInsetLeft展开；可在软件实际属性范围内调整字条墨黑/纸白对比；不加粒子、发光或虚构数据流 |

P0–P2的幸运儿/厂长、HomeTeam/AwayTeam与预览比分来自产品代码。通过控制外框匹配到真实前台，不能替换其内容伪造“实时预览数据同步”。

## 统一录制规格与素材复用

- **分辨率与DPI**：16:9成片3840×2160/60 CFR。WPF逻辑尺寸与物理像素分开记录；后台优先4K且字可读，实机通常需150–200%DPI；前台按窗口原比例放大，不拉伸长条窗口。
- **帧率与母带**：所有动态素材以原生60fps为目标；有30fps游戏素材须标注，不能声称插帧为原生60。可见点击和原生动画1倍速，母带前3秒后5秒余量。建议高质量中间编码/CFR；具体编码方案在下一阶段验证。
- **透明条件**：独立前台优先保留可合成alpha；先试RGBA/PNG序列等实际能力。普通OBS NV12/MKV不默认有alpha。若alpha不可靠，直接在已确定的真实游戏背景上录合成结果，并保留独立窗口原片；不能抠去半透明边缘。
- **同步证据**：同源动作母带保留同步标记/原声时间码；A10至少连续三源总览。正式多路高分辨率方案待设备试录；不默认已有Source Record等额外插件。无法并行时用连续总览作证明，高清特写另录且如实记录复现。
- **后续命名**：后续建议raw/<AssetId>/<take>_{backend|frontend|game}.mkv及sidecar记录D状态、布局版本、DPI、客户端像素、fps、色彩、录制时间码；本阶段不创建素材目录或sidecar工具。
- **建议采集顺序**：先T-ROSTER→T-MAP→T-BAN→T-SMART→T-POST→T-SCORE→T-NEXT，连续保留真实G1选角暂存记录；再Designer/绑定/节点/保存重放，最后BPUI/总览/Web/补录干净前台。剪辑顺序不等于采集顺序。

默认窗口与画布确实不是一律16:9：

| 窗口 | WindowSettings逻辑宽×高 | Canvas逻辑宽×高 | 构图方式 |
| --- | --- | --- | --- |
| BpWindow | 1440×810 | 1440×810 | 16:9等比输出，可调整真实窗口尺寸/DPI取得更高像素 |
| CutSceneWindow | 1440×810 | 1440×810 | 16:9等比输出，可调整真实窗口尺寸/DPI取得更高像素 |
| GameDataWindow | 1440×810 | 1440×810 | 16:9等比输出，可调整真实窗口尺寸/DPI取得更高像素 |
| MapV2Window | 1270×170 | 1905×255 | 长条保持比例，局部放大或叠在真实游戏背景 |
| BpOverviewWindow | 1132×182 | 1132×182 | 长条保持比例，局部放大或叠在真实游戏背景 |
| ScoreGlobalWindow | 1440×195 | 1440×195 | 长条保持比例，局部放大或叠在真实游戏背景 |
| ScoreSurWindow | 480×152 | 480×152 | 长条保持比例，局部放大或叠在真实游戏背景 |
| ScoreHunWindow | 480×152 | 480×152 | 长条保持比例，局部放大或叠在真实游戏背景 |

WPF文字和矢量控件可随窗口尺寸/DPI重新渲染，贴图仍受原分辨率限制。BP背景实测1920×1080 RGBA；地图背景1905×255。不能把1080p录屏放大后称为原生4K采集。

**一次采集、多镜复用：**

- T-GAME=A23一次提供BP/动作/结算
- T-ROSTER=A07，S02–03
- T-MAP=A08，S04–05/S43
- T-BAN=A09，S06–07
- T-SMART=A10，S09–15/S41–42/S46；A23供S08/S01背景
- T-DESIGN=A11，S16–18/S24；T-BIND=A12，S19
- T-GRAPH=A13，S20–24
- T-REPLAY=A14，S25
- T-BPUI=A15，S26–28/S45
- T-OVERVIEW=A16，S29；T-WEB=A17，S30
- T-POST=A18/A19/A20，S31–33/S47
- T-SCORE=A21，S34–38/S44；T-NEXT=A22，S39–40
- T-BRAND=A02/A25，S48

先把Game1选角、赛后数据、两半比分和G2记录连续录完，再恢复快照拍Designer。这样不丢暂存角色记录。若重录需要导入Game，先在G1上半经实际选择器或选择服务重新记录四Sur/蜘蛛，再推进；不修改业务代码补数据。

## 逐项素材需求

### 1. 可直接从软件或文档仓库提取

#### A01 · iMeiden — Destination 原曲

- **镜头**：支持性资源，详见依赖素材；**类型 / 状态**：音频 / `existing`。
- **页面 / 窗口**：无。
- **初始状态 / 数据**：不改原文件。
- **操作步骤**：1) 后续截取69.90–140.50秒，1倍速连续使用，最后0.8秒渐隐。
- **录制建议**：44.1kHz双声道320kbps；帧率不适用；原始素材建议279.591474秒（不限制完整动作长度）。
- **鼠标**：不适用。
- **独立窗口 / 透明 / 后期条件**：保留原始MP3；后续剪辑内部可解码48kHz PCM，不变速贴网格。。
- **获取方式与可行性**：直接引用当前工作区文件。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../iMeiden - Destination.mp3](../iMeiden%20-%20Destination.mp3)
- **依赖素材**：无。
- **需要用户提供**：否 / 可选。已在本地；本阶段未核实音乐商业发布许可，发布前由项目方确认使用范围。
- **备注**：SHA256 a3156d124356c36636d5a599c5e9daf0bbdfd20167034bbc790e0d73b1006ca1

#### A02 · 产品实际图标

- **镜头**：S48；**类型 / 状态**：透明PNG / `existing`。
- **页面 / 窗口**：品牌尾板。
- **初始状态 / 数据**：使用实际图标，不重绘。
- **操作步骤**：1) 从icon.png引用，核实alpha与边缘。
- **录制建议**：原像素，按实际尺寸评估；帧率不适用；静态/数据项，原始时长不适用。
- **鼠标**：无。
- **独立窗口 / 透明 / 后期条件**：保留alpha，不把小favicon放满4K。。
- **获取方式与可行性**：源码资源提取。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/icon.png](../../neo-bpsys-wpf/icon.png)
- **依赖素材**：无。
- **需要用户提供**：否 / 可选。无需用户采集。

#### A03 · 角色、地图、天赋、背景与字体资源

- **镜头**：S04、S05、S07、S12、S13、S15、S25、S27、S28、S29、S33、S40、S41、S42、S43、S46、S47；**类型 / 状态**：透明图片 / 背景 / 字体 / `existing`。
- **页面 / 窗口**：软件资源。
- **初始状态 / 数据**：保留文件本色、透明度。
- **操作步骤**：1) 提取主阵容四Sur、蜘蛛、永眠镇/红教堂、闪现和对应天赋；2) 背景用于真实前台运行，不拼成虚构软件界面。
- **录制建议**：原始尺寸；贴图不宣称原生4K；帧率不适用；静态/数据项，原始时长不适用。
- **鼠标**：无。
- **独立窗口 / 透明 / 后期条件**：透明PNG的查看器白底不烘焙进素材；字体保留来源。。
- **获取方式与可行性**：直接引用资源目录。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/surBig/前锋.png](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/surBig/前锋.png)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/surBig/击球手.png](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/surBig/击球手.png)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/surBig/调香师.png](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/surBig/调香师.png)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/surBig/魔术师.png](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/surBig/魔术师.png)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/map/EversleepingTown.png](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/map/EversleepingTown.png)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/map/TheRedChurch.png](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/map/TheRedChurch.png)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/trait/white/Blink.png](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/trait/white/Blink.png)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/bpui/](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/bpui/)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Assets/Fonts/](../../neo-bpsys-wpf/neo-bpsys-wpf/Assets/Fonts/)
- **依赖素材**：无。
- **需要用户提供**：否 / 可选。资源已有；猎人和天赋具体文件按实际资源映射提取。
- **备注**：快闪优先裁真实输出，资源只做运行依赖。

#### A04 · 文档截图和GIF构图参考

- **镜头**：S04、S05、S09、S16、S17、S18、S19、S20、S21、S22、S23、S34、S38；**类型 / 状态**：静态截图 / GIF / `existing_reference_only`。
- **页面 / 窗口**：用户文档。
- **初始状态 / 数据**：非正式4K素材。
- **操作步骤**：1) 参考Designer全窗、节点图、属性及地图呼吸；2) GIF抽样了解运动与拖动；正式片重录当前软件。
- **录制建议**：按原尺寸，部分是小尺寸局部图；帧率不适用；静态/数据项，原始时长不适用。
- **鼠标**：原图有指针时保留参考。
- **独立窗口 / 透明 / 后期条件**：旧比分局部截图不能当当前标准模式；HomeTeam预览不能当MIST实战。。
- **获取方式与可行性**：读取文档资源。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-docs-next/src/user-guide/advanced/images/V3Designer-Overview.webp](../../neo-bpsys-docs-next/src/user-guide/advanced/images/V3Designer-Overview.webp)；[../../neo-bpsys-docs-next/src/user-guide/advanced/images/V3Designer-AnimationGraph.webp](../../neo-bpsys-docs-next/src/user-guide/advanced/images/V3Designer-AnimationGraph.webp)；[../../neo-bpsys-docs-next/src/user-guide/advanced/images/V3Designer-AdjustControl.gif](../../neo-bpsys-docs-next/src/user-guide/advanced/images/V3Designer-AdjustControl.gif)；[../../neo-bpsys-docs-next/src/user-guide/advanced/images/V3Designer-AdjustZIndex.gif](../../neo-bpsys-docs-next/src/user-guide/advanced/images/V3Designer-AdjustZIndex.gif)；[../../neo-bpsys-docs-next/src/user-guide/images/MapBP-BreathingLight.gif](../../neo-bpsys-docs-next/src/user-guide/images/MapBP-BreathingLight.gif)；[../../neo-bpsys-docs-next/src/user-guide/images/SmartBp-AutoRecognition.webp](../../neo-bpsys-docs-next/src/user-guide/images/SmartBp-AutoRecognition.webp)；[../../neo-bpsys-docs-next/src/user-guide/images/ScoreSystem-ScorePageStandard.webp](../../neo-bpsys-docs-next/src/user-guide/images/ScoreSystem-ScorePageStandard.webp)
- **依赖素材**：无。
- **需要用户提供**：否 / 可选。已有，不要求用户补截图。
- **备注**：已查看代表性静态图与GIF四帧抽样：Map呼吸41帧/2.83秒，画布调整57帧/4.22秒，图层调整63帧/5.01秒。低帧率GIF仅作动作与构图参考。

### 2. 运行软件 / UI Automation / 鼠标模拟采集

#### A07 · 队名与上场名单母带

- **镜头**：S02、S03；**类型 / 状态**：操作录屏 / `capture_pending`。
- **页面 / 窗口**：TeamInfoPage。
- **初始状态 / 数据**：D0；前三人已上场，第四人未上场。
- **操作步骤**：1) 确认雾港MIST队名；2) 点击MIST·汐上场，保持四人顺序；3) 额外录一次选手换序后恢复作备选。
- **录制建议**：优先3840×2160；不足则2560×1440独立窗；60FPS目标；原始素材建议35秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：真实鼠标。
- **独立窗口 / 透明 / 后期条件**：主窗口单独录，不拍通知；留点击前后余量。。
- **获取方式与可行性**：FlaUI UIA3定位文本/按钮，可见操作用实际鼠标；不足用SendInput。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf/Views/Pages/TeamInfoPage.xaml](../../neo-bpsys-wpf/neo-bpsys-wpf/Views/Pages/TeamInfoPage.xaml)；[../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Pages/TeamInfoViewModel.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Pages/TeamInfoViewModel.cs)
- **依赖素材**：A06。
- **需要用户提供**：否 / 可选。可后续模拟鼠标采集。

#### A08 · 地图后台与MapV2前台母带

- **镜头**：S04、S05、S43；**类型 / 状态**：操作录屏 + 原生动画 / `capture_pending`。
- **页面 / 窗口**：MapBpPage / MapV2Window。
- **初始状态 / 数据**：D0→D1-MAP，地图引导步骤，呼吸开启。
- **操作步骤**：1) REEF禁红教堂；2) MIST选永眠镇，第一半REEF监管；3) 同步记录呼吸→选定→停止→队伍/阵营标记；4) 独立前台多留10秒选择态。
- **录制建议**：后台3840×2160；MapV2保持1270:170窗口/1905:255画布原比例，优先录到至少2540×340像素，合入16:9成片；60FPS目标；原始素材建议45秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：后台有，前台无。
- **独立窗口 / 透明 / 后期条件**：MapV2为横向地图条，不能按假栅格铺满16:9；透明区合成真实游戏。。
- **获取方式与可行性**：既有地图页/引导事件；WGC或OBS按窗口记录。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Pages/MapBpPageViewModel.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Pages/MapBpPageViewModel.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedLayouts/MapV2Window.json](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedLayouts/MapV2Window.json)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedBehaviors/MapV2Window.behaviors.json](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedBehaviors/MapV2Window.behaviors.json)
- **依赖素材**：A03、A05、A06。
- **需要用户提供**：否 / 可选。后续由软件采集。

#### A09 · 引导与当前Ban母带

- **镜头**：S06、S07；**类型 / 状态**：后台 + 前台录屏 / `capture_pending`。
- **页面 / 窗口**：GameGuidance / BanSurPage / BpWindow。
- **初始状态 / 数据**：D1-MAP→D1-BAN，G1上半。
- **操作步骤**：1) PickCamp后手动到BanSur[0,1]；2) 祭司/先知，保留高亮、计时、前台图标；3) 停在PickSur[0,1]供SmartBP接续。
- **录制建议**：后台4K；前台按真实窗口等比；60FPS目标；原始素材建议35秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：后台有，前台无。
- **独立窗口 / 透明 / 后期条件**：G1没有HunCurrentBan；不剪出监管Ban假因果。。
- **获取方式与可行性**：既有页面点击；后台初始化可选业务服务，可见点击必须真实。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf/Services/GameGuidanceService.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/GameGuidanceService.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/GameRule.json](../../neo-bpsys-wpf/neo-bpsys-wpf/GameRule.json)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Views/Pages/PickPage.xaml](../../neo-bpsys-wpf/neo-bpsys-wpf/Views/Pages/PickPage.xaml)
- **依赖素材**：A06。
- **需要用户提供**：否 / 可选。无需用户手动采集。

#### A10 · SmartBP真实因果三源母带

- **镜头**：S09、S10、S11、S12、S13、S14、S15、S41、S42、S46；**类型 / 状态**：游戏源 / 后台 / 前台动画 / `capture_pending`。
- **页面 / 窗口**：SmartBpPage / 预览 / PickPage / BpWindow。
- **初始状态 / 数据**：D1-PRE；模块/Paddle/区域就绪；前两Pick为空。
- **操作步骤**：1) 选择游戏窗口或播放A23的无边框窗口；录像输入要在制作记录注明；2) 开启自动应用、同步引导，关闭跟随页面导航；启动识别；3) 播放前锋/击球手真实确认，等OCR和应用；保留全部等待、日志和前台轨；4) 遵循规则完成后续Ban/Pick；天赋与未自动步骤由人工完成，完整母带保留；5) 完整四Sur/蜘蛛后停止计时，录干净输出至少15秒。
- **录制建议**：各源4K60优先；游戏最低1080p60；并行性能后续验证；60FPS目标；原始素材建议150秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：启动时有；自动填入不点击；前台无。
- **独立窗口 / 透明 / 后期条件**：三源同一时码/同步标记。至少一份连续三源总览证明真实因果；高清特写可另录，不能以服务注入冒充OCR成功。前台独立图层。。
- **获取方式与可行性**：真实SmartBP OCR + 已有WGC；正式多源录制另选OBS等；GetCurrentFrame不是成片录像器。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/Recognition/SmartBpAutoRecognitionCoordinator.cs](../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/Recognition/SmartBpAutoRecognitionCoordinator.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/Recognition/SmartBpDetectedOperationApplier.cs](../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/Recognition/SmartBpDetectedOperationApplier.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/Recognition/SmartBpReconciliationService.cs](../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/Recognition/SmartBpReconciliationService.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Services/CharacterSelectionService.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/CharacterSelectionService.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedBehaviors/BpWindow.behaviors.json](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedBehaviors/BpWindow.behaviors.json)
- **依赖素材**：A03、A06、A23。
- **需要用户提供**：否 / 可选。依赖必需的A23游戏来源；此项软件后台和前台由代理采集，无需用户额外录制。
- **备注**：可行性中等，未实机OCR验证；S10–S15拆同一take，允许省等待，不倒置事件。

#### A11 · Designer画布、几何、图层与保存母带

- **镜头**：S16、S17、S18、S24；**类型 / 状态**：操作录屏 / `capture_pending`。
- **页面 / 窗口**：FrontedDesignerWindow / BpWindow。
- **初始状态 / 数据**：P0，激活Promo-B副本。
- **操作步骤**：1) SurPick0 Left0→4、Width141→133，保留中心和邻格；2) 录拖动/缩放与属性更新；图层移动后恢复；3) 主布局最终保存，保留校验与重载等待。
- **录制建议**：3840×2160，建议系统200%或可读比例；60FPS目标；原始素材建议80秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：真实鼠标。
- **独立窗口 / 透明 / 后期条件**：设计器与正式前台分窗；P0占位不伪装实时比赛。。
- **获取方式与可行性**：标准按钮UIA；画布hitbox/手柄/图层用鼠标拖动，字段校准精确值。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf/Views/Windows/FrontedDesignerWindow.xaml](../../neo-bpsys-wpf/neo-bpsys-wpf/Views/Windows/FrontedDesignerWindow.xaml)；[../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Windows/FrontedDesignerWindowViewModel.PropertyEditing.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Windows/FrontedDesignerWindowViewModel.PropertyEditing.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Services/FrontedDesigner/DesignerPreviewSharedDataService.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/FrontedDesigner/DesignerPreviewSharedDataService.cs)
- **依赖素材**：A06。
- **需要用户提供**：否 / 可选。可自动定位/鼠标模拟。

#### A12 · TextBinding实际编辑

- **镜头**：S19；**类型 / 状态**：操作录屏 / `capture_pending`。
- **页面 / 窗口**：SurTeamName / TextBinding / Binding Browser。
- **初始状态 / 数据**：P1，选中SurTeamName。
- **操作步骤**：1) 打开专用TextBinding编辑；2) Sources中浏览选CurrentGame.SurTeam.Name；3) 确认整个弹窗提交，停留HomeTeam；后续实际前台MIST证明绑定。
- **录制建议**：3840×2160；60FPS目标；原始素材建议40秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：真实鼠标。
- **独立窗口 / 透明 / 后期条件**：保留路径原文与真实弹窗，不重绘界面。。
- **获取方式与可行性**：UIA定位TreeView和确认按钮；必须确认专用弹窗，不能只写缓冲。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf/Views/Windows/FrontedBindingBrowserWindow.xaml](../../neo-bpsys-wpf/neo-bpsys-wpf/Views/Windows/FrontedBindingBrowserWindow.xaml)；[../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Windows/FrontedDesignerWindowViewModel.PropertyEditing.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Windows/FrontedDesignerWindowViewModel.PropertyEditing.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedLayouts/BpWindow.json](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedLayouts/BpWindow.json)
- **依赖素材**：A11。
- **需要用户提供**：否 / 可选。可由后续软件采集。

#### A13 · 触发器、节点连线、参数与预览母带

- **镜头**：S20、S21、S22、S23、S24；**类型 / 状态**：录屏 + 原生设计器预览 / `capture_pending`。
- **页面 / 窗口**：BehaviorAnimationEditor / GraphEditor。
- **初始状态 / 数据**：P1，SurPick0现有过渡行为。
- **操作步骤**：1) 保留Selection.CharacterPick，Camp=Sur/PlayerIndex=0与原ExitGraph；2) 用户副本EnterGraph用Start→Reset(Self/Content/All)→Set(ClipInsetLeft=100%)→Animate(100%→0%,500ms,等待)→End；不读Event字段；3) 事前断开Set→Animate，录制真实端口拖线恢复；4) DurationMs改700，运行进入图预览，重置并保存图；接A11主布局保存。
- **录制建议**：3840×2160，节点区按可读程度放大；60FPS目标；原始素材建议150秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：真实鼠标，拖线完整。
- **独立窗口 / 透明 / 后期条件**：现有预览EventPayload为空；不能假装给内置HasNewCharacter条件注入事件。五节点图不依赖此值。。
- **获取方式与可行性**：属性/按钮尝试UIA；节点移动和端口连接用实际鼠标，坐标基于客户区与Zoom。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf/Views/FrontedDesigner/GraphEditor/FrontedNodeGraphEditorView.xaml.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/Views/FrontedDesigner/GraphEditor/FrontedNodeGraphEditorView.xaml.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/FrontedDesigner/GraphEditor/FrontedNodeGraphEditorViewModel.Preview.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/FrontedDesigner/GraphEditor/FrontedNodeGraphEditorViewModel.Preview.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/FrontedDesigner/FrontedBehaviorAnimationEditorViewModel.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/FrontedDesigner/FrontedBehaviorAnimationEditorViewModel.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedBehaviors/BpWindow.behaviors.json](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedBehaviors/BpWindow.behaviors.json)
- **依赖素材**：A11。
- **需要用户提供**：否 / 可选。无需用户手工连线。
- **备注**：是真实布局编辑，不改业务代码；此阶段尚未制作。

#### A15 · 两套BPUI，同一赛事数据

- **镜头**：S26、S27、S28、S45；**类型 / 状态**：布局切换 + 两段前台 / `capture_pending`。
- **页面 / 窗口**：布局包管理 / BpWindow。
- **初始状态 / 数据**：D1-FULL固定；L-A与L-B均可用。
- **操作步骤**：1) 激活builtin，录稳定态15秒；2) 激活Promo-B，等待重载，录同数据稳定态15秒；3) 记录激活按钮；每次核对队伍/角色/地图/比分/停表值一致；4) 记录脸部、队名、比分三个匹配锚点。
- **录制建议**：前台3840×2160，原位16:9；60FPS目标；原始素材建议60秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：列表有，前台无。
- **独立窗口 / 透明 / 后期条件**：包切换会重载，不承诺软件内即时变形；只有两套，不假设仓库已有社区包。。
- **获取方式与可行性**：既有BPUI复制/激活/窗口重载。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedLayouts/](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedLayouts/)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedBehaviors/](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedBehaviors/)；[../../neo-bpsys-wpf/docs/frontend/bpui-package-v3.md](../../neo-bpsys-wpf/docs/frontend/bpui-package-v3.md)
- **依赖素材**：A06、A11、A13、A23。
- **需要用户提供**：否 / 可选。基础版无需社区BPUI。

#### A16 · BP总览干净输出

- **镜头**：S29；**类型 / 状态**：前台录屏 / `capture_pending`。
- **页面 / 窗口**：BpOverviewWindow。
- **初始状态 / 数据**：D1-FULL，同一赛事。
- **操作步骤**：1) 从前台管理打开，记录稳定画面与角色行特写余量。
- **录制建议**：BpOverview保持1132:182原比例，可按2倍像素捕获；在4K画面中等比构图；60FPS目标；原始素材建议20秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：无。
- **独立窗口 / 透明 / 后期条件**：独立窗口，不把窗口种类称为皮肤。。
- **获取方式与可行性**：前台管理窗口开关。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedLayouts/BpOverviewWindow.json](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedLayouts/BpOverviewWindow.json)
- **依赖素材**：A06、A03。
- **需要用户提供**：否 / 可选。可软件采集。

#### A19 · 赛后OCR到回填完整母带

- **镜头**：S32；**类型 / 状态**：操作录屏 / `capture_pending`。
- **页面 / 窗口**：赛后数据页 / SmartBP入口。
- **初始状态 / 数据**：D1-POST；Data点击前为空，Paddle就绪。
- **操作步骤**：1) 捕获A18原始帧，点击赛后识别，等待完成；2) 保留源角色与四行对应；录后对照原图核查Data；3) 失败时换清晰源重试，不能API预填冒充成功。
- **录制建议**：3840×2160；60FPS目标；原始素材建议60秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：点击有，等待/结果静止。
- **独立窗口 / 透明 / 后期条件**：母带完整保留等待；成片仅省等待；样本窗口捕获要如实称样本。。
- **获取方式与可行性**：现有AutoFillGameData；真实WGC捕获游戏/播放器/图片窗口。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/SmartBpService.cs](../../neo-bpsys-wpf/neo-bpsys-wpf.SmartBp.Module/Services/SmartBpService.cs)
- **依赖素材**：A06、A18。
- **需要用户提供**：否 / 可选。已有样本可做备用演示，主版依赖A18。

#### A20 · 赛后数据前台

- **镜头**：S33、S47；**类型 / 状态**：前台窗口录屏 / `capture_pending`。
- **页面 / 窗口**：GameDataWindow。
- **初始状态 / 数据**：D1-POST，A19实际回填完成，比分未结算。
- **操作步骤**：1) 人工显示窗口；完整干净画面与各行多录余量；S33/S47复用同take。
- **录制建议**：3840×2160按实际画布原比例；60FPS目标；原始素材建议30秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：无。
- **独立窗口 / 透明 / 后期条件**：独立窗口与真实透明区；人工比分不称OCR结果。。
- **获取方式与可行性**：窗口开关与真实Data绑定。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedLayouts/GameDataWindow.json](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedLayouts/GameDataWindow.json)；[../../neo-bpsys-wpf/neo-bpsys-wpf.Core/Models/PlayerData.cs](../../neo-bpsys-wpf/neo-bpsys-wpf.Core/Models/PlayerData.cs)
- **依赖素材**：A03、A19。
- **需要用户提供**：否 / 可选。后续软件采集。

### 3. 现有业务服务、DI与插件接口初始化或触发

#### A06 · 统一赛事状态与布局副本

- **镜头**：S02、S03、S04、S06、S09、S25、S26、S36、S37、S39；**类型 / 状态**：团队JSON / 软件导出Game快照 / BPUI / `planned`。
- **页面 / 窗口**：队伍信息 / 比赛管理 / 前台管理。
- **初始状态 / 数据**：DEMO-01与D0–D4；P0–P2独立。
- **操作步骤**：1) 按simulatedMatch导入团队，确认4Sur/1Hun上场；2) 用软件现有保存/导入格式导出D0–D4及D1各阶段；不猜写完整Game JSON；3) 复制builtin为Promo-B；GameId按A23原片统一更新；4) ISharedDataService.NewGame保留进度与地图并克隆比分，不自动换边/推进；但顶部下一局按钮的“是”会先重置再推进，选择“仅重置”则不推进；按所用入口核对，不能重复推进；5) Game导入会清除暂存全局记录，D4应从连续流程生成或核验生效列表。
- **录制建议**：数据文件；帧率不适用；静态/数据项，原始时长不适用。
- **鼠标**：初始化不录制。
- **独立窗口 / 透明 / 后期条件**：策划数据不是产品持久化Schema；保留软件实际导出文件。。
- **获取方式与可行性**：优先UI导入/保存恢复；未来必要时独立演示插件在UI Dispatcher调用现有服务；本阶段不开发。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf/Services/SharedDataService.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/SharedDataService.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Services/CharacterSelectionService.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/CharacterSelectionService.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Services/MatchScoreService.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/MatchScoreService.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf.Core/Models/Member.cs](../../neo-bpsys-wpf/neo-bpsys-wpf.Core/Models/Member.cs)；[../../neo-bpsys-docs-next/src/user-guide/advanced/import-team-from-json.md](../../neo-bpsys-docs-next/src/user-guide/advanced/import-team-from-json.md)
- **依赖素材**：A03、A05。
- **需要用户提供**：否 / 可选。只需A23游戏来源，其余可后续准备。

#### A14 · 保存后正式前台700ms入场

- **镜头**：S25；**类型 / 状态**：前台动画录屏 / `capture_pending`。
- **页面 / 窗口**：真实BpWindow。
- **初始状态 / 数据**：D1-REPLAY与L-B；保存重载已结束。
- **操作步骤**：1) 录前恢复D1但0位为空；2) 用真实选择器或SelectSurvivorAsync(0,前锋,playAnimation:true)产生新选择；3) 录700ms进入、新4/133几何和落定后5秒；4) 不能在同名已提交槽位直接重选来期待动画，先确保从空变为前锋。
- **录制建议**：优先3840×2160，16:9；60FPS目标；原始素材建议25秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：前台无。
- **独立窗口 / 透明 / 后期条件**：正式前台与预览分开存；保留L-B版本标识。。
- **获取方式与可行性**：现有业务服务/插件API适合复现，无演示接口则直接UI；此阶段不写工具。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf/Services/CharacterSelectionService.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/CharacterSelectionService.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf.Core/Abstractions/Services/ICharacterSelectionService.cs](../../neo-bpsys-wpf/neo-bpsys-wpf.Core/Abstractions/Services/ICharacterSelectionService.cs)
- **依赖素材**：A06、A11、A13。
- **需要用户提供**：否 / 可选。由后续软件或既有业务接口完成。

#### A17 · 浏览器真实输出

- **镜头**：S30；**类型 / 状态**：浏览器录屏 / `capture_pending`。
- **页面 / 窗口**：Web Renderer管理页 / 本机render URL。
- **初始状态 / 数据**：D1-FULL；插件启用重启；ASP.NET Core10 x64运行时可用。
- **操作步骤**：1) 启动sidecar、确认健康与目标URL；2) 打开BpWindow实际render URL，确认无unsupported/绑定占位；3) 录一小段浏览器外框与真实内容；不展示LAN或手机同步。
- **录制建议**：3840×2160/60优先；浏览器100%等比；60FPS目标；原始素材建议25秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：无。
- **独立窗口 / 透明 / 后期条件**：浏览器字体略有差异；不能把WPF图贴入浏览器。未通过时整镜换CutSceneWindow并删实验性字幕。。
- **获取方式与可行性**：现有实验插件及真实浏览器；此阶段不启动/配置。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/Built-inPlugins/neo-bpsys-wpf.WebRenderer/WebRendererPlugin.cs](../../neo-bpsys-wpf/Built-inPlugins/neo-bpsys-wpf.WebRenderer/WebRendererPlugin.cs)；[../../neo-bpsys-wpf/Built-inPlugins/neo-bpsys-wpf.WebRenderer/Services/WebRendererSidecarService.cs](../../neo-bpsys-wpf/Built-inPlugins/neo-bpsys-wpf.WebRenderer/Services/WebRendererSidecarService.cs)；[../../neo-bpsys-wpf/docs/plugin/web-renderer-experimental.md](../../neo-bpsys-wpf/docs/plugin/web-renderer-experimental.md)
- **依赖素材**：A06、A03。
- **需要用户提供**：否 / 可选。后续代理处理环境依赖；不是必备主卖点。

#### A21 · ScoreV2跨半场连续母带

- **镜头**：S34、S35、S36、S37、S38、S44；**类型 / 状态**：后台 + 比分前台录屏 / `capture_pending`。
- **页面 / 窗口**：ScorePage / ScoreGlobalWindow / ScoreSurWindow / ScoreHunWindow。
- **初始状态 / 数据**：D1-POST；BO3标准模式，两半Result为null。
- **操作步骤**：1) 优先在A10→A19之后不恢复快照直接连续录Score与Next，再开始Designer采集；若需导入快照，先在G1上半经真实选角服务/选择器重建四Sur及蜘蛛的暂存记录；2) G1上半点3跑得主3客1，记录D2；3) 保持G1上半进度，保存并停引导；点下一局确认“是”推进G1下半，随后手动换边，保留MatchScore；若预先手动选进度，确认框必须选仅重置；4) 初始化约定下半阵容，留第1局下半标签，点击平局得主2客2；5) 记录两半格3/1与2/2、整局5:3、大比分主W1D0客W0D0；6) S34–38/S44拆同一长take，下半整场比赛明确省略。
- **录制建议**：后台4K；ScoreGlobal保持1440:195，Sur/Hun保持480:152，独立录制后在4K画面等比构图；60FPS目标；原始素材建议110秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：后台有，前台无。
- **独立窗口 / 透明 / 后期条件**：主客历史不随Sur/Hun交换；不混半场/Game/Match分；不使用自由模式大比分结算按钮。。
- **获取方式与可行性**：现有ScorePage按钮；IMatchScoreService可准备状态，有鼠标镜用实际UI。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Pages/ScorePageViewModel.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/ViewModels/Pages/ScorePageViewModel.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Services/MatchScoreService.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/MatchScoreService.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf.Core/Models/ScoreSystem/MatchScoreState.cs](../../neo-bpsys-wpf/neo-bpsys-wpf.Core/Models/ScoreSystem/MatchScoreState.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedLayouts/ScoreGlobalWindow.json](../../neo-bpsys-wpf/neo-bpsys-wpf/Resources/FrontedLayouts/ScoreGlobalWindow.json)
- **依赖素材**：A06。
- **需要用户提供**：否 / 可选。可通过软件/既有服务完成。

#### A22 · 下一局全局禁选生效

- **镜头**：S39、S40；**类型 / 状态**：后台 + 前台母带 / `capture_pending`。
- **页面 / 窗口**：比赛管理 / PickPage全局记录 / BpWindow。
- **初始状态 / 数据**：从D3连续接录，G1暂存角色仍在。
- **操作步骤**：1) 从G1下半停引导，下一局确认“是”推进G2上半，再手动换回MIST求生/REEF监管；在地图页重置地图BP，再把已用永眠镇全局禁用，最后启引导；不要重复手动推进；2) 核对规则SurGlobalBan4/HunGlobalBan1；3) 前台Game1行四Sur与蜘蛛生效，新局当前Pick为空，保留Game1比分。
- **录制建议**：3840×2160按原比例；60FPS目标；原始素材建议45秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：后台有，前台无。
- **独立窗口 / 透明 / 后期条件**：优先A21连续接录；导入快照会清理暂存记录，必须检查生效列表。。
- **获取方式与可行性**：现有Guidance/SharedData/Team记录联动；无需新功能。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-wpf/neo-bpsys-wpf/Services/GameGuidanceService.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/GameGuidanceService.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Services/SharedDataService.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/SharedDataService.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf.Core/Models/Team.cs](../../neo-bpsys-wpf/neo-bpsys-wpf.Core/Models/Team.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/Services/CharacterSelectionService.cs](../../neo-bpsys-wpf/neo-bpsys-wpf/Services/CharacterSelectionService.cs)；[../../neo-bpsys-wpf/neo-bpsys-wpf/GameRule.json](../../neo-bpsys-wpf/neo-bpsys-wpf/GameRule.json)
- **依赖素材**：A06、A10、A21。
- **需要用户提供**：否 / 可选。后续代理通过软件完成。

### 4. 真实游戏录像或游戏环境

#### A18 · 真实结算页与仓库备用样本

- **镜头**：S31、S32；**类型 / 状态**：游戏录像片段 / 备用截图 / `source_partially_available`。
- **页面 / 窗口**：游戏结算界面。
- **初始状态 / 数据**：主版与A23同场、同阵容。
- **操作步骤**：1) 从A23取5–15秒无遮挡结算表；备用仅可用已存在样本并标明游戏结算样本。
- **录制建议**：最低1920×1080，保留原始fps；60FPS目标；原始素材建议15秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：优先无。
- **独立窗口 / 透明 / 后期条件**：不修改数值/字体后送入OCR；备用不冒充前段同一实战。。
- **获取方式与可行性**：主方案A23提取，备用仓库截图。源码调查结论；未做正式运行采集验证。
- **现有来源**：[../../neo-bpsys-docs-next/src/user-guide/images/SmartBp-MatchStatisticsSample.webp](../../neo-bpsys-docs-next/src/user-guide/images/SmartBp-MatchStatisticsSample.webp)
- **依赖素材**：A23。
- **需要用户提供**：否 / 可选。由A23同场结算页提取，无需额外提供；仓库已有1920×1080备用样本。
- **备注**：备用数据143/252/7/111及猎人0/7/27/1/11写于simulatedMatch；无法从数据表推断三跑。

#### A23 · 同场游戏源：BP、动作、结算

- **镜头**：S01、S08、S09、S10、S14、S15、S27、S28、S30、S31、S33、S47；**类型 / 状态**：游戏录像 / 可访问游戏环境 / `external_needed`。
- **页面 / 窗口**：第五人格自定义赛事/观战环境或原片播放窗口。
- **初始状态 / 数据**：以DEMO-01阵容、永眠镇、三跑为目标；真实GameId待填。
- **操作步骤**：1) 优先一份完整母带：四Sur前锋/击球手/调香师/魔术师对蜘蛛的BP确认、永眠镇、10–20秒游戏动作、三跑结算与数据表稳定10秒；2) 如开放已登录游戏环境，后续由代理采集；用户只处理账号/组局等必要环节；3) 已有录像若阵容不同，录前统一改整套fixture与OCR/比分/全局记录，不要求用户为了1秒镜头重打一局。
- **录制建议**：最低1080p60，优先1440p或4K60，原始编码；60FPS目标；原始素材建议900秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：动作/结算优先无，BP原始指针可保留。
- **独立窗口 / 透明 / 后期条件**：不加水印字幕或覆盖识别区的BPUI；保留原声同步；不后期篡改角色/队名/分数。。
- **获取方式与可行性**：用户原片，或后续可访问游戏环境；本阶段未采集。源码调查结论；未做正式运行采集验证。
- **现有来源**：尚无现成文件；按上述方式在后续阶段获取/制作。
- **依赖素材**：无。
- **需要用户提供**：是，主方案需要。主方案唯一硬性外部内容依赖；一次母带或环境即可，软件录屏无需用户手采。
- **备注**：没有有效BP源就不能证明SmartBP因果；备用须改成标明样本/手动选择演示，禁止伪造自动识别。

### 5. 用户可选提供的社区BPUI、历史赛事录像

#### A24 · 可选社区BPUI

- **镜头**：S29；**类型 / 状态**：社区.bpui及资源 / `optional_external`。
- **页面 / 窗口**：社区包实际前台。
- **初始状态 / 数据**：同一D1-FULL，依赖满足。
- **操作步骤**：1) 可选提供1–2套当前可导入的.bpui与作者署名要求；成功运行后替换S29，片长不变。
- **录制建议**：4K60捕获，包内贴图保留原尺寸；60FPS目标；原始素材建议30秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：前台无。
- **独立窗口 / 透明 / 后期条件**：缺插件占位不当成品；不承诺旧包全部兼容。。
- **获取方式与可行性**：用户文件或可访问链接；后续通过既有包管理导入。源码调查结论；未做正式运行采集验证。
- **现有来源**：尚无现成文件；按上述方式在后续阶段获取/制作。
- **依赖素材**：A06。
- **需要用户提供**：否 / 可选。可选；基础版使用BpOverviewWindow，不必额外收集。

#### A26 · 可选历史赛事原片

- **镜头**：S01；**类型 / 状态**：真实赛事录像 / `optional_external`。
- **页面 / 窗口**：历史比赛。
- **初始状态 / 数据**：已知赛事、时间码、使用范围。
- **操作步骤**：1) 可选提供10–20秒干净游戏动作，只替换S01，避开冲突队名/比分；不用于主SmartBP因果链。
- **录制建议**：保留原分辨率fps，最低1080p优先60；60FPS目标；原始素材建议20秒（不限制完整动作长度）；另留前3秒/后5秒。
- **鼠标**：无。
- **独立窗口 / 透明 / 后期条件**：不改队名混充同场比赛；强水印/已有叠加BPUI则不采用。。
- **获取方式与可行性**：用户原片或授权访问文件。源码调查结论；未做正式运行采集验证。
- **现有来源**：尚无现成文件；按上述方式在后续阶段获取/制作。
- **依赖素材**：无。
- **需要用户提供**：否 / 可选。可选，基础版用A23同场动作。

### 6. 后续由Remotion生成

#### A05 · MIST / REEF 演示字标

- **镜头**：S02、S05；**类型 / 状态**：透明PNG两枚 / `planned`。
- **页面 / 窗口**：队伍信息Logo。
- **初始状态 / 数据**：虚构演示队，非真实战队。
- **操作步骤**：1) 后续用Remotion图形导出简单M/R字标，1024方形透明底；2) 导入软件，由实际前台显示；纸白/墨黑两色。
- **录制建议**：1024×1024；帧率不适用；静态/数据项，原始时长不适用。
- **鼠标**：无。
- **独立窗口 / 透明 / 后期条件**：保留alpha，不替换产品图标。。
- **获取方式与可行性**：后续Remotion生成，再通过既有队伍Logo导入。源码调查结论；未做正式运行采集验证。
- **现有来源**：尚无现成文件；按上述方式在后续阶段获取/制作。
- **依赖素材**：无。
- **需要用户提供**：否 / 可选。后续代理完成，无需用户设计Logo。
- **备注**：本阶段只定义需求。

#### A25 · 必要标题、品牌尾板与剪辑相机

- **镜头**：S02、S09、S16、S30、S48；**类型 / 状态**：Remotion平面排版 / 裁切 / `planned`。
- **页面 / 窗口**：后续视频合成。
- **初始状态 / 数据**：实际图标、字体、产品画面色。
- **操作步骤**：1) 只生成演示赛事、SmartBP、Designer v3、Web Renderer · 实验性及品牌尾板文字；备用样本镜才加游戏结算样本；2) 4K安全区横约280、纵200；标题180–240px，用途70–90px，1080p审片核读；3) 相机只做必要裁切/缩放/锚点对齐，不重造产品UI或原生动画。
- **录制建议**：3840×2160；60FPS目标；原始素材建议2.1秒（不限制完整动作长度）。
- **鼠标**：无。
- **独立窗口 / 透明 / 后期条件**：后续以frame驱动；尾板2.1秒，主标签不长期常驻；无额外粒子/科技背景。。
- **获取方式与可行性**：下一阶段Remotion；此阶段仅需求。源码调查结论；未做正式运行采集验证。
- **现有来源**：尚无现成文件；按上述方式在后续阶段获取/制作。
- **依赖素材**：A02。
- **需要用户提供**：否 / 可选。无需用户设计或录制。
- **备注**：未初始化Remotion项目或生成素材。


## 自动化采集可行性研究

这里只做源码与公开接口调查。没有安装FlaUI/OBS插件、没有连接OBS、没有新建驱动器、没有操作真实产品窗口。

| 方法 | 服务哪些镜头/素材 | 依据 | 局限与下一阶段验证 |
| --- | --- | --- | --- |
| [FlaUI / UIA3](https://github.com/FlaUI/FlaUI/blob/main/README.md) | 标准文本框、ComboBox、Button、TreeView、Toggle和窗口定位；A07/A09/A12/A21 | 标准XAML控件与x:Name目标存在，未在运行进程检查UIA树；x:Name不能单独保证外部AutomationId稳定。 | 当前抽查画布/图表代码未见语义化拖拽/连线AutomationPeer，不能承诺全UIA；虚拟化/模板控件要实际定位。 |
| [Win32 SendInput / 鼠标模拟](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-sendinput) | 真实可见点击、画布拖动、8向resize、图层拖放、节点端口连线；A11/A13 | 节点代码使用鼠标捕获、拖动和客户区坐标；适合固定DPI/窗口大小后执行。 | 前台窗口与焦点必须正确；坐标由UIA边框/客户区和Zoom换算。UIPI限制跨更高完整性级别输入，不能以管理员产品窗配普通驱动。 |
| 现有DI/业务服务/独立演示插件 | 准备固定状态、可重复触发角色/比分/窗口输出；A06/A14/A21/A22 | 真实服务与ExamplePlugin注册入口已读；UI Dispatcher、选择服务动画队列、MatchScore历史应保留。 | 没有现成通用远程演示API；若下一阶段确需插件，是单独实现工作。不能替代A10/A19的真实OCR证明；插件通常安装后重启。 |
| ProductTour与教程沙盒 | 复用稳定目标名称/Tag、页面ready判断、signal和BringIntoView的知识；可用于后续定位研究 | 当前默认注册NoOpGameTutorialSandboxService；没有初始化真实比赛的宿主实现。 | 不能把ProductTour当演示状态工厂或录屏工具；教程overlay会遮画面，正式take关闭。 |
| [OBS WebSocket](https://raw.githubusercontent.com/obsproject/obs-websocket/master/docs/generated/protocol.md) | 录制启停、场景/源配置、获取录制状态；录像环节而非产品业务操作 | 官方协议存在StartRecord/StopRecord/GetRecordStatus等请求；后续先查询可用请求与录制配置。 | 不控制WPF业务；普通OBS输出是合成流，不能默认各源独立4K或保留alpha。多源方案与性能需下一阶段验证。 |
| [Windows Graphics Capture / 既有WindowCaptureService](https://learn.microsoft.com/en-us/windows/apps/develop/media-authoring-processing/screen-capture) | 窗口源捕获、SmartBP输入与录屏方案的窗口帧来源；A08/A10/A19 | 当前源码有WGC/BitBlt、帧缓存、预览；官方WGC支持窗口/显示器捕获。 | 现有服务未提供完整4K60编码框架；最小化、尺寸变化、DPI、GPU读回和alpha必须测；不能声称本阶段已取得60fps。 |
| Web Renderer | A17可选浏览器镜；也可在支持的布局中作后续Browser Source备选 | 独立插件/sidecar、ASP.NET Core10 x64、本机render URL、共享比赛状态和过渡桥接存在。 | 实验性；缺Web adapter显示unsupported。字体与WPF可能不同。不能替代WPF旗舰输出或承诺全插件兼容。 |

标准WPF控件通过AutomationPeer体系参与UIA，但自定义交互是否暴露所需Pattern必须检查实际运行树；这不是“有x:Name就能自动拖节点”。见 [微软WPF自定义控件UI Automation说明](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/ui-automation-of-a-wpf-custom-control)。本项目画布InteractionLayer、节点端口与Thumb均已读实现，计划使用UIA定位加真实鼠标动作，不设计新的可访问性层。

OBS WebSocket只负责录制/源/场景控制，不能给WPF填角色；WGC只给帧来源，现有WindowCaptureService没有成片编码器。两者各自的成熟能力不等于本机已能同时三路4K60或带alpha录制。素材方案让镜头先成立，再选择实际可达到规格的采集方式。

### 后续采集最先验证的三个片段

1. A10：真实BP源确认→OCR→选择服务→引导追赶→前台。同次连续证据take必须成立。
2. A13/A14：五节点预览→保存图/布局→真实事件入场。无事件payload的预览不能绕过条件假装成功。
3. A08/A10/A20：窗口实际像素、60fps稳定性、透明边缘与多源同步。失败则调整录制技术或用已有合成背景，不让分镜迁就成一套抽象MG。

这三项是下一阶段的验证顺序，不是本阶段新增的测试工程或采集框架。

## 需要用户提供的最少内容

**必需其一**：一份同场原始游戏母带，或后续可访问的游戏环境。理想原片有完整BP确认、10–20秒干净游戏动作、稳定结算数据页；优先1080p60以上。若已有录像阵容与方案不同，提供原片即可，录前统一调整演示数据；不用先让用户手工录软件后台。

**可选**：1–2套社区BPUI（含作者/署名要求）；一段历史赛事原片。没有这些也能完成基础版。真实队伍Logo、选手定妆照、额外截图、完整教程录屏不是本片必需项。

本阶段完成后停在人工Review，不开始采集、插件开发、Remotion工程或正式渲染。

