# 机械师转场资产交接（V14）

交付目录：`.capture/delivery/v14-mechanic-transition-assets/`（本地Git忽略，不提交）。此处仅交接原始资产、匹配底板和测量数据；最终浮起/跨越/落版属于独立任务。

## 原始立绘

| 文件 | 来源 | 原生尺寸 / alpha | SHA-256 |
|---|---|---|---|
| `mechanic-half.png` | `.capture/runtime/Resources/surHalf/机械师.png` | 560×622 RGBA；alpha 0–255；alpha=0共108,046 px；不缩放 | `87a75e7bc3555ffec1bf6cbb8e7ba5238348862788b049822ae4057b0d7d3aa4` |
| `mechanic-big.png` | `.capture/runtime/Resources/surBig/机械师.png` | 554×724 RGBA；alpha 0–255；alpha=0共239,428 px；非零alpha bbox `[66,0,487,724]`；不缩放 | `fae107c4d41733b4cac129ff922d32b24c0f16be160022839d06f60a18b860f3` |

两张图都是机械师与傀儡的同一组角色美术，但画幅、裁切/展示尺度不同：Half顶部头盔延伸到画布边，傀儡靠近右边界；Big显示全身、脚底与地面阴影，左侧留66px透明区。肉眼可见Half面部约占画幅左侧四分之一，Big面部更接近中线偏左；不要把像素坐标或Acrobat参数直接套用。后续应以面部/双眼等真实特征做特定配准，并保留傀儡/手柄的第二特征校验；本轮未实现配准、变形或运动。

## 同态原生帧与Clean Plate

四帧均为真实neo-bpsys前台WGC、1440×810 RGBA；BP与CutScene对应MAIN-MRC-SCORE-PRE，G2下半、MRC vs Gr、月亮河公园、当前小比分0–0、系列MRC W0D0 / Gr W1D0。Slot 0=MRC_XiaoD/Mechanic。完整图保留真实角色，clean仅在隔离profile通过产品绑定状态将SurPick0主图清空，并清除其头像URI让原生背景正确显示；姓名、分格线、队徽、分数、其余MRC角色与Gr歌剧演员不变。

- `bp-native.png` / SHA `32e392953dc4c6c865069c4cffbde920922d65efc8d4621dd87800c581239c0a`
- `bp-clean-v2.png` / SHA `2faf9aa6ab3800318979d2079a2998ceb3d78a71fdfe136c009a46a932ab79ee`
- `cutscene-native.png` / SHA `c8961047be73232b0734668d881682ced11146da64aafa24c62d36806dea6a00`
- `cutscene-clean-v2.png` / SHA `2a359285702f9f0f49943206f48cdb29707d49d6d9ae43b55202fcda834ca2e9`

`bp-clean.png`、`cutscene-clean.png`是清理过程观察帧，非首选；清理方法和全部哈希详见目录内`transition-assets.json`与`asset-hashes.json`。BP/CutScene状态快照为`state-before-cleanplate.json`及`state-after-cleanplate-v2.json`。没有改默认布局或正式用户profile。

## 当前原生布局

- 窗口DPI：BP与CutScene均96。
- BP：`CurrentGame.SurPlayerList[0].PictureShown`，x=0、y=620、w=141、h=160；`UniformToFill`，`ClipToBounds=true`。
- CutScene：`CurrentGame.SurPlayerList[0].Character.BigImage`，x=1、y=115、容器346×308.5；ImageWidth=556.5；`UniformToFill`，VerticalAlignment=Top，`ClipToBounds=true`，zIndex=1。
- 上述数值以隔离运行时布局源码和native帧复核。与V13旧Acrobat量得的BP y=616 / CutScene y=110、容器360×310有4–14px差异；后续任务请以这次机械师实测值为准。

## 使用约束

使用PNG原始透明通道。Clean Plate是目标角色层清空后的真实底板；不要再从带角色截图做内容识别擦除。D11真实歌剧演员0–0末态与D14天赋选中起态匹配；后续转场可由两端参考帧/状态快照交接。D14三语CutScene实录见`T-MRC-TALENT-04`、`T-MRC-TALENT-EN-02`、`T-MRC-TALENT-JA-01`；其窗口同步时钟及角色天赋证据见`ShotList.json`。本轮没有生成角色单独平移视频，不延续Acrobat失败小样。
