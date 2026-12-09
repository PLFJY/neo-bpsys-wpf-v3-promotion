# Phase 2.1 实际进度

本阶段仍在开发与实机验证中，未达到阶段完成条件。

## 已取得的实机证据

- 软件源码提交 `c96c04fd433a7abb2b880b353ae85dfaef732f93`；采集专用Preview构建位于 `.capture/runtime`。主仓库和文档仓库没有跟踪文件改动。
- MAIN配置、日志、缓存已实际生成在 `.capture/environments/MAIN/AppData`。界面已切换中文，桌面物理尺寸1920×1080。
- UIA3通过实际主窗口HWND读取控件树成功。桌面子节点按进程筛选曾返回空，应先枚举Win32窗口再绑定句柄，不能用空结果证明没有控件。
- `StartGameGuidanceButton`、`GameProgressComboBox`、`HomeTeamJsonImportButton`、`AwayTeamJsonImportButton`均在真实UIA树中出现。导航按钮名字为类型名，导航文字“队伍信息”有单独Text节点；已用其真实边界平滑移动鼠标并完成导航。
- “稍后阅读”同时出现在Button与子Text，纯名称查找产生歧义，已增加类型筛选并实际点击成功。
- 真实录制 `captures/validation/CAPTURE-CHECK-01.mkv`：NVENC H.264，1920×1080，8.284秒，402个可解码帧。帧率字段60/1，但实际约48.5帧/秒，尚未满足60FPS目标。完整解码无错误；第3秒截图显示后台完整画面和鼠标。
- 时间戳和FFmpeg日志分别在同名 `.events.json`、`.ffmpeg.log`；诊断UIA树和抽帧位于 `captures/diagnostics`。这些生成文件均Git忽略。

## 尚未完成

- 窗口枚举/模态窗口、稳定等待与目标焦点约束仍需完善；现有底层文本/键盘命令要求先确认焦点。
- MAIN/SMART/POST快照初始化与恢复、开发桥接插件尚未实现。
- 真正的队伍JSON导入、选人、前台联动、引导推进尚未录成验证母带。
- Designer选框拖动、节点连线与预览尚未验证。
- SmartBP模块准备、播放器捕获、真实OCR及自动应用尚未验证。
- OBS已安装于 `E:/Program Files/obs-studio`，尚未启动或修改其配置。VLC已安装。需调查OBS独立配置的窗口捕获，以改善当前gdigrab帧间隔并保留同步因果素材。
- 完整Scenario执行、自动开始停止、可重复状态恢复及素材清单关联仍需实现。

## 后续实机结果（本轮）

- 新增Win32按PID枚举窗口与显式HWND检查。原生文件框的AutomationId/IsOffscreen属性并非全部受支持；检查器已容忍缺失属性，文件名编辑框实际为AutomationId `1148`、ControlType.Edit。ComboBox也有同ID，必须带类型定位。
- 新增可独立执行的 `T-TEAM` Scenario：真实文件对话框导入Wolves与Gr，并等待两个队名编辑框实际值正确。`captures/validation/T-TEAM-01.mkv`已完整解码并看过20秒抽帧；1920×1080、26.85秒、1576帧，约58.7帧/秒。此次主队导入前已做过文件框诊断导入，因此不把该段说成“首次导入空名单”。
- 通过真实上场按钮把Wolves四求生与Gr_mlx上场，导航选择角色。上场后的名单会在右侧当前选手区域重复出现；行定位现在只选择带上/下场操作的DataItem，避免重复名字歧义。
- 物理点击下拉项后，已从自由对局实际切到BO3第2局下半。此前仅调用UIA SelectionPattern未得到实际进度改变，不能当成成功。
- 新增DXGI桌面录制：`CAPTURE-CHECK-02-DXGI.mkv`约7.75秒、462帧（约59.6帧/秒），改善原GDI帧间隔；仍须对每段正式验证母带独立核对。
- `T-MANUAL-BP-01.mkv`虽有可播放画面，但角色只有输入文本、前台没有角色立绘；透明前台还透出了桌面背景。这段被拒绝为宣传片素材，只保留失败诊断，不作为选角/前台联动成功证据。
- `T-MANUAL-BP-02.mkv`尝试FFmpeg 8.1内置gfxcapture双窗口捕获，未取得可用帧，文件为空；Scenario还因确认按钮不在UIA树中而失败。已实现基于实际ComboBox边界的相对鼠标确认回退，后续物理确认仍未见立绘，因此不能声称已提交角色。
- 当前需要在进程内读取实际共享状态/选择器绑定值与绑定诊断，区分“文本检索成功”和“角色业务提交成功”。计划使用本仓库独立开发桥接插件，初始化和诊断不替代展示过程的真实UI。

下一步调查选角提交和预览绑定，继续对局引导；并单独验证指定窗口捕获或使用独立OBS配置，避免透明窗口录入桌面。Designer、节点与SmartBP仍待执行。完整目标保持进行中。

## 最新进度（2026-12-09 10:26）

以下内容为最新状态，覆盖前文中“尚未实现/仍待执行”的相应旧结论：

- 已新增隔离桥接插件 `promo.capture.bridge`：使用随机令牌和当前用户命名管道，仅在采集构建环境运行。可复用实际业务服务恢复 MAIN、读取比赛快照、导入并激活 BPUI、重载前台、显示 BpWindow。地图初始化现同时更新地图V2选择状态和 `PickedMap`。
- BPUI `acs2sp_ui_1.0` 与 `igal_3_bpui` 均通过软件内置导入器安装进 `.capture/environments/MAIN`，未写入正式 AppData。两套包各8个布局；资源数分别11与9。社区署名依文件名横杠后的文本，后期居中放在画面留白区。
- WGC 单窗口录制已接入 `Recording`：`gfxcapture` 捕获指定 HWND、下载 BGRA、FFV1无损保存Alpha、CFR 60FPS并在结束时补2秒静止尾帧。后期离线加作者文字，不让字体滤镜拖慢实时捕获。社区包当前原生输出尺寸为1440×810（按各包布局设置），Alpha抽帧范围0–255。
- `T-PACKAGE-ACS-CREDIT.mkv` 与 `T-PACKAGE-IGAL-FINAL.mkv` 完整解码。两段约60FPS且带Alpha，居中署名与实际激活包对应。社区布局内容大多静止，CFR会重复保持帧；动态动画帧率尚未证明。
- 修复通用 UIA `inspect/click` 错误使用 `Process.MainWindowHandle` 的问题；进程显示多个WPF窗口后，MainWindowHandle指向BP前台。现在按窗口标题选择“后台管理”。
- Designer v3 已通过真实 `OpenFrontedDesignerButton` 打开。`T-DESIGN-BASE.mkv` 为基线；`T-DESIGN-02.mkv` 在真实预览画布拖动底部求生者卡片，完整解码1280×720、8.767秒、526帧、约56.9FPS。最后画面显示 `SurPick0` 实际属性 L=83、T=580.5、W=130.5、H=145.5 与选中框、未保存标志。未保存此布局，避免改写活动包。
- Designer拖拽Scenario使用物理屏幕坐标并按窗口录制；在其他显示缩放或布局窗口尺寸下需先重新取坐标。动画节点连线/预览、SmartBP真实视频OCR自动应用、POST识别仍未完成。
- 近期 WGC录制规格以 `.probe.json` 为准；不可把容器名义60FPS当独帧60FPS。DDA后台片仍约58–60FPS；社区静止布局的WGC CFR帧包含重复帧。

## 用户远程离开期间的继续记录（2026-12-09）

- 使用运行中的隔离版本、FFmpeg播放器和SmartBP的WGC预览器验证了源窗口选择。WGC预览中清楚显示用户提供的赛后统计屏幕；画面没有叠入桌面或其他窗口，证明透明窗口应该走WGC，不能用DXGI桌面捕获代替。
- 有效证据：`captures/validation/T-SMARTBP-REAL-01.mkv`（早先成功录制）为FFV1/BGRA、约1010×800、59.998FPS、17.934秒、1076帧，完整解码。WGC预览也重新显示了`Screenshot OBS-2026-10-10 21-09-53.png`的真实赛后表格。采集来源为用户提供的真实比赛截图/视频，不是模拟UI。
- 当前SmartBP窗口可成功打开当前WGC帧预览；本轮未完成该赛后图的SmartBP整表OCR结果确认。该特性仍需要单独实机验证，不能用“已展示预览”推断“已成功识别”。
- 为配合用户最新意见，社区包署名从采集链路移除；仅保留包切换和作者元数据，后期按实际切换区间在1920×1080合成画面的中央留白位置署名。移除了未成功取得有效帧的双窗口WGC拼接命令。WGC单窗文件保留原生尺寸和Alpha，在后期放入1920×1080母版。
- 修改后 `PromoCapture.csproj` 构建成功：0警告、0错误。Phase 2.1剩余：指定BP列表的完整真实UI联动录像、游戏画面全流程SmartBP自动操作/比赛状态自动应用、赛后整表OCR、动画/前台场景稳定母带及采集状态初始化复位。不要把当前阶段标为素材采集全部完成。
