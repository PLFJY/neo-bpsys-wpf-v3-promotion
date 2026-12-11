# V14 MAIN-MRC 制作迁移映射

基准：`V14-MRC-mechanic-01`（归档的审阅稿 `legacy/director-v14-mrc.html` + `director-v14-mrc-timeline.json`）。D01–D30、60fps、5761帧/96.016667秒、摄像/运镜、章节和候选音乐EDL沿用V13定稿。本次只替换MAIN演示队伍与SurPick0角色，不重新策划。

隔离profile：`.capture/environments/MAIN-MRC`、`MAIN-MRC-EN`、`MAIN-MRC-JA`；转场准备用`MAIN-MRC-TRANSITION`。MAIN原Wolves profile及录屏均未删除。队伍文件取邻接dev仓库官方示例`队伍信息导入示例-MRC.json`与原Gr示例；MRC JSON SHA-256 `fcfba0b3c3465bbe7794f068b9fb00de62cf2cec00e2ff47d6c1163fe62e4fe8`。MRC颜色`#3f4581`。出镜顺序MRC_XiaoD / Mechanic、MRC_HuaC / Coordinator、MRC_Nanako / First Officer、MRC_XiaoX / Meteorologist；MRC_Red替补。不是历史赛况声明。

## D01–D30 当前映射

| D镜 | 当前来源/处理 | 语言与现状 |
|---|---|---|
| D01 | `T-STARTUP-11` 3.3–5.3s | Splash与队伍无关，复用 |
| D02 | `T-MRC-TEAM-04-BACKEND` 3.15–5.65s | zh；EN `T-MRC-TEAM-EN-03`；JA `T-MRC-TEAM-JA-01`；三语真实文件框和导入流程 |
| D03 | `T-MRC-TEAM-04-BACKEND` 30.9–33.1s | 三语均真实拖动PortableColorPicker并把颜色恢复为`#FF3F4581`；变化由业务侧车确认；popup是独立WPF HWND，未单独录像，主画面只看到色块反馈 |
| D04 | zh `T-MRC-TEAM-04-FRONT`四段：36.8–37.475、40.45–41.125、44.0–44.675、47.7–48.375s | EN/JA完整T-TEAM均完成；四个真实成员上场事件，2.7s合计硬切；field events在BASE日志可核 |
| D05 | `T-MAP-WGC-05` | 地图画面不受阵容影响，复用 |
| D06 | `T-MRC-BP-02-FRONT` 1.0–3.75s | 中文MRC主BP底板；地图仍单独走D05 |
| D07 | `T-MRC-GUIDANCE-01-FRONT` 1.0–2.3s | zh真实引导；EN/JA待补 |
| D08 | 同take 2.5–4.0s | zh当前/全局禁用流程；EN/JA待补 |
| D09 | `T-MRC-BP-02-BACKEND` 33.5–36.55s | zh真实拼音搜索/选择；EN/JA待补。词表：jxs/kj/dafu/qixiangxuejia；kkgsh/kgn/ittoukoukaishi/kishougakusha；Mechanic/Coordinator/First Officer/Meteorologist |
| D10 | `T-MRC-BP-02-FRONT` 45.4–47.7667s | zh待选槽真实画面；EN/JA待补 |
| D11 | 同take 52.2–54.1833s | zh歌剧演员原生选择；剪辑继续用审定X−135/Y−82/×0.76；EN/JA待补 |
| D12 | 清晰标注的粗剪卡；HalfImage准备完成 | 不在此任务做浮起；详见机械师资产清单 |
| D13 | 清晰标注的粗剪卡；BigImage准备完成 | 不以平移视频冒充跨越/落版；后续独立动画任务接手 |
| D14 | `T-MRC-TALENT-04`（zh）、`T-MRC-TALENT-EN-02`、`T-MRC-TALENT-JA-01`，各取FRONT 4.8–7.7s，并配BASE | 三语真实MRC机械师、0–0、膝跳+回光；FRONT明确捕获CutSceneWindow。配对零点差zh 1.749ms / en 1.266ms / ja 1.542ms |
| D15 | `T-MRC-SCORE-01-FRONT` 7.8–13.4s | zh 3–1真实ScoreV2；EN/JA本镜专用ScoreV2操作仍待补 |
| D16–D18 | 既有`T-SMART-WGC-21/29/32`真实独立比赛录像/OCR | SMART阵容与历史保持独立，不改成MRC |
| D19 | `T-POST-WGC-03` | 原赛后有限识别结果与独立场景不变 |
| D20–D21 | `T-DESIGN-V13-01`及既有真实Designer材料 | 独立编辑会话复用；旧Wolves演示没有混作MAIN前台 |
| D22–D23 | 缺口卡 | Designer字号/重排未有已核真实take |
| D24 | `T-ANIMATION-AUTO-19` | Delay节点真实编辑，复用 |
| D25 | `T-PACKAGE-ZH-PU03-03`、`T-PACKAGE-JA-PU03-04`、`T-PACKAGE-BUILTIN-09` | 管理器操作复用builtin派生包；不显示社区BPUI、不伪造实时MAIN前台 |
| D26 | 清楚标注的缺口卡 | 原zh/en/ja三套布局trio可见Wolves旧MAIN，旧资产保留历史；待同一MAIN-MRC-SCORE三语双窗同步录制 |
| D27 | `PluginEcosystemV13.svg`已改为V14静态末态 | 四用途图标：比赛计时、制作队伍JSON、后台保持游戏运行、自定义3D画面；定稿C方案要求依次出现、缩小归位、横向汇聚；无箭头/中央汇聚块 |
| D28 | 清楚标注的缺口卡 | Classic shell三语take保留；旧`T-SCORE-03`后台带Wolves而新版不复用该段 |
| D29 | zh `T-MRC-MAIN-FULL-01-FRONT` 3–9.5s；en `T-MRC-MAIN-FULL-EN-04-FRONT`；ja `T-MRC-MAIN-FULL-JA-02-FRONT` | 三语完整MRC builtin前台，原生1440×810 WGC，业务快照为G2下半、月亮河公园、MRC 3–1、系列W0D0/Gr W1D0 |
| D30 | `BrandEndcardV13.svg`和现有候选音乐EDL | 品牌与落版结构不变 |

三语队伍录制的Backend/Front各有events与cursor侧车，WGC禁用画面指针。操作轨道间使用`firstVideoFrameHostTicks`和事件时钟，不能简单套用相同源PTS。媒体与profile保持Git忽略，不上传/提交。

## 本地输出

- 静音剪辑：`.capture/delivery/neo-bpsys-v3-zh-roughcut-v14-mrc-silent.mp4`
- 候选音乐版：`.capture/delivery/neo-bpsys-v3-zh-roughcut-v14-mrc-with-music.mp4`（原Destination推荐EDL，仍待人工试听）
- 逐镜来源：`.capture/delivery/roughcut-source-report-v14-mrc.json`
- 本轮剪辑由V13粗剪逐镜替换可见受影响内容；重新核验为960×540、60/1fps、5761帧、96.016667秒。D12/13、D26、D28保留说明卡；D22/23仍是原缺口卡。D27使用已更新的静态插件末态图。不是正式母版或Remotion三语成片。

## 未完成项

1. D03单独录取PortableColorPicker popup HWND，让色相拖动过程完整入画。
2. D07–D11英日MRC同状态的真实后台/前台短组、D15英日专用ScoreV2交互。
3. D26同一MRC-SCORE状态下三种布局的管理器/前台同步WGC与作者签名后期层；不使用Wolves旧前台。
4. D28确认不含旧队数据的Classic真实构图或隔离复录。
5. D22/23真实Designer字号/图层顺序；设计器仍为独立会话，保持V13要求。
6. D12/13最终浮起/跨越/落版由独立动画任务实现；音乐试听仍需用户确认。
