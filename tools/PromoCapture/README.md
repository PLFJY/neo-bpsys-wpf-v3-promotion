# PromoCapture

Phase 2.1 开发中。实际采集规格按用户更新为 **1920×1080、60 FPS**。

工具、开发插件及配置只属于宣传片工程。软件源码仍来自相邻仓库；采集构建在 `.capture/runtime`，数据在 `.capture/environments/<context>`，录屏和截图将放在 `captures/`，均被 Git 忽略。

## 独立构建

```powershell
pwsh -File tools/PromoCapture/BuildIsolated.ps1
dotnet run --project tools/PromoCapture -- environment
dotnet run --project tools/PromoCapture -- launch .capture/runtime/neo-bpsys-wpf.exe .capture/environments/MAIN
```

构建脚本只在本工程忽略目录生成 `AppConstants.cs` 副本及 MSBuild overlay，将 AppData、Documents、Temp 三个路径改到 `NEO_PROMO_DATA_ROOT`。不修改相邻仓库源码。采集构建没有设置根目录会拒绝初始化路径。自动更新在 Preview 配置下不启动；内置插件稍后按场景显式准备。

## 当前诊断命令

```powershell
dotnet run --project tools/PromoCapture -- inspect <PID>
dotnet run --project tools/PromoCapture -- close <PID>
```

`inspect` 输出实际 UIA3 控件树、AutomationId、名称和屏幕坐标；不要从 XAML 名字猜定位。`close` 只请求正常关闭；出现保存对话框时报告超时，不强制结束进程。

`click <PID> id|button|content|name <value>` 采用精确查找。`button` 避免同名Button/Text歧义；`content`用于导航条内无独立AutomationId的文字。重复匹配会拒绝点击。`pointer X Y durationMs [smooth|linear|easeInOutCubic]`、`drag durationMs X,Y X,Y [...]`、`key <virtual-key> [...]`、`text <literal>` 和 `scroll <delta>` 是底层操作；使用前必须确认目标窗口及焦点，尚未封装为正式Scenario。

## 录制链路开发验证

```powershell
dotnet run --project tools/PromoCapture -- capture-check <PID> 6 captures/validation/CAPTURE-CHECK-01.mkv
dotnet run --project tools/PromoCapture -- screenshot <PID> captures/screenshots/backend.png
```

`capture-check`用于不透明界面的桌面链路验证，会激活目标并占满1920×1080桌面。它使用DXGI桌面抓取，适合队伍管理、设计器等不透明窗口；不要拿它抓透明前台，因为透明区会透出桌面上的其他窗口。

`capture-window`和带目标HWND的Scenario走FFmpeg `gfxcapture` / Windows Graphics Capture（WGC），单独捕获窗口并以FFV1/BGRA保留Alpha。SmartBP真实赛后窗口已由WGC预览显示完整比赛统计画面；此前一段WGC母带也已完整解码。WGC文件保留窗口原生尺寸与Alpha，1920×1080成片画布在后续合成时确定，避免录制时拉伸或以黑边破坏透明窗口。录屏写出MKV、FFmpeg日志和动作时间戳；文件已存在时拒绝覆盖。

社区包署名只写入包ID/作者的动作时间戳，不烧录在采集画面。后期在1920×1080画面中央的留白区添加，按社区包实际切换点出现和消失。署名来源与准确字样见 `data/layout-packages.json`。

首次桌面验证文件 `captures/validation/CAPTURE-CHECK-01.mkv`：8.284秒、1920×1080、H.264，实际402帧（约48.5帧/秒）；容器报告60FPS不代表采集已达到60帧/秒。后续DDA录制实测约59.6帧/秒。 WGC验收以解码帧率与Alpha抽帧共同检查，不以容器标签代替实际帧率。

采集构建还通过overlay跳过 `.bpui` 文件关联操作，并将SmartBP模块注册表键改为 `Software\neo-bpsys-wpf-PromoCapture\SmartBpModule`、模块默认目录改到隔离AppData下。初次隔离试启动曾改写 `.bpui` 打开命令；已改回主仓库现有 `build/neo-bpsys-wpf/neo-bpsys-wpf.exe` 和对应图标。无法追溯试启动前的注册表值，因此不宣称逐字恢复了原关联。第二次启动后已核对关联不再指向采集副本。

## 当前Scenario与媒体核对

```powershell
dotnet run --project tools/PromoCapture -- scenario T-TEAM <PID> . captures/validation/T-TEAM-02.mkv
pwsh -File tools/PromoCapture/ProbeRecording.ps1 -Path captures/validation/T-TEAM-02.mkv
```

从宣传片仓库根目录执行。T-TEAM实际操作中文界面中的队伍页、两个导入按钮及文件框，录前3秒、录后5秒，等待队名值确认。文件已存在时拒绝覆盖。当前默认采用FFmpeg内置ddagrab/DXGI + NVENC，尚未改动OBS配置。

`windows <PID>`列出可见Win32窗口；`inspect-window <PID> <HWND>`读取指定窗口UIA；`open-file <PID> <path>`仅完成已存在且属于该进程的文件框。`prepare-roster <PID>`通过真实UI上场本片指定选手。`select-progress`已改为真实点击展开后的列表项。

T-MANUAL-BP不能作为成功素材：那段角色只输入了文本，未确认业务提交和前台立绘。双窗口WGC合成也未取得有效帧，已从采集命令中移除；需要多个窗口时分开采集，再在后期合成。准确状态见 [Progress.md](Progress.md)。不要复用失败诊断录像作宣传片素材。
