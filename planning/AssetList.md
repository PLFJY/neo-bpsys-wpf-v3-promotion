# V13 素材索引与制作缺口

V13 D01–D30为当前唯一活动镜头ID。下表是生产状态摘要；源路径、轨道、实际PTS、事件和光标侧车在[AssetList.json](AssetList.json)的资产证据与[ShotList.json](ShotList.json)逐镜记录。未核实的源时码保持空值。

| D组 | 现有材料 | 状态与补录 |
|---|---|---|
| D01–D03 | T-STARTUP-11、T-TEAM-WGC-08 BASE/FRONT | 启动/导入/色盘有真实候选；配对空阵容色彩反馈需逐轨核帧。 |
| D04 | T-TEAM-WGC-08 | 现有仅换人/下场；补真实四人逐个上场。 |
| D05–D11 | T-MAP-WGC-05、T-GUIDANCE-WGC-02、T-BP-WGC-07 | 地图、引导、禁用/选角/歌剧演员入场可复用；检索串和前台提交需按真实事件复核。 |
| D12–D14 | T-BP-WGC-07、T-TALENT-05、隔离runtime真实角色PNG | 角色HalfImage/BigImage资源存在；clean plate、CutScene同步前台需补。 |
| D15–D19 | T-SCORE-03、T-SMART-WGC-21/29/32、T-POST-WGC-03 | 可复用。POST仅展示真实已填字段；EN/JA SmartBP是事件回放。 |
| D20–D24 | T-DESIGN-BUILTIN-03、T-ANIMATION-AUTO-19 | Designer画布拖动和Delay连线可复用；现有Designer录屏从窗口打开后开始。D20父窗点击/原生开窗、resize手柄、队名字号、图层重排需核对/补录。 |
| D25–D26 | T-PACKAGE-BUILTIN-09、T-BPUI-SWITCH-01/03、T-SCORE-03、T-MAIN-FULL-WGC-01 | 中文导入成功待PU03；ACS2SP同MAIN-SCORE待PU01；builtin/IGL同数据已核。 |
| D27–D30 | 插件真实资料、经典三语shell、MAIN完整前台及品牌层 | 插件按V13做独立图形；经典shell与中文完整前台可复用；最终标题层后期制作。 |

## 补录阻碍

- **PU01 / D26：**本地ACS2SP输出仍为Game1空槽或带烘焙作者字，缺少同一MAIN-SCORE阵容的真实右侧前台。需在隔离MAIN profile激活ACS2SP并独立WGC采8秒。
- **PU02 / D03、D09、D21–D23、D29：**英文/日文可读UI短组尚未录齐。需要按 EN Acrobat、JA罗马音词表和真实UI操作补录，不能把中文UI覆盖外语字幕。既有 SmartBP 与经典shell不重录。
- **PU03 / D25：**中文成功导入片段缺失。现有中文导出/激活可复用；在隔离包管理器导入派生示例并确认成功，约7秒。
- **PU04 / D04：**T-TEAM-WGC-08存在换人和下场，不是四人逐个上场。要真实逐个点选并录制名单/输出。
- **PU05 / D12–D14：**当前本地没有匹配隐藏目标角色的clean plate，也无天赋后台与CutScene前台同步轨。需要临时布局副本隐藏目标层、保持其他MATCH状态不变，再分别WGC录制前后台。
- **PU06 / D20：**T-DESIGN-BUILTIN-03是Designer HWND录屏，记录在开窗之后开始；缺少父窗口点击与Windows原生开窗过程。用真实主程序窗口补录，必要时另录干净的WGC参考轨。

媒体都留在Git忽略目录。所有多轨素材以自身WGC首帧和事件时钟同步，不能跨文件直接套同一媒体秒。详细的既有取材、状态快照、技术研究和历史素材编号继续保留在下文，作为证据索引。

## 本轮追加核验结论

T-STARTUP-11 Splash实际3.45–4.50秒，N01取3.3–5.3秒；先前黑场不作启动镜头。T-SCORE-03是IGL整幅BP而非builtin长条；FRONT媒体4–5秒可见0–0→3–1，BASE约6–7秒点击三跑。旧侧车无首帧锚点，不能直接拿seconds跨轨对齐。T-MAIN-FULL-WGC-01-FRONT为1440×810，替换旧720×405全貌候选。两套业务状态已逐项一致；天赋均为该实际take值，不宣称已选择全部预设天赋。

PU03：中文成功导入约7秒有效原片。中文T-BPUI-SWITCH-01已有导出、03已有激活；T-PACKAGE-BUILTIN-09实际全英文，不能冒充中文。只补导入已有builtin派生示例包、确认与成功条目，前后各约1秒；不重录导出或切换。

N30 GameData前台实际只有监管者Gr统计，四求生表为空；后台OCR表有5行不等于前台五人全部填好。镜头明确只给真实回填片段。以上实际尺寸/时钟摘要写入JSON.selectedTrackAudit。

历史英文T-PACKAGE-BUILTIN-01容器未正常封口，完整解码提示File ended prematurely（末PTS16.767秒），不选它；最终EN管理器选用封口完整、21.500秒且画面干净的T09。T07虽可解码但含桌面/通知，仅作语言核验参考。

智慧BP追加可见性核验：T21 BACKEND约82.5秒是SmartBP设置页，自动应用已开、当前步骤为分配角色；没有可见的角色选择表。N24/N25用前台禁用/选角结果证明已应用，不后期补造后台角色值。源179.910与234.937秒业务快照均有四求生Ban、梦之女巫，第二监管Ban为空；不沿用旧稿亡灵/博士别名已成功的假定。
