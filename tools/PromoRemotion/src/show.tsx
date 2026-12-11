import React from 'react';
import {AbsoluteFill, Audio, Easing, Img, OffthreadVideo, Sequence, interpolate, staticFile, useCurrentFrame} from 'remotion';
import {Locale, MediaSegment, names, shots} from './data';

const bg = 'radial-gradient(ellipse at 66% 22%, #F2F3F5 0%, #D5D9E0 50%, #ADB5C1 100%)';
const dark = '#20252E';
const ease = Easing.bezier(0.22, 0.7, 0.25, 1);
const clamp = {extrapolateLeft: 'clamp' as const, extrapolateRight: 'clamp' as const};
const mix = (a: number, b: number, t: number) => a + (b - a) * t;
const frameAt = (frame: number, start: number, end: number) => interpolate(frame, [start, Math.max(start + 1, end)], [0, 1], {...clamp, easing: ease});

type Box = {x: number; y: number; w: number; h: number; z?: number; opacity?: number};
function boxFor(shot: string, role: string, native: [number, number]): Box {
  const single = {x: 150, y: 110, w: 1620, h: 860};
  const get = (x: number, y: number, w: number, h: number, z = 0): Box => ({x, y, w, h, z});
  if (shot === 'D01') return get(370, 160, 1180, 760);
  if (shot === 'D02') return get(410, 176, 1100, 825);
  if (shot === 'D03') {
    if (role === 'native-popup') return get(914, 365, 420, 370, 50);
    if (role.includes('front')) return get(1045, 210, 760, 428, 4);
    return get(105, 190, 1080, 810, 1);
  }
  if (shot === 'D04') {
    if (role.includes('front')) return get(950, 282, 800, 450, 8);
    return get(120, 190, 1060, 795, 1);
  }
  if (shot === 'D05') {
    if (/front|map/i.test(role)) return get(180, 610, 1560, 210, 8);
    return get(515, 130, 935, 705, 1);
  }
  if (shot === 'D06') return get(role.includes('back') ? 130 : 500, 180, role.includes('back') ? 790 : 1300, role.includes('back') ? 592 : 735, role.includes('back') ? 1 : 8);
  if (['D07','D08','D09','D10','D11'].includes(shot)) {
    const front = /front|output|feedback|ban-/i.test(role);
    if (shot === 'D11' && !front) return get(1060, 220, 760, 570, 4);
    if (front) return get(810, 258, 1010, 568, 10);
    return get(105, 165, 995, 746, 1);
  }
  if (shot === 'D14') {
    const front = /front|cutscene/i.test(role);
    return get(front ? 1010 : 90, front ? 290 : 305, front ? 820 : 920, front ? 461 : 690, front ? 9 : 1);
  }
  if (shot === 'D15') return get(360, 205, 1200, 675, 5);
  if (['D16','D17','D18'].includes(shot)) {
    const front = /front|output/i.test(role);
    const game = /game/i.test(role);
    const rect = front ? get(1175, 264, 665, 374, 12) : game ? get(92, 255, 680, 383, 3) : get(648, 160, 780, 586, 7);
    return rect;
  }
  if (shot === 'D19') {
    const front = /front|result/i.test(role);
    const source = /source|screenshot/i.test(role);
    return front ? get(1130, 500, 645, 363, 18) : source ? get(112, 235, 780, 450, 2) : get(480, 145, 905, 720, 8);
  }
  if (shot === 'D20') {
    const designer = /designer/i.test(role);
    return designer ? get(640, 190, 1100, 730, 14) : get(130, 275, 900, 675, 2);
  }
  if (shot === 'D21') return get(165, 180, 1590, 850, 2);
  if (shot === 'D24') return get(125, 160, 1660, 800, 2);
  if (shot === 'D25') return get(250, 165, 1420, 795, 1);
  if (shot === 'D26') {
    const front = /front|output/i.test(role);
    return front ? get(1045, 360, 720, 405, 12) : get(120, 165, 1130, 845, 1);
  }
  if (shot === 'D28') {
    const classic = /classic/i.test(role);
    return classic ? get(945, 250, 880, 650, 12) : get(130, 205, 1080, 810, 1);
  }
  if (shot === 'D29') return get(230, 150, 1460, 820, 4);
  return {...single, x: 160, y: 125};
}

function scaleForNative(b: Box, size: [number, number]) {
  if (size[0] <= 0 || size[1] <= 0) return {};
  const scale = Math.min(b.w / size[0], b.h / size[1]);
  const width = size[0] * scale;
  const height = size[1] * scale;
  return {left: b.x + (b.w - width) / 2, top: b.y + (b.h - height) / 2, width, height};
}

function cameraFor(shot: string, local: number, duration: number): React.CSSProperties {
  let scale = 1;
  let x = 0;
  let y = 0;
  let rotateX = 0;
  let rotateY = 0;
  let rotateZ = 0;
  const p = local / Math.max(1, duration - 1);
  if (shot === 'D01') scale = mix(1.035, 1, frameAt(local, 0, 36));
  if (shot === 'D02') { rotateY = mix(6, 0, frameAt(local, 0, 48)); rotateX = mix(-2, 0, frameAt(local, 0, 48)); }
  if (shot === 'D05') { scale = mix(1.02, 1, frameAt(local, 0, 70)); y = mix(24, 0, frameAt(local, 0, 70)); }
  if (shot === 'D06') { x = mix(92, 0, frameAt(local, 0, 44)); scale = mix(1.08, 1, frameAt(local, 0, 44)); }
  if (shot === 'D07') { x = mix(115, 0, frameAt(local, 0, 42)); }
  if (shot === 'D08') { rotateY = mix(-3.5, 0, frameAt(local, 0, 34)); }
  if (shot === 'D14') { scale = mix(1.1, 1, frameAt(local, 0, 60)); x = mix(25, 0, frameAt(local, 0, 60)); }
  if (shot === 'D16') { scale = mix(1.08, 1, frameAt(local, 0, 45)); }
  if (shot === 'D18') { x = mix(60, 0, frameAt(local, 0, 48)); }
  if (shot === 'D20') { scale = mix(0.98, 1, frameAt(local, 0, 36)); }
  if (shot === 'D29') { scale = mix(1.035, 1, frameAt(local, 0, 108)); }
  if (shot === 'D30') { scale = mix(0.985, 1, p); }
  return {
    transform: `translate3d(${x}px,${y}px,0) perspective(2600px) rotateX(${rotateX}deg) rotateY(${rotateY}deg) rotateZ(${rotateZ}deg) scale(${scale})`,
    transformOrigin: '50% 50%',
    transformStyle: 'preserve-3d',
    width: '100%', height: '100%',
  };
}

const Subtitle: React.FC<{shotId: string; locale: Locale; local: number; duration: number; missing?: boolean}> = ({shotId, locale, local, duration, missing}) => {
  if (!['D09','D11','D14','D16','D19','D22','D23','D24','D28'].includes(shotId)) return null;
  const title = names[locale][shotId];
  if (shotId === 'D27' || shotId === 'D30') return null;
  let label = title;
  let y = 105;
  let align: React.CSSProperties['textAlign'] = 'center';
  let color = dark;
  let opacity = interpolate(local, [0, 12, duration - 12, duration], [0, 1, 1, 0], clamp);
  if (shotId === 'D11') { label = locale === 'zh-CN' ? '监管者选择器实录待补完整' : locale === 'en-US' ? 'Complete hunter-selector footage pending' : 'ハンター選択画面の撮影待ち'; y = 960; color = '#38404A'; }
  if (shotId === 'D09') { label = locale === 'zh-CN' ? '拼音检索 · 四名选手依次提交' : title; y = 86; }
  if (shotId === 'D14') { label = locale === 'zh-CN' ? '与游戏内一致的天赋特质选择' : title; y = 132; }
  if (shotId === 'D19') { label = locale === 'zh-CN' ? '全自动识别' : title; y = 94; }
  if (shotId === 'D22' || shotId === 'D23') {
    label = locale === 'zh-CN' ? `待替换实录素材 · ${shotId}` : `Footage to replace · ${shotId}`;
    y = 960; color = '#38404A';
  }
  if (shotId === 'D24' && missing) {
    label = locale === 'zh-CN' ? '该语言的动画编辑器实录待补' : locale === 'en-US' ? 'Localized animation-editor footage pending' : 'アニメーションエディターの撮影待ち';
    y = 960; color = '#38404A';
  }
  if (shotId === 'D28') {
    label = locale === 'zh-CN' ? '经典模式实录待更新' : locale === 'en-US' ? 'Classic-mode footage to be updated' : 'クラシックモード映像を更新予定';
    y = 968; color = '#38404A';
  }
  if (shotId === 'D16') { label = title; align = 'left'; y = 90; }
  return <div style={{position: 'absolute', left: '50%', top: y, transform: 'translateX(-50%)', color, opacity, fontSize: shotId === 'D28' || missing ? 22 : 29, fontWeight: 500, lineHeight: 1.2, letterSpacing: 0.2, whiteSpace: 'nowrap', textAlign: align, textShadow: '0 1px 0 rgba(255,255,255,.35)'}}>{label}</div>;
};

const PluginIcon: React.FC<{index: number; label: string; progress: number}> = ({index, label, progress}) => {
  const colors = ['#566A8A', '#6E7252', '#626B7B', '#775F7A'];
  const shapes = [
    <><circle cx="48" cy="48" r="29"/><path d="M48 26v23l17 10M41 8h14M76 17l8-8"/></>,
    <><path d="M23 12h38l18 18v62H23zM61 12v18h18M34 42h34M34 54h34M34 66h25"/><text x="48" y="88" textAnchor="middle" stroke="none" fill={colors[index]} fontSize="11" fontFamily="Segoe UI">JSON</text></>,
    <><rect x="16" y="22" width="64" height="45" rx="4"/><path d="m30 44 11 11 24-25M8 78h80M48 67v11"/></>,
    <><path d="m48 8 34 20v40L48 88 14 68V28zM14 28l34 21 34-21M48 49v39"/><path d="m31 18 34 21"/></>,
  ];
  const from = Math.round([0.38, 1.23, 2.08, 2.93][index] * 60);
  const enter = interpolate(progress, [from, from + 21], [0, 1], {...clamp, easing: ease});
  const settle = interpolate(progress, [from + 13, from + 43], [0, 1], {...clamp, easing: ease});
  const finalX = 270 + index * 460;
  const startX = 960;
  const x = mix(startX, finalX, settle);
  const y = mix(560, 494, settle);
  const size = mix(480, 300, settle);
  const opacity = Math.min(1, enter);
  const pop = mix(0.68, 1.06, enter) * (enter > 0.99 ? mix(1.06, 1, settle) : 1);
  return <>
    <div style={{position: 'absolute', left: x - size/2, top: y - size/2, width: size, height: size, opacity, transform: `scale(${pop})`, transformOrigin: 'center', color: colors[index]}}>
      <svg viewBox="0 0 96 96" width="100%" height="100%" fill="none" stroke="currentColor" strokeWidth="3.2" strokeLinecap="round" strokeLinejoin="round">{shapes[index]}</svg>
    </div>
    <div style={{position: 'absolute', left: x - 180, top: 740, width: 360, color: dark, textAlign: 'center', fontSize: 25, whiteSpace: 'nowrap', opacity: settle}}>{label}</div>
  </>;
};

function BrandEndcard({local, duration}: {local: number; duration: number}) {
  const alpha = interpolate(local, [0, 54, duration - 54, duration], [0, 1, 1, 0], clamp);
  const scale = mix(0.99, 1, frameAt(local, 0, duration));
  return <div style={{position: 'absolute', inset: 0, display: 'grid', placeContent: 'center', textAlign: 'center', color: dark, opacity: alpha, transform: `scale(${scale})`, transformOrigin: 'center'}}>
    <div style={{fontSize: 72, fontWeight: 500, letterSpacing: 0.2}}>neo-bpsys v3</div>
    <div style={{marginTop: 16, fontSize: 28, color: '#525B68'}}>bpsys.plfjy.top</div>
  </div>;
}

const MousePointer: React.FC<{points: NonNullable<MediaSegment['cursorPoints']>}> = ({points}) => {
  const frame = useCurrentFrame();
  if (!points.length) return null;
  let a = points[0];
  let b = points[points.length - 1];
  for (let i = 0; i < points.length - 1; i++) {
    if (frame >= points[i].frame && frame <= points[i + 1].frame) { a = points[i]; b = points[i + 1]; break; }
    if (frame < points[0].frame) { a = points[0]; b = points[0]; break; }
    if (frame > points[points.length - 1].frame) { a = points[points.length - 1]; b = a; break; }
  }
  const t = a === b ? 0 : (frame - a.frame) / Math.max(1, b.frame - a.frame);
  const x = mix(a.x, b.x, t) / Math.max(1, a.width);
  const y = mix(a.y, b.y, t) / Math.max(1, a.height);
  const down = a.buttons !== 0 || b.buttons !== 0;
  return <div style={{position: 'absolute', left: `${x * 100}%`, top: `${y * 100}%`, width: 29, height: 38, pointerEvents: 'none', transform: down ? 'scale(.91)' : 'none', transformOrigin: 'top left', filter: 'drop-shadow(0 1px 1px rgba(0,0,0,.55))', zIndex: 999}}>
    <svg viewBox="0 0 24 32" width="100%" height="100%" aria-hidden="true"><path d="M2 1.5v25l6.3-6.1 4.1 9.1 4-1.8-4.2-8.7h8.4z" fill="#fff" stroke="#17191d" strokeWidth="1.55" strokeLinejoin="round"/></svg>
  </div>;
};

function focusVideoStyle(shotId: string, segment: MediaSegment, box: Box, frame: number): React.CSSProperties {
  if (shotId !== 'D09' || segment.role !== 'search-and-submit' || !segment.cursorPoints?.length) return {position: 'absolute', inset: 0};
  const segmentFrame = frame - segment.startFrame;
  const target = segment.cursorPoints.reduce((best, point) => Math.abs(point.frame - 15) < Math.abs(best.frame - 15) ? point : best, segment.cursorPoints[0]);
  const fx = Math.max(0.08, Math.min(0.92, target.x / Math.max(1, target.width)));
  const fy = Math.max(0.08, Math.min(0.92, target.y / Math.max(1, target.height)));
  const zoom = 1.16;
  const settle = interpolate(segmentFrame, [4, 20], [0, 1], {...clamp, easing: ease});
  const dx = (960 - (box.x + fx * box.w)) * settle;
  const dy = (540 - (box.y + fy * box.h)) * settle;
  return {
    position: 'absolute', inset: 0, overflow: 'hidden',
    transform: `translate3d(${dx}px,${dy}px,0) scale(${mix(1, zoom, settle)})`,
    transformOrigin: `${fx * 100}% ${fy * 100}%`,
  };
}

function MechTransition() {
  return <Sequence from={1470} durationInFrames={180} name="D12–D13 · approved mechanic transition">
    <OffthreadVideo src={staticFile('generated/mechanic-light/transition-D12-D13-1920x1080-60.mp4')} muted style={{width: '100%', height: '100%', objectFit: 'fill'}} />
  </Sequence>;
}

export const PromoV14: React.FC<{locale: Locale}> = ({locale}) => {
  const frame = useCurrentFrame();
  const shot = shots.find(s => frame >= s.startFrame && frame < s.endFrameExclusive) || shots[shots.length - 1];
  const local = frame - shot.startFrame;
  const duration = shot.endFrameExclusive - shot.startFrame;
  const tracks = shot.localeTracks?.[locale]?.sourceTracks || [];
  const missing = tracks.length === 0;

  return <AbsoluteFill style={{background: bg, color: dark, overflow: 'hidden', fontFamily: 'Microsoft YaHei, Segoe UI, sans-serif'}}>
    <AbsoluteFill style={{background: 'linear-gradient(135deg, rgba(255,255,255,.18), transparent 46%), radial-gradient(ellipse at 67% 86%, rgba(255,255,255,.1), transparent 55%)'}} />
    <AbsoluteFill style={{perspective: 2600, perspectiveOrigin: '50% 50%'}}>
      <AbsoluteFill style={cameraFor(shot.id, local, duration)}>
        {shot.id === 'D12' || shot.id === 'D13' ? <MechTransition /> : null}
        {shot.id === 'D27' ? <>
          {['比赛计时', '制作队伍 JSON', '后台保持游戏运行', '自定义 3D 画面'].map((_, i) => <PluginIcon key={i} index={i} label={locale === 'zh-CN' ? ['比赛计时','制作队伍 JSON','后台保持游戏运行','自定义 3D 画面'][i] : locale === 'en-US' ? ['Match timing','Team JSON','Keep the game running','Custom 3D display'][i] : ['大会タイマー','チームJSON','ゲームを継続','カスタム3D画面'][i]} progress={local} />)}
        </> : null}
        {shot.id === 'D30' ? <BrandEndcard local={local} duration={duration} /> : null}
        {tracks.map((track, ti) => {
          const segments: MediaSegment[] = (track as unknown as {segments?: MediaSegment[]}).segments || [];
          return segments.map((segment, si) => {
            const from = shot.startFrame + segment.startFrame;
            const frames = Math.max(1, segment.endFrame - segment.startFrame);
            const box = boxFor(shot.id, segment.role, segment.nativeSize);
            const size = scaleForNative(box, segment.nativeSize);
            const angle = shot.id === 'D02' ? interpolate(local, [0, 48], [5, 0], clamp) : 0;
            const reveal = shot.id === 'D04' ? frameAt(local, segment.startFrame, segment.startFrame + 28) : 1;
            const alpha = shot.id === 'D04' ? reveal : 1;
            const style: React.CSSProperties = segment.nativeSize[0] > 0 ? {
              ...size,
              position: 'absolute',
              zIndex: box.z || 1,
              opacity: alpha,
              transform: `rotateY(${angle}deg) translateZ(${box.z || 0}px)`,
              transformOrigin: 'center',
              boxShadow: '0 22px 52px rgba(36,43,54,.17)',
              overflow: 'hidden',
            } : {position: 'absolute', left: box.x, top: box.y, width: box.w, height: box.h, zIndex: box.z || 1};
            const src = staticFile(segment.asset);
            if (/\.(png|jpe?g)$/i.test(segment.asset)) return <Sequence key={`${ti}-${si}`} from={from} durationInFrames={frames} name={`${shot.id} ${segment.role}`}>
              <Img src={src} style={{...style, width: '100%', height: '100%', objectFit: 'contain'}} />
            </Sequence>;
            const playbackRate = Math.max(0.15, Math.min(4, segment.sourceFrames / frames));
            return <Sequence key={`${ti}-${si}`} from={from} durationInFrames={frames} name={`${shot.id} ${segment.role}`}>
              <div style={{...style, position: 'absolute', overflow: 'hidden'}}>
                <div style={focusVideoStyle(shot.id, segment, box, local)}>
                  <OffthreadVideo src={src} muted transparent={segment.alpha} playbackRate={playbackRate} style={{position: 'absolute', inset: 0, width: '100%', height: '100%', objectFit: 'contain'}} />
                  {segment.cursorPoints?.length ? <MousePointer points={segment.cursorPoints} /> : null}
                </div>
              </div>
            </Sequence>;
          });
        })}
        {shot.id !== 'D12' && shot.id !== 'D13' && shot.id !== 'D27' && shot.id !== 'D30' ? <Subtitle shotId={shot.id} locale={locale} local={local} duration={duration} missing={missing || (shot.id === 'D24' && locale !== 'zh-CN')} /> : null}
        {missing && !['D22','D23','D27','D30'].includes(shot.id) ? <div style={{position: 'absolute', left: '50%', top: '55%', transform: 'translate(-50%,-50%)', fontSize: 24, color: '#424B58', textAlign: 'center'}}>{shot.id === 'D28' ? '' : locale === 'zh-CN' ? '实录素材接口 · 待替换' : locale === 'en-US' ? 'Footage slot · replace when available' : '実写素材の差し替え予定'}</div> : null}
      </AbsoluteFill>
    </AbsoluteFill>
    <Sequence from={0} durationInFrames={5761} name="Destination · candidate mix">
      <Audio src={staticFile('generated/Destination-v3-recommended.mp3')} volume={0.72} />
    </Sequence>
  </AbsoluteFill>;
};
