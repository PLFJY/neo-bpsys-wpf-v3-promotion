# V14 MRC 制作摘要

导演方案 `V14-MRC-mechanic-01`只替换MAIN演示队伍为MRC、SurPick0为机械师；V13镜头、时序、Windows Motion和音乐EDL保持定稿。

- 三语队伍真实导入/主题色/名单素材：`T-MRC-TEAM-04`、`T-MRC-TEAM-EN-03`、`T-MRC-TEAM-JA-01`。
- 中文MAIN-MRC引导、BP、ScoreV2和完整前台：`T-MRC-GUIDANCE-01`、`T-MRC-BP-02`、`T-MRC-SCORE-01`、`T-MRC-MAIN-FULL-01`。EN完整前台为`T-MRC-MAIN-FULL-EN-04`，JA为`T-MRC-MAIN-FULL-JA-02`。
- 新粗剪：`.capture/delivery/neo-bpsys-v3-zh-roughcut-v14-mrc-silent.mp4`与`...-with-music.mp4`，960×540、60fps、5761帧；D12/13/26/28使用有明示说明的缺口卡；D14使用新补的三语CutScene双轨实录，不将未核素材伪装为完成。音乐版沿用原推荐EDL，仍待人工试听。
- D14机械师天赋三语真实CutScene/后台双轨已补。D12/13机械师真实RGBA PNG、同一0–0状态BP/CutScene参考帧与Clean Plate、几何/DPI/hash见[MechanicTransitionAssetsV14.md](MechanicTransitionAssetsV14.md)；不含最终动画。
- V13 Wolves素材、profile与事件保留历史，不删除。SMART/POST仍是独立演示背景。

## V13 导演章节


| 成片时间 | 章节 |
|---|---|
| 0.000–9.400s | 赛事配置 |
| 9.400–22.520s | 地图与角色 BP |
| 22.520–36.000s | 前台呈现 |
| 36.000–52.500s | 智慧 BP / 赛后 |
| 52.500–67.800s | 设计器 |
| 67.800–76.500s | 布局包 |
| 76.500–84.000s | 插件 / 经典 |
| 84.000–96.017s | 结尾 |

## 历史制作记录（V13，保留）



启动Splash、JSON导入、色盘、地图与主BP、引导、禁用/角色选择、天赋、智慧BP中文真实OCR、ScoreV2、赛后有限识别、Designer自由拖动、动画节点、包管理、经典模式、完整前台均有本地真实录屏或素材候选。D03主题色中/英/日双窗候选、D04四次真实上场、D25中文/日文builtin派生包导入成功及D26 ACS2SP同MAIN-SCORE前台已核；D12–D14仍缺真实立绘clean plate/过场输出联动；D22字号、D23图层重排、D26 JA用户包仍显示源语言及V13指定前台署名、D09/D21/D22/D23/D29英日素材，以及D25并行前台输出仍有缺口。素材缺口与补录阻碍逐项保留在 ShotList/AssetList。

## 本地制作结果

中文真实素材粗剪 `.capture/delivery/neo-bpsys-v3-zh-roughcut-v13-with-music.mp4`（960×540/60fps/96.016667s，含现有EDL候选音乐）及静音参考 `.capture/delivery/neo-bpsys-v3-zh-roughcut-v13.mp4`；立绘Alpha转场小样 `.capture/delivery/D12-D13-acrobat-alpha-prototype.mkv`（1920×1080 BGRA/60fps/4s）。粗剪30镜、5张标注缺口卡，D26为真实同步双窗段；均留在Git忽略目录。音乐是否顺畅仍待人工试听，音频/媒体/BPUI/解包素材/采集轨/侧车均不提交。粗剪不是正式成片或三语版本。

## 约束

三语共用时间轴；只有真实本地化的软件UI才计作对应语言素材。SmartBP 英/日为真实业务事件回放，不是英/日 OCR。MAIN BP 0–0与记分后3–1是独立快照；SMART、POST为不同演示上下文。音乐沿用既有EDL，仍需人工听审。
