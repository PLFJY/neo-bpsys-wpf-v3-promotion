# V14 MAIN-MRC 素材索引与制作缺口

V14 `V14-MRC-mechanic-01`是V13导演设计的数据/素材迁移，不重排镜头；D01–D30、5761帧、镜头时长、Windows Motion、音乐EDL均沿用已定稿版本。原Wolves素材继续作为历史资产保存，仅不进入新版MAIN-MRC成片。完整逐镜映射见[V14MrcMigration.md](V14MrcMigration.md)与[ShotList.json](ShotList.json)。

| D组 | MAIN-MRC 状态 | 三语/粗剪处理 |
|---|---|---|
| D01 | Splash不依赖名单 | 复用T-STARTUP-11 |
| D02–D04 | MRC/Gr JSON、独立色盘popup、四人上场 | D02复用三语team take；D03三语`T-MRC-TEAM-PU-D03-*`新增popup HWND+后台+透明前台；D04中文四个点击/名单变化逐段配对。
| D05–D06 | 地图界面与MRC BP板 | 中文复用无可见Wolves标识的`T-MAP-WGC-05`；EN/JA分别用`T-MRC-MAP-EN-03`/`JA-01`；三语BP板用`T-MRC-BP-02/EN-01/JA-04`。
| D07–D11 | 引导、当前/全局禁用、检索与选角 | EN/JA已补GUIDANCE与BP双轨；三语四次检索/提交均有对应前台分段。D11确认歌剧演员与阵容倒计时，但实际游戏加载/原生入场仍缺。
| D12–D13 | 真实机械师资产与clean plate已备 | 最终转场留独立任务；绝不复用Acrobat小样 |
| D14 | MRC机械师真实天赋与CutScene已补 | zh `T-MRC-TALENT-04`；en `T-MRC-TALENT-EN-02`；ja `T-MRC-TALENT-JA-01`，双轨HostTicks已记录 |
| D15 | 三跑MRC ScoreV2 | zh复用`T-MRC-SCORE-01`；EN/JA使用`T-MRC-SCORE-EN-03`/`JA-03`后台+前台。均核对小比分3–1、系列MRC W0D0 / Gr W1D0。
| D16–D19 | 独立SMART/POST场景 | 复用与MAIN分离的真实内容；不改比赛历史 |
| D20–D24 | 独立Designer会话 | D20/21三语已录真实父窗点击/原生开窗/斜向拖拽与缩放；D22字号属性未取得可用UIA行、D23图层遮挡排序仍缺；D24中文`T-ANIMATION-AUTO-19`可复用，EN/JA局部化操作未录。
| D25 | 包管理导出/导入 | 复用V13验证素材；builtin派生包，不包含用户BPUI |
| D26 | 三语相同MRC-SCORE双窗trio | `T-MRC-LAYOUT-TRIO-ZH-01`/`EN-01`/`JA-04`，管理器和透明前台WGC按事件校准；旧Wolves trio仅在legacy。指定作者信息为前台预览下方独立后期文字层。
| D27 | V14插件图形 | 四用途图形逐项出现、缩小归位、横向汇聚；无箭头/中央块 |
| D28 | 三语MRC Classic shell | `T-MRC-CLASSIC-ZH-02`/`EN-01`/`JA-01`与ScoreV2 MRC后台；旧Wolves现代/经典片段已移历史。
| D29 | MRC完整前台 | zh `T-MRC-MAIN-FULL-01`；en `...FULL-EN-04`；ja `...FULL-JA-02` |
| D30 | 品牌尾板 | 复用V13品牌SVG与现有EDL |

## V13 历史补录记录（仅作追溯，保留原证据）

以下内容记录旧Wolves方案阶段的取材和阻碍；新方案当前缺口以上表和V14映射为准。

## 历史补录阻碍（V13）

- **PU01 / D26：**zh/en/ja的管理器1080×810与前台1440×810分别双轨WGC采集，同MAIN-SCORE数据、三布局有序切换；zh首帧HostTicks差0.46ms，en差0.16ms，ja差2.08ms，全部capture.cursorIncluded=false。时间码见JSON。ja-JP的UI设置标注日文准确性不保证，用户包名/说明保留源语言。V13要求署名“矢量工作室灯泡、林枫”；ACS2SP manifest Author为“矢量工作室”，文件名为`acs2sp_ui_1.0-矢量工作室灯泡设计、林枫制作.bpui`，真实前台未显示V13署名位置。不改名、不合成覆盖。
- **PU02 / D09、D21–D23、D29：**D03中/英/日同状态主题色双窗、D25日文包管理及D26 en/ja双窗三布局源已录，其余英日真实可读UI短组仍未录齐。D09需具体名字检索与真实提交，D21–D23需Designer字号/图层/resize实操，D29需EN/JA同MAIN-SCORE前台；不能拿中文UI覆盖外语字幕。既有SmartBP与经典shell不重录。
- **PU03 / D25：**中文与日文局部均已完成。`T-PACKAGE-ZH-PU03-03` 与 `T-PACKAGE-JA-PU03-04` 使用隔离配置和 builtin 派生包完成导出/导入，WGC窗口均不含光标，最后恢复并确认builtin。JA菜单/包管理页为日文，更新记录、部分说明与用户包内容保留源语言；未录并行前台。
- **PU04 / D04：**已由T-TEAM-WGC-08现有真实事件关闭：BASE上场事件29.670/33.010/36.615/39.644s分别为Wolves_487/Jelly/XMX/DKing，FRONT按各自首帧时钟对应出现名单；四段硬切符合D04的162帧，不纳入52.739s的后续下场。
- **PU05 / D12–D14：**当前本地没有匹配隐藏目标角色的clean plate，也无天赋后台与CutScene前台同步轨。需要临时布局副本隐藏目标层、保持其他MATCH状态不变，再分别WGC录制前后台。
- **PU06 / D20：**T-DESIGN-V13-01与T-DESIGN-V13-PARENT-08-DESIGNER均为无光标真实Designer HWND稳定画面。T-DESIGN-V13-PARENT-08显示器轨及派生裁切含computer-use注入光标，拒绝作为镜头素材；仍缺干净父窗口点击与Windows原生开窗过程。PARENT-02另因整屏Codex桌面/侧栏而拒收。

媒体都留在Git忽略目录。所有多轨素材以自身WGC首帧和事件时钟同步，不能跨文件直接套同一媒体秒。详细的既有取材、状态快照、技术研究和历史素材编号继续保留在下文，作为证据索引。

## 本轮追加核验结论

T-STARTUP-11 Splash实际3.45–4.50秒，N01取3.3–5.3秒；先前黑场不作启动镜头。T-SCORE-03是IGL整幅BP而非builtin长条；FRONT媒体4–5秒可见0–0→3–1，BASE约6–7秒点击三跑。旧侧车无首帧锚点，不能直接拿seconds跨轨对齐。T-MAIN-FULL-WGC-01-FRONT为1440×810，替换旧720×405全貌候选。两套业务状态已逐项一致；天赋均为该实际take值，不宣称已选择全部预设天赋。

PU03已在 `captures/validation/T-PACKAGE-ZH-PU03-03.mkv` 完成：媒体PTS 10.4–11.8s显示builtin派生包导出成功，18.3–21.1s显示导入成功并恢复builtin；两段合计4.2秒，正好覆盖D25时长。该take来自无IGL/ACS2SP示例包的隔离profile，WGC `cursorIncluded=false`，事件时钟记录导入成功18.149s与builtin恢复20.140s。曾有一次旧PromoCapture二进制误带旧工作流标签、另一次停在中文替换确认弹窗；两者不选用。原 `T-BPUI-SWITCH-01` 画面可见用户示例包、不用于D25；`T-BPUI-SWITCH-03`事件为IGL/ACS2SP切换，只留在D26对应真实来源中。所有媒体和包文件留在Git忽略目录。

PU03日文版本 `captures/validation/T-PACKAGE-JA-PU03-04.mkv`：同样使用 builtin 派生包，在日文软件UI中于10.4–11.8s完成导出提示，18.3–21.1s完成导入成功并恢复builtin；两段合计4.2秒。最终事件日志含 `scenario-complete`，视频为1080×810 FFV1/BGRA、60fps，`capture.cursorIncluded=false`。前3次调试take因日文确认窗标题/上一个未结束导入未收尾而归档，不选作镜头；包管理说明及用户包名称/说明保留来源语言。

N30 GameData前台实际只有监管者Gr统计，四求生表为空；后台OCR表有5行不等于前台五人全部填好。镜头明确只给真实回填片段。以上实际尺寸/时钟摘要写入JSON.selectedTrackAudit。

历史英文T-PACKAGE-BUILTIN-01容器未正常封口，完整解码提示File ended prematurely（末PTS16.767秒），不选它；最终EN管理器选用封口完整、21.500秒且画面干净的T09。T07虽可解码但含桌面/通知，仅作语言核验参考。

智慧BP追加可见性核验：T21 BACKEND约82.5秒是SmartBP设置页，自动应用已开、当前步骤为分配角色；没有可见的角色选择表。N24/N25用前台禁用/选角结果证明已应用，不后期补造后台角色值。源179.910与234.937秒业务快照均有四求生Ban、梦之女巫，第二监管Ban为空；不沿用旧稿亡灵/博士别名已成功的假定。

## V14 补录收尾与事件映射（2026-12-11）

| 镜头 | 活动素材/时间依据 | 状态与可用范围 |
|---|---|---|
| D03 | 三语各 `BACKEND`、`FRONT`、`COLOR-POPUP`；拖色事件PTS与每流首帧时钟写入 ShotList | 有效；真实popup独立WGC，空名单色彩反馈和恢复均可用，光标排除 |
| D04 | 中文 `T-MRC-TEAM-04` 后台点击38.2167/41.8427/45.3980/49.1089s；前台名单响应36.9815/40.6074/44.1628/47.8737s | 复用有效母带；四人各自成段，按独立HostTicks配对 |
| D09 | `T-MRC-BP-02` / `EN-01` / `JA-04`，四个检索/提交事件与前台反馈拆段 | 有效；JA `kkgsh`确实选中机械师，不误选杂技演员 |
| D15 | EN/JA `T-MRC-SCORE-*` 双轨 | 有效；三个真实Run与同步前台输出，小比分与系列分符合MAIN-MRC-SCORE |
| D20–D21 | `T-DESIGN-V14-{ZH-02,EN-01,JA-01}` 的 `PARENT-OPEN`、`DESIGNER-OPEN`、`D21-DRAG` | 有效；真实SendInput、原生窗口WGC、斜向拖拽和缩放；退出时放弃活动布局改动 |
| D22–D23 | 无有效take | D22字号属性定位失败，未改变/保存字号；D23未录成图层顺序改变和可见遮挡响应 |
| D24 | `T-ANIMATION-AUTO-19` | 中文Delay节点/端口线有效；英日局部化操作未录 |
| D26 | `T-MRC-LAYOUT-TRIO-{ZH-01,EN-01,JA-04}` MANAGER+FRONT | 有效；同一MRC数据下builtin→IGL→ACS2SP，旧Wolves轨仅历史。署名是后期独立文字层 |
| D28 | `T-MRC-CLASSIC-{ZH-02,EN-01,JA-01}` 与同语言ScoreV2后台 | 有效；三语classic与modern后台数据一致为MRC/Gr，3–1；旧Wolves来源移出活动轨 |

全新媒体、截图、事件/光标侧车和profile均位于Git忽略目录。定位失败的D22诊断take不作活动来源。逐镜三语状态、具体片段和`timebaseMediaZeroHostTicks`见`AssetList.json`与`ShotList.json`。
