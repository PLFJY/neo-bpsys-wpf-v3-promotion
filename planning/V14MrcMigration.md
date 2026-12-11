# V14 MAIN-MRC 制作迁移映射

基准：`V14-MRC-mechanic-01`（归档的审阅稿 `legacy/director-v14-mrc.html` + `director-v14-mrc-timeline.json`）。D01–D30、60fps、5761帧/96.016667秒、摄像/运镜、章节和候选音乐EDL沿用V13定稿。本次只替换MAIN演示队伍与SurPick0角色，不重新策划。

隔离profile：`.capture/environments/MAIN-MRC`、`MAIN-MRC-EN`、`MAIN-MRC-JA`；转场准备用`MAIN-MRC-TRANSITION`。MAIN原Wolves profile及录屏均未删除。队伍文件取邻接dev仓库官方示例`队伍信息导入示例-MRC.json`与原Gr示例；MRC JSON SHA-256 `fcfba0b3c3465bbe7794f068b9fb00de62cf2cec00e2ff47d6c1163fe62e4fe8`。MRC颜色`#3f4581`。出镜顺序MRC_XiaoD / Mechanic、MRC_HuaC / Coordinator、MRC_Nanako / First Officer、MRC_XiaoX / Meteorologist；MRC_Red替补。不是历史赛况声明。

## D01–D30 当前映射

| D镜 | 当前来源/处理 | 语言与现状 |
|---|---|---|
| D01 | `T-STARTUP-11` 3.3–5.3s | Splash与队伍无关，复用 |
| D02 | `T-MRC-TEAM-04-BACKEND` 3.15–5.65s | zh；EN `T-MRC-TEAM-EN-03`；JA `T-MRC-TEAM-JA-01`；三语真实文件框和导入流程 |
| D03 | `T-MRC-TEAM-PU-D03-ZH-02`, `...EN-01`, `T-MRC-TEAM-JA-02` 各含BACKEND/FRONT/COLOR-POPUP | 三语真实PortableColorPicker HWND独立录制；对应色相拖动PTS分别ZH popup 2.5532s / backend 33.3116 / front 31.7115，EN popup 2.4598 / backend 37.5865 / front 36.1679，JA各事件及首帧时钟见ShotList。空阵容MRC前台响应及恢复#FF3F4581已核，WGC无光标。
| D04 | zh复用 `T-MRC-TEAM-04` 两轨四段 | BACKEND四次上场点击PTS 38.2167/41.8427/45.3980/49.1089；FRONT名单变化PTS 36.9815/40.6074/44.1628/47.8737。ShotList逐人配对、各轨按firstVideoFrameHostTicks校准；EN/JA沿用三语完整队伍take。
| D05 | zh复用 `T-MAP-WGC-05`；en `T-MRC-MAP-EN-03`；ja `T-MRC-MAP-JA-01` | 中文抽帧未见Wolves队名/队徽/选手信息；EN/JA为本地化可读地图BP和MRC地图事件，时间码及前后台映射见ShotList。
| D06 | `T-MRC-BP-02/EN-01/JA-04-FRONT` 1.0–3.75s | 三语均使用MRC/Gr BP前台板；地图选择单列D05。
| D07 | `T-MRC-GUIDANCE-01/EN-01/JA-01` BASE+FRONT | 三语对局引导真实操作，局部前台段1.0–2.3s，后台与前台各用独立事件/时钟。
| D08 | 同三语GUIDANCE take | 当前/全局禁用均有本地化真实操作和前台输出，前台候选2.5–4.0s。
| D09 | `T-MRC-BP-02`、`T-MRC-BP-EN-01`、`T-MRC-BP-JA-04` BACKEND+FRONT | 四个检索/提交拆成四段逐事件配对；词表jxs/kj/dafu/qixiangxuejia、Mechanic/Coordinator/First Officer/Meteorologist、kkgsh/kgn/ittoukoukaishi/kishougakusha。JA kkgsh明确选中机械师(機械技師)，前台响应与后台提交按各自首帧时钟同步。
| D10 | 同三语BP FRONT四段 | MRC四个选手槽真实选择反馈；每名角色有独立分段，不只保留连续后台。
| D11 | 同三语BP BACKEND+FRONT候选 | 三语真实确认MRC四求生者与歌剧演员监管者阵容；前台倒计时可用。实际游戏加载/原生对局入场没有录到，列为明确缺口，不标完成。
| D12 | 清晰标注的粗剪卡；HalfImage准备完成 | 不在此任务做浮起；详见机械师资产清单 |
| D13 | 清晰标注的粗剪卡；BigImage准备完成 | 不以平移视频冒充跨越/落版；后续独立动画任务接手 |
| D14 | `T-MRC-TALENT-04`（zh）、`T-MRC-TALENT-EN-02`、`T-MRC-TALENT-JA-01`，各取FRONT 4.8–7.7s，并配BASE | 三语真实MRC机械师、0–0、膝跳+回光；FRONT明确捕获CutSceneWindow。配对零点差zh 1.749ms / en 1.266ms / ja 1.542ms |
| D15 | `T-MRC-SCORE-01` zh；`T-MRC-SCORE-EN-03` / `JA-03` 双轨 | 英/日三次真实Run操作与同步前台输出；MRC 3–1、小比分3–1、系列MRC W0D0 / Gr W1D0；首帧时钟和结果事件PTS见ShotList。
| D16–D18 | 既有`T-SMART-WGC-21/29/32`真实独立比赛录像/OCR | SMART阵容与历史保持独立，不改成MRC |
| D19 | `T-POST-WGC-03` | 原赛后有限识别结果与独立场景不变 |
| D20–D21 | `T-DESIGN-V13-01`及既有真实Designer材料 | 独立编辑会话复用；旧Wolves演示没有混作MAIN前台 |
| D22–D23 | 缺口卡 | Designer字号/重排未有已核真实take |
| D24 | zh复用 `T-ANIMATION-AUTO-19` | 中文真实Delay拖放及端口连线；英/日专门节点操作未录，若正片需本地化实录则补录。
| D25 | zh `T-PACKAGE-ZH-PU03-03`；ja `T-PACKAGE-JA-PU03-04`；en `T-PACKAGE-BUILTIN-09` | 日文管理器有效状态为builtin派生包导出/导入成功、builtin恢复；清理旧“待录”状态。
| D26 | `T-MRC-LAYOUT-TRIO-ZH-01` / `EN-01` / `JA-04` 各MANAGER+FRONT | 同一MAIN-MRC-SCORE状态，真实builtin→IGL→ACS2SP三语双窗同步；旧Wolves trio转legacySources。作者署名是前台预览下方独立后期文字：IGL“制作：安勒个德啊”、ACS2SP“制作：矢量工作室灯泡、林枫”。
| D27 | `PluginEcosystemV13.svg`已改为V14静态末态 | 四用途图标：比赛计时、制作队伍JSON、后台保持游戏运行、自定义3D画面；定稿C方案要求依次出现、缩小归位、横向汇聚；无箭头/中央汇聚块 |
| D28 | `T-MRC-CLASSIC-ZH-02` / `EN-01` / `JA-01` + 对应Score BASE | 三语现代后台与Classic shell均取MRC/Gr 3–1；旧T-SCORE/Classic Wolves源移至legacySources。
| D29 | zh `T-MRC-MAIN-FULL-01-FRONT` 3–9.5s；en `T-MRC-MAIN-FULL-EN-04-FRONT`；ja `T-MRC-MAIN-FULL-JA-02-FRONT` | 三语完整MRC builtin前台，原生1440×810 WGC，业务快照为G2下半、月亮河公园、MRC 3–1、系列W0D0/Gr W1D0 |
| D30 | `BrandEndcardV13.svg`和现有候选音乐EDL | 品牌与落版结构不变 |

三语队伍录制的Backend/Front各有events与cursor侧车，WGC禁用画面指针。操作轨道间使用`firstVideoFrameHostTicks`和事件时钟，不能简单套用相同源PTS。媒体与profile保持Git忽略，不上传/提交。

## 本地输出

- 静音剪辑：`.capture/delivery/neo-bpsys-v3-zh-roughcut-v14-mrc-silent.mp4`
- 候选音乐版：`.capture/delivery/neo-bpsys-v3-zh-roughcut-v14-mrc-with-music.mp4`（原Destination推荐EDL，仍待人工试听）
- 逐镜来源：`.capture/delivery/roughcut-source-report-v14-mrc.json`
- 本轮剪辑由V13粗剪逐镜替换可见受影响内容；重新核验为960×540、60/1fps、5761帧、96.016667秒。D12/13、D26、D28保留说明卡；D22/23仍是原缺口卡。D27使用已更新的静态插件末态图。不是正式母版或Remotion三语成片。

## 未完成项（本轮收尾后）

1. D11实际加载进入游戏原生对局；当前三语只确认歌剧演员监管者与完整阵容并进入倒计时。
2. D22真实字号属性修改和画布文字反馈；本轮UIA无法定位属性行，未保存修改。
3. D23左侧真实图层拖拽重排，并核实画布遮挡变化。
4. D24英日节点本地化操作（如最终剪辑必须展示非中文软件UI）；中文真实Delay拖入/连线已复用。
5. D12/D13机械师转场及D27正式动态编排按已分配的独立任务/正式制作处理；D30尾板最终时长与三语文案待正式后期。

## 2026-12-11 V14 MAIN-MRC 实录收尾

- 本轮新增有效素材均在忽略目录 `captures/validation/`，事件及鼠标采样侧车按每条WGC流保留。所有有效新HWND窗口轨均为`cursorIncluded=false`。录屏使用PromoCapture与Win32 SendInput；没有Computer Use指针或显示器侧栏进入活动素材。
- D03三语popup/后台/透明前台事件时间、每轨`mediaZeroHostTicks`与时间码已写入ShotList。恢复色相值为`#FF3F4581`，队伍为空；前台及popup是独立窗口时钟，按同一拖动事件校准。
- D04中文四次真实上场点击与前台名字逐项配对；D09中/英/日各四个真实检索/提交与前台结果独立切段。日文`kkgsh`实选结果是机械师(機械技師)。
- D15英文/日文分别完成三跑ScoreV2操作与独立前台输出，结果事件是EN backend/front 5.7017/4.5073s、JA 5.8214/4.2500s；Score合同均为MRC/Gr、3–1、系列MRC W0D0 / Gr W1D0。
- D26有效同态三语双窗源及事件映射在A37/ShotList；三套布局选择时间及独立首帧时钟按流存档。旧D26英文/日文Wolves来源不再是活动素材。署名是后期独立文字层，位置在前台预览下方，未改BPUI。
- D28使用隔离classic profile复采三语MRC/Gr壳层，并用三语ScoreV2 backend替换旧Wolves现代后台引用；旧片段只留历史。
- Designer D20/21三语真实父窗口点击、Windows原生开窗、斜向拖拽与缩放完成。代表帧见`captures/validation/T-DESIGN-V14-EN-01-before.jpg`、`...-after.jpg`及JA对应帧；缩放前后尺寸可见变化且均在关闭时放弃更改。D22字号操作连续两次因本地化属性行UIA定位未出现而失败，异常收尾现在先识别未保存弹窗并点击“変更を破棄/放弃修改”，失败take仅诊断不作活动源。D23遮挡排序仍缺有效take。D24仅有中文已验证Delay拖放/连线；EN/JA本轮未补。
- D11三语BP录屏已实际选定四名求生者及歌剧演员并进入倒计时，但没有证明已加载进游戏原生对局；ShotList将其保留为候选，真实入场缺口仍在。
- D12/D13留独立机械师转场专项；D27采用已定C方案后期动效，不采集插件界面。D01–D30三语活动映射已逐镜审阅；共享SMART/历史游戏素材及SVG尾板按其语言独立性/后期属性标注，没有虚列为本轮采集任务。
