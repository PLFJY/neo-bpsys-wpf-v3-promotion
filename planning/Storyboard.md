# neo-bpsys v3 制作分镜（V14 MAIN-MRC）

导演基准：`planning/legacy/director-v14-mrc.html` / `V14-MRC-mechanic-01`；视觉与镜头运动继承定稿V13，60fps，`[0,5761)`，30镜。视觉顺序、构图、焦点交接和文字编排按V13执行；只允许真实素材驱动的小幅时序/视觉修正。机器读取版本为[ShotList.json](ShotList.json)。

源时间以实际媒体PTS记录；跨轨按各自WGC首帧时钟及事件校准，不直接比较媒体秒。空timecode表示尚未核定。素材均按原生尺寸进入1920×1080合成；透明前台保留Alpha，光标由匹配侧车映射。

## 赛事配置 · 0.000–9.400s

### D01 启动 · 0.000–2.000s / [0,120)

- 画面/动作：真实Splash→后台稳定；只取Splash与首次显示。
- Motion：I；锚点 `splash`；构图按V13：品牌 / Splash → 居中后台，不展示前台
- 真实来源：`T-STARTUP-11.mkv` 3.3–5.3s
- 三语/素材：selected_existing_candidate；已复核候选

### D02 JSON 导入 · 2.000–4.500s / [120,270)
- 画面/动作：后台斜视；MRC/Gr JSON真实选择与导入，名单未上场。
- Motion：C；保持V13文件框进入与复原构图。
- 三语来源：zh `T-MRC-TEAM-04`；en `T-MRC-TEAM-EN-03`；ja `T-MRC-TEAM-JA-01`。三语均有真实后台/前台WGC和文件框侧轨。

### D03 主题色 · 4.500–6.700s / [270,402)
- 画面/动作：同一空阵容状态真实展开PortableColorPicker，拖动色相后恢复官方MRC色 `#FF3F4581`；三语均由真实SendInput操作，事件核对前后值。
- Motion：D；沿用V13后台与空阵容前台并置。
- 三语来源同D02。色盘是独立WPF popup HWND，完整颜色变化事件已录；当前主视频只呈现后台色块反馈，popup窗口本身未独立采集，列为局部缺口。

### D04 选手管理 · 6.700–9.400s / [402,564)
- 画面/动作：MRC_XiaoD、MRC_HuaC、MRC_Nanako、MRC_XiaoX依序真实上场，MRC_Red保持替补；四段各0.675秒硬切，共2.7秒。
- Motion：J；保持V13双窗与名单逐个出现的节奏。
- 三语来源：D02–D04完整真实take；中文D04前台各取36.8、40.45、44.0、47.7秒附近片段。四个member-on-field事件与最终状态已核。

## 地图与角色 BP · 9.400–22.520s

### D05 地图 BP · 9.400–11.550s / [564,693)

- 画面/动作：后台导航锚点不动；前台为原生1270×170 MapV2，不拉伸。
- Motion：A；锚点 `map-strip`；构图按V13：后台导航锚点不动；前台改为独立地图条
- 真实来源：`T-MAP-WGC-05-BACKEND.mkv` 6.9–8.3s；`T-MAP-WGC-05-FRONT.mkv` 6.2–7.3s
- 三语/素材：selected_existing_candidate；既有地图母带

### D06 地图 → 主 BP · 11.550–14.300s / [693,858)
- 画面/动作：地图至MRC主BP底板衔接，沿用V13缩放/上移与复原。
- 中文真实来源：`T-MRC-BP-02-FRONT.mkv` 1.0–3.75s；纯地图D05继续复用`T-MAP-WGC-05`。

### D07 对局引导 · 14.300–15.600s / [858,936)
- 中文真实来源：`T-MRC-GUIDANCE-01-FRONT.mkv` 1.0–2.3s；MRC/Gr、G2下半状态。
- 状态侧车核实月亮河公园、当前/全局禁用结果及实际进入PickSur。EN/JA本镜待补。

### D08 禁用角色 · 15.600–17.100s / [936,1026)
- 中文真实来源：`T-MRC-GUIDANCE-01-FRONT.mkv` 2.5–4.0s；延续同一真实禁用流程。
- EN/JA本镜待补；MRC当前禁用先知、古董商、跛脚羊；全局名单按MAIN-MRC状态定义。

### D09 拼音与选角 · 17.100–20.150s / [1026,1209)
- 中文真实来源：`T-MRC-BP-02-BACKEND.mkv` 33.5–36.55s。真实提交机械师及后续MRC角色；状态映射`jxs / kj / dafu / qixiangxuejia`已核。
- EN/JA真实词表：Mechanic/Coordinator/First Officer/Meteorologist；`kkgsh / kgn / ittoukoukaishi / kishougakusha`，相应实录仍待补。

### D10 监管者待选 · 20.150–22.517s / [1209,1351)
- 中文真实来源：`T-MRC-BP-02-FRONT.mkv` 45.4–47.7667s；MRC主BP槽位。
- 三语同一局部实录待补；旧Wolves本镜只保留历史。

## 前台呈现 · 22.520–36.000s

### D11 Drop · 22.520–24.500s / [1351,1470)
- 画面/动作：歌剧演员原生入场；后期延用审定的X−135/Y−82/×0.76拉远，准确接机械师D12；不在采集工具模拟swipe。
- 中文来源：`T-MRC-BP-02-FRONT.mkv` 52.2–54.1833s。EN/JA待补。

### D12 立绘浮起 · 24.500–25.500s / [1470,1530)
- 视觉设计保持V13；角色替换为真实机械师HalfImage。
- 源资产、0–0原生BP帧和Clean Plate已备；不制作最终动画。见[MechanicTransitionAssetsV14.md](MechanicTransitionAssetsV14.md)。

### D13 跨越 / 落版 · 25.500–27.500s / [1530,1650)
- 视觉设计保持V13；机械师BigImage已从本地WPF runtime原样提取，CutScene Clean Plate与native frame已备。
- 面部配准/浮起/跨越/落版由后续独立任务实现，本轮不以平移视频代替。

### D14 天赋特质 · 27.500–30.400s / [1650,1824)
- 画面/动作：后台与真实CutScene窗口分层；机械师MRC_XiaoD依次点击膝跳反射与回光返照，保持V13构图。
- 三语真实双轨：zh `T-MRC-TALENT-04`；en `T-MRC-TALENT-EN-02`；ja `T-MRC-TALENT-JA-01`。FRONT明确指向CutSceneWindow，BACKEND是独立WGC HWND；同一0–0业务快照，双轨零点差分别1.749/1.266/1.542ms。
- 初次迁移take `T-MRC-TALENT-03` 的FRONT实际捕获BP Main Window，已保留但不用于D14。

### D15 ScoreV2 · 30.400–36.000s / [1824,2160)
- 中文来源：`T-MRC-SCORE-01-FRONT.mkv` 7.8–13.4s；真实ScoreV2操作完成MRC 3–1，系列分MRC W0D0 / Gr W1D0。
- EN/JA完整前台素材可见同样MRC数据，专用ScoreV2三跑交互镜仍待本地化复录。

## 智慧 BP / 赛后 · 36.000–52.500s

### D16 智慧 BP · 36.000–38.400s / [2160,2304)

- 画面/动作：智慧BP文字先独占，缩向左上，开关进入；EN/JA事件回放注明中文游戏源。
- Motion：C；锚点 `smartbp-title`；构图按V13：文字独占 → 缩向左上，开关进入
- 真实来源：`OBS-2026-02-28 22-30-48.mp4` 176.5–177.9s；`T-SMART-WGC-21-BACKEND.mkv` 81.6–82.6s；`T-SMART-WGC-21-FRONT.mkv` 80.6–82.2s
- 三语/素材：selected_existing_candidate；中英日UI已有本地素材

### D17 游戏识别 · 38.400–44.100s / [2304,2646)

- 画面/动作：游戏源与前台结果互相呼应，后台设置保持真实；三轨各自首帧时钟对齐。
- Motion：B；锚点 `game-recognition`；构图按V13：游戏源/输出相互呼应，后台设置保持真实
- 真实来源：`OBS-2026-02-28 22-30-48.mp4` 176.5–177.9s；`T-SMART-WGC-21-BACKEND.mkv` 81.6–82.6s；`T-SMART-WGC-21-FRONT.mkv` 80.6–82.2s；`OBS-2026-02-28 22-30-48.mp4` 179–180.3s；`T-SMART-WGC-21-BACKEND.mkv` 82.2–82.8s；`T-SMART-WGC-21-FRONT.mkv` 80.4–83s
- 三语/素材：selected_existing_candidate；中文真实OCR、英日真实业务事件回放

### D18 自动应用 · 44.100–47.500s / [2646,2850)

- 画面/动作：厂长原生入场，游戏/后台/前台逐层揭示后停稳；不平铺小窗。
- Motion：B；锚点 `applied-characters`；构图按V13：厂长入场；三窗口揭示，停稳
- 真实来源：`OBS-2026-02-28 22-30-48.mp4` 224–225.3s；`T-SMART-WGC-21-BACKEND.mkv` 131.5–132.5s；`T-SMART-WGC-21-FRONT.mkv` 130.2–131.9s；`T-SMART-WGC-21-BACKEND.mkv` 136.6–139.4s
- 三语/素材：selected_existing_candidate；保留独立BO5演示语境及规则末步限制

### D19 赛后数据 · 47.500–52.500s / [2850,3150)

- 画面/动作：真实截图→真实识别→可见结果；明确剪去等待，保留Gr监管统计与求生缺项。
- Motion：J；锚点 `post-match-table`；构图按V13：独立截图；全自动识别，剪去等待
- 真实来源：`Screenshot OBS-2026-10-10 21-09-53.png` None–Nones；`T-POST-WGC-03-BACKEND.mkv` 3.8–4.5s；`T-POST-WGC-03-BACKEND.mkv` 37.2–38.5s；`T-POST-WGC-03-FRONT.mkv` 3–4s
- 三语/素材：selected_existing_candidate；使用指定截图与真实有限结果

## 设计器 · 52.500–67.800s

### D20 前台设计器 · 52.500–55.000s / [3150,3300)

- 画面/动作：后台斜向退至X−93/Y−51/×0.78；真实点击打开v3 Designer，保留Windows原生窗口动效。
- Motion：B；锚点 `designer-entry`；构图按V13：后台 X−93/Y−51/×0.78；点击打开 v3 设计器，Windows 原生窗口动效
- 真实来源：`T-DESIGN-BUILTIN-03.mkv` 3.5–7.5s
- 三语/素材：partial_source_pickup_required；T-DESIGN-BUILTIN-03仅从Designer窗口已打开后开始；没有父窗点击与原生开窗过程；PU06

### D21 自由布局 · 55.000–58.400s / [3300,3504)

- 画面/动作：稳定全貌后完整斜向拖动角色控件，再实际拖动resize手柄。
- Motion：J；锚点 `designer-canvas`；构图按V13：斜向拖动角色控件，再拖缩放手柄
- 真实来源：`T-DESIGN-BUILTIN-03.mkv` 3.5–7.5s
- 三语/素材：partial_source_pickup_required；既有拖动可复用；是否录到resize需核查；PU02

### D22 属性编辑 · 58.400–60.500s / [3504,3630)

- 画面/动作：聚焦队名字号控件与画布反馈；数值按真实控件，不预设示意40→64。
- Motion：J；锚点 `designer-property`；构图按V13：聚焦队名字号 40→64；画布中的文本同步放大，保留属性列
- 真实来源：`T-DESIGN-BUILTIN-03.mkv` 6.7–7.7s；`T-DESIGN-BUILTIN-03.mkv` 19.5–21.5s
- 三语/素材：targeted_capture_required；现有材料重心是绑定；字号操作需补录；PU02

### D23 图层调整 · 60.500–62.800s / [3630,3768)

- 画面/动作：同一Designer移向左侧图层列表，真实拖拽重排并在画布看遮挡变化。
- Motion：J；锚点 `designer-layers`；构图按V13：同一设计器向左侧图层列表移动，拖拽调整层级；保留画布
- 真实来源：无已核定源时码
- 三语/素材：targeted_capture_required；旧素材仅证实选中图层，排序变化需补录；PU02

### D24 动画编辑器 · 62.800–67.800s / [3768,4068)

- 画面/动作：Delay节点真实拖入，Parallel.Branch2→Delay.In完整连线；不额外展示预览。
- Motion：J；锚点 `animation-graph`；构图按V13：完成图层调整后进入节点窗口；Delay 拖入及连接
- 真实来源：`T-ANIMATION-AUTO-19.mkv` 2.85–5.85s；`T-ANIMATION-AUTO-19.mkv` 7–10s
- 三语/素材：selected_existing_candidate；复用T-ANIMATION-AUTO-19真实鼠标录制

## 布局包 · 67.800–76.500s

### D25 布局包管理 · 67.800–72.000s / [4068,4320)

- 画面/动作：沿用V13包管理段落。现有中文PU03真实源是管理器单窗，呈现builtin派生包的导出/导入成功；双窗输出联动不在此take内，不通过后期伪造。
- Motion：B；锚点 `package-manager`；构图按V13：导入、导出、启用，建立稳定双窗
- 真实来源：中文 `T-PACKAGE-ZH-PU03-03.mkv` 与日文 `T-PACKAGE-JA-PU03-04.mkv` 均取10.4–11.8s（builtin派生包导出后稳定列表）与18.3–21.1s（导入成功、恢复builtin）；英文完整管理沿用 `T-PACKAGE-BUILTIN-09.mkv`。窗口WGC不含光标；不将 `T-BPUI-SWITCH-03` 的IGL/ACS2SP切换误作D25。
- 三语/素材：中文及日文PU03已录核，英文管理已有。日文导航和包管理页为真实ja_JP，包内用户标题/说明仍显示来源语言，未录并行前台输出。粗剪按两段中文真实PTS拼接，保留D25的4.2秒V13时长。

### D26 三套布局 · 72.000–76.500s / [4320,4590)
- 三语V13布局trio素材均为Wolves MAIN，保留历史但对MAIN-MRC标记superseded。
- 本版粗剪使用明示占位卡；待补同一MRC-SCORE状态下真实builtin→IGL→ACS2SP三语管理器/前台同步切换。保留V13双窗构图与前台下方署名，署名作为独立后期标签，不烘焙入软件。

## 插件 / 经典 · 76.500–84.000s

### D27 插件生态 · 76.500–81.000s / [4590,4860)

- 画面/动作：独立图形：比赛计时→队伍JSON→后台保持游戏→自定义3D画面；依次出现、缩小归位、汇聚。
- Motion：E；锚点 `plugin-ecosystem`；构图按V13：C · 用途图形依次出现、缩小归位、汇聚成完整构图
- 真实来源：无已核定源时码
- 三语/素材：postproduction_element_ready；V13独立SVG图形层已制作；尚待整合到最终合成

### D28 经典模式 · 81.000–84.000s / [4860,5040)
- 经典shell三语真实素材保留；旧T-SCORE后台片段可见Wolves MAIN，本粗剪换成缺口卡。
- 待确认干净真实取景或在MAIN-MRC隔离状态补录；仍保持现代/经典硬切，不做实时变形。

## 结尾 · 84.000–96.017s

### D29 完整赛事前台 · 84.000–90.500s / [5040,5430)
- 新三语真实MRC完整前台：zh `T-MRC-MAIN-FULL-01-FRONT.mkv` 3.0–9.5s；en `T-MRC-MAIN-FULL-EN-04-FRONT.mkv`；ja `T-MRC-MAIN-FULL-JA-02-FRONT.mkv`。三条轨均为原生WGC，状态含MRC 3–1及Gr W1D0。
- 延用V13揭示和收束，不将跨take状态称为同一段连续局内动作。

### D30 品牌 · 90.500–96.017s / [5430,5761)

- 画面/动作：品牌与网址居中稳定，随原曲自然尾响收音，末段轻退。
- Motion：B；锚点 `brand`；构图按V13：前台收束，品牌与网址留屏
- 真实来源：无已核定源时码
- 三语/素材：postproduction_element_ready；简洁尾板SVG已制作；待结合真实品牌视觉核对



## V14 MAIN-MRC 补录收尾（2026-12-11）

保持V14既定阵容、章节、D01–D30时间轴、构图、Motion和音乐EDL。下表作为本轮新增真实素材及剩余状态的正式分镜映射；所有轨道时间码是各自WGC首帧时钟上的事件PTS，不跨文件直接套用相同秒数。

| 镜头 | 新的活动分镜映射 | 导演检查重点 |
|---|---|---|
| D03 | 中文`T-MRC-TEAM-PU-D03-ZH-02`；英文`...EN-01`；日文`T-MRC-TEAM-JA-02`，均为后台/透明前台/PortableColorPicker popup三轨 | 色盘拖动、颜色反馈、空阵容前台响应和恢复MRC色；popup真实独立窗口 |
| D04 | 中文复用`T-MRC-TEAM-04`四个前台名单片段，逐一对应后台真实上场点击；EN/JA复用原有效队伍take | 保留点击→姓名进入前台列表的因果，不重录已满足动作 |
| D05–D06 | D05中文无Wolves可见信息的`T-MAP-WGC-05`，EN/JA MRC map take；D06三语MRC BP板 | 地图动作可读、局部化准确，后续构图不拉伸窄幅地图条 |
| D07–D08 | 三语`T-MRC-GUIDANCE-*`后台与前台事件配对 | 对局引导、当前/全局禁用状态有真实UI和响应 |
| D09–D10 | 三语BP后台和前台各四个独立检索/提交段 | 查询词与角色对应；日文`kkgsh`锁定机械师；前台名单反馈逐项对上 |
| D11 | 三语已验证四名求生者和歌剧演员监管者的选定阵容；倒计时可作候选段 | 尚未录到真实游戏加载/原生对局入场，不能作为完成镜头 |
| D15 | EN/JA三跑ScoreV2操作与同步前台输出 | 小比分3–1、系列MRC W0D0 / Gr W1D0；合成按各轨事件时钟对齐 |
| D20–D21 | 三语真实点击“打开v3设计器”、父窗口+原生窗口WGC、斜向画布拖拽与右下缩放手柄 | 中文代表帧显示SurPick0由141×161变为205×208.5；无Computer Use光标，关闭时放弃布局更改 |
| D22 | 仍无有效取材 | 字号属性行未被PromoCapture UIA稳定暴露；本轮未改变或保存字号。失败诊断轨不入正式映射 |
| D23 | 仍无有效取材 | 缺真实左侧图层顺序拖拽与画布遮挡变化 |
| D24 | 复用中文`T-ANIMATION-AUTO-19`真实Delay拖入和端口连线 | EN/JA节点本地化操作本轮未采；不伪装为三语已完成 |
| D26 | 三语MRC-SCORE相同数据，管理器builtin→IGL→ACS2SP与透明前台双窗同步 | MRC 3–1和系列比分一致；署名“制作：安勒个德啊”“制作：矢量工作室灯泡、林枫”作为预览下方后期文字层，不修改BPUI |
| D28 | 三语MRC经典后台壳层与同语种MRC现代后台参考 | 移除旧Wolves现代/经典片段；MRC/Gr、3–1数据和布局状态清楚 |

Designer字号实验退出时出现原生日文“未保存の変更”提示；采集脚本已改为先检测并选择“変更を破棄/放弃修改”，异常结束也会执行关闭/放弃清理。D22定位仍失败，因此其尝试文件只留忽略目录诊断，不列有效take。

### 导演代表帧

中文D21缩放前/后：`captures/validation/review-frames/d21-zh-before.jpg`、`captures/validation/review-frames/d21-zh-after.jpg`；英日复核帧与新增take同在`captures/validation/`。其余D03、D09、D15、D26、D28关键帧集合见`.capture/delivery/v14-mrc-review-contact.png`。这些帧留本地，不提交媒体文件。
