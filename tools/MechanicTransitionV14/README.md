# V14 机械师转场小样

本目录只实现 D12–D13 及审阅所需的相邻 handles。基准 `fe1c0da`；没有修改业务软件、ShotList、主素材索引或其他镜头文件。

## 交付位置

所有媒体在 `.capture/delivery/v14-mechanic-transition/`，Git 忽略。

| 文件 | 内容 |
| --- | --- |
| `transition-D12-D13-1920x1080-60.mp4` | 180 帧，3 秒，对应母版 [1470,1650) |
| `review-D11-D14-1920x1080-60.mp4` | 384 帧，6.4 秒，对应 [1440,1824) |
| `frames/1440.png` … `1823.png` | 无损 RGB 合成帧，供正式制作接入 |
| `review.html` | 视频播放、母版帧定位、单帧步进、速度控制 |
| `registration.json` / `registration-initial.png` | 特征点、各部位误差及配准对照 |
| `bp-endpoint-comparison.png` / `cutscene-endpoint-comparison.png` | 原生 / Clean + Big / 8 倍差分 |
| `contact-sheet.png` / `adjacent-frame-checks.jpg` | 代表帧及关键边界相邻帧 |
| `frame-geometry.json` | 每帧相机、角色、两板的空间参数 |
| `delivery-manifest.json` | 输出帧数、尺寸、哈希和验证记录 |

D11 handle 是已确认 BP 构图的 **30 帧末态保持**，采用交接的同态原生参考，不重剪歌剧演员入场。已有 D11 take 的 Gr 系列分数为 W0，交接参考和 D14 为 W1；本任务不修改该 take 或主索引。D14 handle 包含完整 174 帧真实双轨，按既定双窗关系接入。视频无音乐。

## 实际实现

`scene.json` 可调整时间、相机、画布位置、角色深度及裁切。`render.py` 用一个透视相机投影各平面：世界单位为母版像素，Z 正向朝向相机，焦距 3000，最大角色深度 170，观察角最大 Y −9° / X −3.5°。两板、人物、原生前景和投影阴影分别合成。没有新建 3D 人物模型；真实透明立绘作为同一个对象位于三维空间中。

角色始终使用原始 `mechanic-big.png`。Big→Half 的等比关系为 `Half = Big × 1.7160063854 + (−195.5062167, −24.0344271)`；630 组匹配，621 组内点，中位误差 0.1214 个 Half 像素。机械师头部、躯干、傀儡头、手臂及遥控器均单独校验，详见 `calibration.json`。无需 Morph、光流、两图淡化或运行时换资源。

起点只裁出 Big 的对应区域，随后连续开放同一纹理；最后收至 CutScene 的真实视口。相机推近幅度由示意 HTML 调整至 2.5 倍，使实际完整立绘和傀儡能在悬浮阶段进入画面；保留推近→浮起→旧板右退/新板左入→落版→拉远的叙事及时段。

采样、投影和混合始终使用预乘 Alpha。缩小时按像素覆盖连续预过滤同一纹理，匹配 WPF 的小尺寸采样；源 PNG 不改写。Clean Plate 中原生姓名条、分格线和顶栏被拆为真实前景，浮起时角色在其前方，接触画布时恢复原层级。

## 端点与素材核查

静态端点通过目视对照后才制作中间动画。**实际截图像素优先于交接文字中的布局值**：BP 可见视口 [0,616,141,777)，CutScene [0,110,360,420)。这不是把 ImageWidth 当成裁切容器；拟合包含真实缩放、居中、上对齐及像素中心差异。

| 端点 | Big→原生缩放 | 平移 | 视口 RGB 平均绝对差 /255 | P99 /255 |
| --- | ---: | --- | ---: | ---: |
| BP | 0.44420531 | (−52.931,609.436) | 0.9214 | 7 |
| CutScene | 1.00389 | (−98.066,110.0416) | 0.1774 | 2 |

Clean/native 差分集中于目标角色，没有额外被擦掉的姓名、分格线等内容。但 D14 实录相对于交接底板多出其他选手既有天赋，且录像的队徽绑定缺失。因此新板从进入时就用该录像的真实非目标姓名条补回天赋；D14 录像顶栏的两个队徽区域沿用已接受原生参考像素。角色、其姓名和后续真实点击均不伪造。

D14 同一点击的 BASE / FRONT `mediaSeconds` 相差 **1.7488881 秒**，不是索引所写的约 1.749 毫秒。使用 BASE 7.0s、FRONT 5.2511119s 起点，逐帧核查前后台膝跳、回光的变化。修正只记录于本任务，不改主索引。

## 运行与调整

依赖 Python、`requirements.txt` 所列包，以及 PATH 中的 FFmpeg/FFprobe；当前环境已具备。字体沿用 Windows `msyh.ttc`。

```powershell
python tools/MechanicTransitionV14/inspect_assets.py
python tools/MechanicTransitionV14/prepare.py
python tools/MechanicTransitionV14/render.py --review --png --geometry
python tools/MechanicTransitionV14/render.py
python tools/MechanicTransitionV14/contact.py
python tools/MechanicTransitionV14/review_checks.py
Copy-Item tools/MechanicTransitionV14/review.html .capture/delivery/v14-mechanic-transition/review.html
python tools/MechanicTransitionV14/serve_review.py
```

打开 `http://127.0.0.1:8770/review.html`。服务器只绑定本机，支持 MP4 Range；不需要额外前端工程。

正式 Remotion 工程可直接导入 MP4；需要无损帧时，将 `frames/` 放到该工程 `public/v14-mechanic/frames/`，使用 `RemotionFrames.tsx`，合成为 1920×1080、60fps、180 帧。审阅版设 `firstMasterFrame=1440`、384 帧。该桥接组件未在另一个正式 Remotion 工程中编译验证；已验证的制作输出来自 Python 逐帧合成。调整空间参数后重新渲染，无需改原始素材。

## 视觉检查与限制

已实际运行导演 HTML，并播放真实合成视频的正常速度及慢速版本，检查裁切开放、人物与傀儡关系、两板换位、接触层级和 D14 双窗。根据代表帧修正了两板间距过大造成的空档。另检查 1469/1470、1502/1503、1529/1530、1579/1580、1607/1608、1611/1612、1649/1650、1650/1651 相邻帧。首个接管边界整帧平均差为 0.0205/255。

当前目视未发现明显跳位、矩形底色、附件相对运动或落版硬切。剩余可量化差异是 WPF 小尺寸过滤与离线采样的细微锐度/透明边缘残差，尤其 BP 端点；不宣称像素完全相同。BigImage 顶部原始美术本身到达纹理边界，保持原样，没有生成额外头盔像素。此交付为导演审阅小样，未替换整片中的任何镜头。
