# neo-bpsys v3 制作分镜（V13）

导演基准：`planning/legacy/director-v13.html` / `V13-dbfc773368c8d3c9`；60fps，`[0,5761)`，30镜。视觉顺序、构图、焦点交接和文字编排按V13执行；只允许真实素材驱动的小幅时序/视觉修正。机器读取版本为[ShotList.json](ShotList.json)。

源时间以实际媒体PTS记录；跨轨按各自WGC首帧时钟及事件校准，不直接比较媒体秒。空timecode表示尚未核定。素材均按原生尺寸进入1920×1080合成；透明前台保留Alpha，光标由匹配侧车映射。

## 赛事配置 · 0.000–9.400s

### D01 启动 · 0.000–2.000s / [0,120)

- 画面/动作：真实Splash→后台稳定；只取Splash与首次显示。
- Motion：I；锚点 `splash`；构图按V13：品牌 / Splash → 居中后台，不展示前台
- 真实来源：`T-STARTUP-11.mkv` 3.3–5.3s
- 三语/素材：selected_existing_candidate；已复核候选

### D02 JSON 导入 · 2.000–4.500s / [120,270)

- 画面/动作：后台斜视；真实文件选择/JSON导入后回正，名单未上场；省略等待。
- Motion：C；锚点 `file-dialog`；构图按V13：后台斜视选择 JSON，导入后回正；选手未上场
- 真实来源：`T-TEAM-WGC-08-BASE.mkv` 3.2–4.5s；`T-TEAM-WGC-08-BASE.mkv` 10.8–12.2s；`T-TEAM-WGC-08-BASE.mkv` 21.2–22.5s
- 三语/素材：selected_existing_candidate；复用导入片段；核对JSON对话框画面

### D03 主题色 · 4.500–6.700s / [270,402)

- 画面/动作：同屏后台色盘与空阵容前台；真实拖动并等主题色反馈，按事件时钟对齐。
- Motion：D；锚点 `team-color`；构图按V13：后台色盘与空阵容前台同屏；拖动色盘，同步改变队伍主题色
- 真实来源：中文沿用 `T-TEAM-WGC-08-BASE.mkv` 25.7–27.2s / `...-FRONT.mkv` 25–26s；英文取 `T-TEAM-PU02-EN-03-BACKEND.mkv` 27.1–28.6s / `...-FRONT.mkv` 25.5512–27.0512s；日文取 `T-TEAM-PU02-JA-02-BACKEND.mkv` 26.8–28.3s / `...-FRONT.mkv` 25.3483–26.8483s。
- 三语/素材：同一隔离业务态下，EN/JA导入队伍JSON并应用主题色；后台与透明前台分别WGC，不含鼠标图像并按firstVideoFrameHostTicks对齐。前台依旧空阵容；D03可以提供三语替换轨。

### D04 选手管理 · 6.700–9.400s / [402,564)

- 画面/动作：稳定双窗；依次真实点击四名选手上场，名单逐个出现。T-TEAM-WGC-08事件表此前被误读；这里使用已核对的四个真实上场事件，后续替换/下场不拼进本镜。
- Motion：J；锚点 `roster-list`；构图按V13：保持双窗；逐个点击上场，选手名单逐个出现
- 真实来源：`T-TEAM-WGC-08-BASE.mkv`事件PTS 29.670/33.010/36.615/39.644s（Wolves_487/Jelly/XMX/DKing）；同屏WGC真实前台名单与UI按钮状态对应，cursorIncluded=false。
- 三语/素材：中文来源已核，四段硬切进入D04的2.7秒；无需PU04重录。EN/JA可读界面另计PU02。

## 地图与角色 BP · 9.400–22.520s

### D05 地图 BP · 9.400–11.550s / [564,693)

- 画面/动作：后台导航锚点不动；前台为原生1270×170 MapV2，不拉伸。
- Motion：A；锚点 `map-strip`；构图按V13：后台导航锚点不动；前台改为独立地图条
- 真实来源：`T-MAP-WGC-05-BACKEND.mkv` 6.9–8.3s；`T-MAP-WGC-05-FRONT.mkv` 6.2–7.3s
- 三语/素材：selected_existing_candidate；既有地图母带

### D06 地图 → 主 BP · 11.550–14.300s / [693,858)

- 画面/动作：地图条放大并上移揭示主BP；斜角中景后复原生双窗，后台锚点稳定。
- Motion：B；锚点 `map-to-bp`；构图按V13：地图放大、整组上移；斜角中景后恢复双窗
- 真实来源：`T-MAP-WGC-05-BACKEND.mkv` 6.9–8.3s；`T-MAP-WGC-05-FRONT.mkv` 6.2–7.3s；`T-BP-WGC-07-BACKEND.mkv` 32.9–36.9s
- 三语/素材：selected_existing_candidate；地图与BP跨take匹配剪辑，保持业务状态说明

### D07 对局引导 · 14.300–15.600s / [858,936)

- 画面/动作：主BP左、后台右；真实引导计时/高亮，按HostTicks校两窗。
- Motion：B；锚点 `guidance-step`；构图按V13：主 BP 左，后台右；真实引导状态
- 真实来源：`T-GUIDANCE-WGC-02-BASE.mkv` None–Nones；`T-GUIDANCE-WGC-02-FRONT.mkv` None–Nones
- 三语/素材：selected_existing_candidate；T-GUIDANCE-WGC-02可复用；补全取材入ShotList

### D08 禁用角色 · 15.600–17.100s / [936,1026)

- 画面/动作：区分当前与全局禁用；由同一前台面下探至角色槽，保持可读。
- Motion：B；锚点 `ban-lists`；构图按V13：从双窗进入当前/全局禁用近景，再沿前台表面下探至角色槽位
- 真实来源：`T-BP-WGC-07-BACKEND.mkv` 22.9–24.1s；`T-BP-WGC-07-FRONT.mkv` 57.2–58.216667s
- 三语/素材：selected_existing_candidate；使用指定阵容母带；不混淆全局禁用

### D09 拼音与选角 · 17.100–20.150s / [1026,1209)

- 画面/动作：前两名中文首拼、后两名全拼；EN用英文名、JA用词表罗马音；真实提交与前台同步。
- Motion：C；锚点 `character-search`；构图按V13：前两位首拼、后两位全拼；文字持续；JA/EN 按词表
- 真实来源：`T-BP-WGC-07-BACKEND.mkv` 32.9–36.9s
- 三语/素材：partial_source_pickup_required；需复核候选实录输入串/提交事件；PU02

### D10 监管者待选 · 20.150–22.517s / [1209,1351)

- 画面/动作：同级匹配至监管者槽；展开宽槽并保留后台检索。
- Motion：B；锚点 `hunter-slot`；构图按V13：同级匹配至监管者空槽，展开更宽的槽位，保留后台检索
- 真实来源：`T-BP-WGC-07-FRONT.mkv` 59–61.9s
- 三语/素材：selected_existing_candidate；已有歌剧演员待选/槽位片段

## 前台呈现 · 22.520–36.000s

### D11 Drop · 22.520–24.500s / [1351,1470)

- 画面/动作：歌剧演员原生入场；随后按 V13 调整 X−135/Y−82/×0.76 拉远，准确接D12。
- Motion：B；锚点 `opera-entrance`；构图按V13：原生歌剧演员入场后拉远至用户调整构图 X−135/Y−82/×0.76，延续下一镜
- 真实来源：`T-BP-WGC-07-FRONT.mkv` 53.8–55.583333s
- 三语/素材：selected_existing_candidate；取源1351帧附近，禁止模拟Swipe

### D12 立绘浮起 · 24.500–25.500s / [1470,1530)

- 画面/动作：半身立绘留在原槽位放大，逐步解裁并沿Z浮起；角色为独立透明层。
- Motion：D；锚点 `portrait-half`；构图按V13：主图独立、解除 clip、旧板退向右
- 真实来源：无已核定源时码
- 三语/素材：targeted_capture_required；需真实HalfImage及无角色clean plate；PU05

### D13 跨越 / 落版 · 25.500–27.500s / [1530,1650)

- 画面/动作：旧板右退、新板左入；面部特征配准，悬浮时切换HalfImage→BigImage，再恢复原生裁切落版。
- Motion：D；锚点 `portrait-big`；构图按V13：面部配准；新板入场；BigImage 落版
- 真实来源：无已核定源时码
- 三语/素材：targeted_capture_required；BigImage尺寸/画布需实测；同姿态不合则用边缘遮挡切换；PU05

### D14 天赋特质 · 27.500–30.400s / [1650,1824)

- 画面/动作：后台与CutScene分层；左膝跳、右回光按真实点击先后变化；上方文字，整体下移。
- Motion：B；锚点 `talent-cutscene`；构图按V13：过场缩右、后台左入、整体下移留字
- 真实来源：`T-TALENT-05-BASE.mkv` 5–7.5s
- 三语/素材：targeted_capture_required；天赋母带现有；缺同步过场输出轨；PU05

### D15 ScoreV2 · 30.400–36.000s / [1824,2160)

- 画面/动作：后台留位，过场右退、真实ScoreV2输出右入；读数为0–0→3–1及大比分。
- Motion：B；锚点 `score-output`；构图按V13：保留后台位置，过场右退、独立记分输出右入
- 真实来源：`T-SCORE-03-BASE.mkv` 5.8–7.8s；`T-SCORE-03-FRONT.mkv` 4.25–6.25s
- 三语/素材：selected_existing_candidate；按取帧确认可见输入/输出片段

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

- 画面/动作：左侧管理器依次启用builtin→IGL→ACS2SP；右侧同一MAIN数据同步更换，署名在预览下方。
- Motion：B；锚点 `three-layouts`；构图按V13：左侧依次启用，右侧同步更换；作者名在预览下方
- 真实来源：zh-CN 使用 `T-PACKAGE-LAYOUT-TRIO-PU01-03-MANAGER.mkv` / `...-FRONT.mkv`，时码3.0–4.5s（builtin）、8.0–9.5s（IGL）、12.0–13.5s（ACS2SP）；en-US 使用 `T-PACKAGE-LAYOUT-TRIO-PU02-EN-02-MANAGER.mkv` / `...-FRONT.mkv`，时码2.0–3.5、6.0–7.5、14.0–15.5s；ja-JP 使用 `T-PACKAGE-LAYOUT-TRIO-PU02-JA-02-MANAGER.mkv` / `...-FRONT.mkv`，时码2.0–3.5、5.0–6.5、14.0–15.5s。各语言轨按各自首帧HostTicks同步，WGC cursorIncluded=false。原始稳定ACS2SP独立镜头见 `T-PACKAGE-ACS2SP-MAIN-SCORE-PU01-01.mkv` 1.0–5.5s。
- 三语/素材：zh-CN/en-US三布局已录；ja-JP真实UI也已录，但用户包名/说明保留原语言且设置提示准确性不保证，标部分本地化。D26仍partial，因D26 ACS2SP前台未显示V13指定作者署名位置，且来源文字不一致。粗剪使用zh-CN同步配对源段，不叠加作者署名。V13要求“制作：安勒个德啊”与“制作：矢量工作室灯泡、林枫”；本地包名分别为`igal_3-安勒个德啊.bpui`与`acs2sp_ui_1.0-矢量工作室灯泡设计、林枫制作.bpui`，ACS2SP manifest Author仅为“矢量工作室”。保持真实画面，不改名或后期伪造署名。

## 插件 / 经典 · 76.500–84.000s

### D27 插件生态 · 76.500–81.000s / [4590,4860)

- 画面/动作：独立图形：比赛计时→队伍JSON→后台保持游戏→自定义3D画面；依次出现、缩小归位、汇聚。
- Motion：E；锚点 `plugin-ecosystem`；构图按V13：C · 用途图形依次出现、缩小归位、汇聚成完整构图
- 真实来源：无已核定源时码
- 三语/素材：postproduction_element_ready；V13独立SVG图形层已制作；尚待整合到最终合成

### D28 经典模式 · 81.000–84.000s / [4860,5040)

- 画面/动作：现代/经典后台同锚硬切；明确这是重启后的经典界面，不伪实时变形。
- Motion：J；锚点 `classic-shell`；构图按V13：设置 → 重启后经典界面，明确剪辑
- 真实来源：`T-SCORE-03-BASE.mkv` 4–4.6s；`T-CLASSIC-WGC-03-ZH-SHELL.mkv` 4–6.4s
- 三语/素材：selected_existing_candidate；三语经典shell已有

## 结尾 · 84.000–96.017s

### D29 完整赛事前台 · 84.000–90.500s / [5040,5430)

- 画面/动作：完整MAIN-SCORE原生前台缓慢揭示；0–0与3–1快照不伪连续。
- Motion：B；锚点 `full-front`；构图按V13：回到 MAIN-SCORE，缓慢揭示完整阵容
- 真实来源：`T-MAIN-FULL-WGC-01-FRONT.mkv` 5–11.2s
- 三语/素材：partial_source_pickup_required；优先1440×810 builtin前台；PU02

### D30 品牌 · 90.500–96.017s / [5430,5761)

- 画面/动作：品牌与网址居中稳定，随原曲自然尾响收音，末段轻退。
- Motion：B；锚点 `brand`；构图按V13：前台收束，品牌与网址留屏
- 真实来源：无已核定源时码
- 三语/素材：postproduction_element_ready；简洁尾板SVG已制作；待结合真实品牌视觉核对
