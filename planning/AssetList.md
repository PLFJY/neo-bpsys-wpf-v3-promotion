# V13 素材索引与制作缺口

V13 D01–D30为当前唯一活动镜头ID。下表是生产状态摘要；源路径、轨道、实际PTS、事件和光标侧车在[AssetList.json](AssetList.json)的资产证据与[ShotList.json](ShotList.json)逐镜记录。未核实的源时码保持空值。

| D组 | 现有材料 | 状态与补录 |
|---|---|---|
| D01–D03 | T-STARTUP-11、T-TEAM-WGC-08 BASE/FRONT | 启动/导入/色盘有真实候选；配对空阵容色彩反馈需逐轨核帧。 |
| D04 | T-TEAM-WGC-08 BASE/FRONT | 侧车确认四次逐个上场、前台名字依次出现；按实际事件PTS硬切入2.7秒V13镜头，无需重录PU04。 |
| D05–D11 | T-MAP-WGC-05、T-GUIDANCE-WGC-02、T-BP-WGC-07 | 地图、引导、禁用/选角/歌剧演员入场可复用；检索串和前台提交需按真实事件复核。 |
| D12–D14 | T-BP-WGC-07、T-TALENT-05、隔离runtime真实角色PNG | 角色HalfImage/BigImage资源存在；clean plate、CutScene同步前台需补。 |
| D15–D19 | T-SCORE-03、T-SMART-WGC-21/29/32、T-POST-WGC-03 | 可复用。POST仅展示真实已填字段；EN/JA SmartBP是事件回放。 |
| D20–D24 | T-DESIGN-BUILTIN-03、T-DESIGN-V13-01、T-DESIGN-V13-PARENT-08-DESIGNER、T-ANIMATION-AUTO-19 | 新take补到真实Designer窗口与控件拖动；PARENT-08-DESIGNER补无光标稳定态。显示器轨T-DESIGN-V13-PARENT-08及派生裁切含computer-use注入光标，拒收。仍缺干净父窗点击/原生开窗、resize手柄、队名字号及图层重排。Delay连线可复用。 |
| D25–D26 | T-PACKAGE-ZH-PU03-03、T-PACKAGE-BUILTIN-09、T-SCORE-03、T-MAIN-FULL-WGC-01、T-PACKAGE-LAYOUT-TRIO-PU01-03 | D25中文builtin派生包导入/导出已录；D26新增同MAIN-SCORE管理器/前台双轨及三布局同步输出；EN/JA布局输出仍待录。 |
| D27–D30 | 插件真实资料、经典三语shell、MAIN完整前台及品牌层 | 插件按V13做独立图形；经典shell与中文完整前台可复用；最终标题层后期制作。 |

## 补录阻碍

- **PU01 / D26：**已在隔离MAIN-SCORE实录同一MAIN数据下的builtin→IGL→ACS2SP；管理器1080×810与前台1440×810并行WGC窗口轨，mediaZeroHostTicks相差0.46ms，两轨均cursorIncluded=false。D26三个稳定段取PTS 3.0–4.5、8.0–9.5、12.0–13.5s；独立ACS2SP稳定画面另有PU01-01。仅EN/JA布局输出仍缺；本地ACS2SP manifest Author“矢量工作室”与V13署名“矢量工作室灯泡、林枫”不同，文件名为`acs2sp_ui_1.0-矢量工作室灯泡设计、林枫制作.bpui`。真实前台未见V13署名位置；不改名、不合成，留作署名素材缺口。
- **PU02 / D03、D09、D21–D23、D29：**英文/日文可读UI短组尚未录齐。需要按 EN Acrobat、JA罗马音词表和真实UI操作补录，不能把中文UI覆盖外语字幕。既有 SmartBP 与经典shell不重录。
- **PU03 / D25：**已完成。隔离中文管理器录到builtin派生包导出与导入成功；真实WGC窗口不含光标，导入成功条目可见，最后恢复并确认builtin。日文管理器UI与并行前台输出仍未录。
- **PU04 / D04：**已由T-TEAM-WGC-08现有真实事件关闭：BASE上场事件29.670/33.010/36.615/39.644s分别为Wolves_487/Jelly/XMX/DKing，FRONT按各自首帧时钟对应出现名单；四段硬切符合D04的162帧，不纳入52.739s的后续下场。
- **PU05 / D12–D14：**当前本地没有匹配隐藏目标角色的clean plate，也无天赋后台与CutScene前台同步轨。需要临时布局副本隐藏目标层、保持其他MATCH状态不变，再分别WGC录制前后台。
- **PU06 / D20：**T-DESIGN-V13-01与T-DESIGN-V13-PARENT-08-DESIGNER均为无光标真实Designer HWND稳定画面。T-DESIGN-V13-PARENT-08显示器轨及派生裁切含computer-use注入光标，拒绝作为镜头素材；仍缺干净父窗口点击与Windows原生开窗过程。PARENT-02另因整屏Codex桌面/侧栏而拒收。

媒体都留在Git忽略目录。所有多轨素材以自身WGC首帧和事件时钟同步，不能跨文件直接套同一媒体秒。详细的既有取材、状态快照、技术研究和历史素材编号继续保留在下文，作为证据索引。

## 本轮追加核验结论

T-STARTUP-11 Splash实际3.45–4.50秒，N01取3.3–5.3秒；先前黑场不作启动镜头。T-SCORE-03是IGL整幅BP而非builtin长条；FRONT媒体4–5秒可见0–0→3–1，BASE约6–7秒点击三跑。旧侧车无首帧锚点，不能直接拿seconds跨轨对齐。T-MAIN-FULL-WGC-01-FRONT为1440×810，替换旧720×405全貌候选。两套业务状态已逐项一致；天赋均为该实际take值，不宣称已选择全部预设天赋。

PU03已在 `captures/validation/T-PACKAGE-ZH-PU03-03.mkv` 完成：媒体PTS 10.4–11.8s显示builtin派生包导出成功，18.3–21.1s显示导入成功并恢复builtin；两段合计4.2秒，正好覆盖D25时长。该take来自无IGL/ACS2SP示例包的隔离profile，WGC `cursorIncluded=false`，事件时钟记录导入成功18.149s与builtin恢复20.140s。曾有一次旧PromoCapture二进制误带旧工作流标签、另一次停在中文替换确认弹窗；两者不选用。原 `T-BPUI-SWITCH-01` 画面可见用户示例包、不用于D25；`T-BPUI-SWITCH-03`事件为IGL/ACS2SP切换，只留在D26对应真实来源中。所有媒体和包文件留在Git忽略目录。

N30 GameData前台实际只有监管者Gr统计，四求生表为空；后台OCR表有5行不等于前台五人全部填好。镜头明确只给真实回填片段。以上实际尺寸/时钟摘要写入JSON.selectedTrackAudit。

历史英文T-PACKAGE-BUILTIN-01容器未正常封口，完整解码提示File ended prematurely（末PTS16.767秒），不选它；最终EN管理器选用封口完整、21.500秒且画面干净的T09。T07虽可解码但含桌面/通知，仅作语言核验参考。

智慧BP追加可见性核验：T21 BACKEND约82.5秒是SmartBP设置页，自动应用已开、当前步骤为分配角色；没有可见的角色选择表。N24/N25用前台禁用/选角结果证明已应用，不后期补造后台角色值。源179.910与234.937秒业务快照均有四求生Ban、梦之女巫，第二监管Ban为空；不沿用旧稿亡灵/博士别名已成功的假定。
