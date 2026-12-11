import fs from 'node:fs';
import path from 'node:path';
import {spawnSync} from 'node:child_process';
import {fileURLToPath} from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const project = path.resolve(here, '..');
const root = path.resolve(project, '../..');
const publicDir = path.join(project, 'public', 'generated');
const shotList = JSON.parse(fs.readFileSync(path.join(root, 'planning', 'ShotList.json'), 'utf8'));
const locale = process.argv[2] || 'zh-CN';
if (!['zh-CN', 'en-US', 'ja-JP'].includes(locale)) throw new Error(`Unknown locale: ${locale}`);
const ffmpeg = process.env.FFMPEG_PATH || 'ffmpeg';
const ffprobe = process.env.FFPROBE_PATH || 'ffprobe';
const tmpDir = path.join(root, '.capture', 'remotion-work');
fs.mkdirSync(publicDir, {recursive: true});
fs.mkdirSync(tmpDir, {recursive: true});

const probes = (file) => {
  const p = spawnSync(ffprobe, ['-v', 'error', '-select_streams', 'v:0', '-show_entries', 'stream=width,height,pix_fmt', '-of', 'json', file], {encoding: 'utf8'});
  if (p.status !== 0) throw new Error(`ffprobe failed for ${file}: ${p.stderr}`);
  return JSON.parse(p.stdout).streams?.[0] || null;
};
const key = (shot, track, segment) => `${locale}/${shot}-track${track}-segment${segment}`;
const duration = (s) => Math.max(0, s.sourceOutSeconds - s.sourceInSeconds);

function resolvedSegments(track) {
  const raw = track.segments?.length ? track.segments : [{sourceInSeconds: track.sourceInSeconds, sourceOutSeconds: track.sourceOutSeconds}];
  return raw.filter(s => Number.isFinite(s.sourceInSeconds) && Number.isFinite(s.sourceOutSeconds) && s.sourceOutSeconds > s.sourceInSeconds);
}
function plan(shot) {
  const rows = shot.localeTracks?.[locale]?.sourceTracks || [];
  const totals = new Map();
  rows.forEach(r => totals.set(r.role, (totals.get(r.role) || 0) + 1));
  const cursors = new Map();
  const roleSeen = new Map();
  const result = [];
  rows.forEach((track, ti) => {
    const native = track.nativeSize || [1440, 810];
    const groupDur = shot.durationFrames / (totals.get(track.role) || 1);
    const groupStart = (roleSeen.get(track.role) || 0) * groupDur;
    roleSeen.set(track.role, (roleSeen.get(track.role) || 0) + 1);
    const segs = resolvedSegments(track);
    let autoFrame = groupStart;
    for (let si = 0; si < segs.length; si++) {
      const s = segs[si];
      const sourceIn = s.sourceInSeconds;
      const sourceOut = s.sourceOutSeconds;
      const hasTimeline = Number.isFinite(s.timelineInSeconds) && Number.isFinite(s.timelineOutSeconds);
      const from = hasTimeline ? Math.round(s.timelineInSeconds * 60) : Math.round(autoFrame);
      const to = hasTimeline ? Math.round(s.timelineOutSeconds * 60) : Math.round(groupStart + groupDur * (si + 1) / segs.length);
      autoFrame = to;
      const startFrame = Math.max(0, from);
      const endFrame = Math.min(shot.durationFrames, Math.max(startFrame + 1, to));
      if (endFrame <= startFrame) continue;
      const sidecar = track.cursor ? path.resolve(root, 'planning', track.cursor) : null;
      let cursorPoints = [];
      if (sidecar && fs.existsSync(sidecar)) {
        const cursor = JSON.parse(fs.readFileSync(sidecar, 'utf8'));
        cursorPoints = (cursor.samples || []).filter(p => p.insideTarget && Number.isFinite(p.mediaSeconds) && p.mediaSeconds >= sourceIn && p.mediaSeconds <= sourceOut)
          .map(p => {
            const crop = shot.id === 'D01' ? [665, 294] : [0, 0];
            return {frame: Math.min(endFrame - startFrame - 1, Math.max(0, Math.round((p.mediaSeconds - sourceIn) / Math.max(.001, sourceOut - sourceIn) * (endFrame - startFrame)))),
              x: (p.capture?.x ?? p.screen?.x ?? 0) - crop[0], y: (p.capture?.y ?? p.screen?.y ?? 0) - crop[1],
              width: shot.id === 'D01' ? 620 : p.capture?.width ?? native[0], height: shot.id === 'D01' ? 492 : p.capture?.height ?? native[1], buttons: p.buttons || 0};
          });
      }
      result.push({shot: shot.id, trackIndex: ti, segmentIndex: si, role: track.role, sourcePath: track.path,
        sourceIn, sourceOut, sourceFrames: Math.max(1, Math.round((sourceOut - sourceIn) * 60)),
        startFrame, endFrame, nativeSize: native, alpha: false, asset: '', cursorPoints});
    }
  });
  return result;
}

function run(args) {
  const p = spawnSync(args[0], args.slice(1), {stdio: 'inherit', cwd: root, windowsHide: true});
  if (p.status !== 0) throw new Error(`${args[0]} exited with ${p.status}`);
}

const media = [];
for (const shot of shotList.shots) {
  if (shot.id === 'D28') {
    console.log(`${shot.id}: held for replacement footage (product issue noted in production brief)`);
    continue;
  }
  const rows = plan(shot);
  const localeInfo = shot.localeTracks?.[locale];
  if (!rows.length) {
    if (localeInfo) console.log(`${shot.id}: no footage (${localeInfo.status})`);
    continue;
  }
  for (const item of rows) {
    const source = path.resolve(root, 'planning', item.sourcePath);
    if (!fs.existsSync(source)) {
      console.warn(`${shot.id}: missing ${item.sourcePath}`);
      continue;
    }
    const probe = probes(source);
    if (!probe) {
      const ext = path.extname(source).toLowerCase();
      if (!['.png', '.jpg', '.jpeg'].includes(ext)) continue;
      const rel = `generated/${key(item.shot, item.trackIndex, item.segmentIndex)}${ext}`;
      item.asset = rel;
      item.nativeSize = [0, 0];
      const out = path.join(project, 'public', rel);
      fs.mkdirSync(path.dirname(out), {recursive: true});
      if (!fs.existsSync(out)) fs.copyFileSync(source, out);
      continue;
    }
    item.nativeSize = [probe.width, probe.height];
    if (item.shot === 'D01') item.nativeSize = [620, 492];
    item.alpha = /^(bgra|rgba|yuva|gbrap)/i.test(probe.pix_fmt || '');
    const ext = item.alpha ? '.mov' : '.mp4';
    const suffix = item.shot === 'D01' ? '-window' : '';
    const rel = `generated/${key(item.shot, item.trackIndex, item.segmentIndex)}${suffix}${ext}`;
    item.asset = rel;
    const out = path.join(project, 'public', rel);
    fs.mkdirSync(path.dirname(out), {recursive: true});
    if (fs.existsSync(out) && fs.statSync(out).mtimeMs >= fs.statSync(source).mtimeMs) {
      console.log(`${shot.id} ${item.role}: cached`);
      continue;
    }
    const temp = path.join(tmpDir, `${path.basename(out)}.partial${ext}`);
    const start = String(item.sourceIn);
    const length = String(item.sourceOut - item.sourceIn);
    const filter = item.shot === 'D01' ? 'crop=620:492:665:294,fps=60' : item.alpha ? 'fps=60,format=yuva444p10le' : 'fps=60';
    const common = ['-hide_banner', '-loglevel', 'error', '-y', '-ss', start, '-i', source, '-t', length, '-an', '-vf', filter, '-vsync', 'cfr'];
    const codec = item.alpha
      ? ['-c:v', 'prores_ks', '-profile:v', '4', '-alpha_bits', '16', '-pix_fmt', 'yuva444p10le']
      : ['-c:v', 'libx264', '-preset', 'veryfast', '-crf', '16', '-pix_fmt', 'yuv420p', '-movflags', '+faststart'];
    console.log(`${shot.id} ${item.role}: ${item.sourceIn.toFixed(3)}–${item.sourceOut.toFixed(3)}s → ${rel}`);
    run([ffmpeg, ...common, ...codec, temp]);
    fs.renameSync(temp, out);
  }
  media.push({shot: shot.id, segments: rows});
}

const musicCandidates = [
  path.join(root, '.capture', 'music-review', 'Destination-v3-recommended.mp3'),
  path.join(root, 'iMeiden - Destination.mp3'),
];
const music = musicCandidates.find(fs.existsSync);
if (music) {
  const out = path.join(publicDir, 'Destination-v3-recommended.mp3');
  fs.copyFileSync(music, out);
  console.log(`Music: ${path.relative(root, music)}`);
} else console.warn('Music source not found; review render will be silent.');

const audit = {
  schemaVersion: 1, locale, fps: 60, canvas: [1920, 1080], durationFrames: 5761,
  source: 'planning/ShotList.json#localeTracks', generatedAt: new Date().toISOString(),
  clips: media, gaps: shotList.shots.filter(s => !plan(s).length).map(s => ({shot: s.id, status: s.localeTracks?.[locale]?.status || 'postproduction'})),
};
fs.writeFileSync(path.join(tmpDir, `media-manifest-${locale}.json`), JSON.stringify(audit, null, 2));
const assetObject = {locale, clips: Object.fromEntries(media.map(m => [m.shot, m.segments]))};
fs.writeFileSync(path.join(project, 'src', 'generatedAssets.json'), JSON.stringify(assetObject, null, 2));

const transitionDir = path.join(root, '.capture', 'delivery', 'promo-remotion', 'mechanic-light');
const transition = path.join(transitionDir, 'transition-D12-D13-1920x1080-60.mp4');
const transitionRenderer = path.join(root, 'tools', 'MechanicTransitionV14', 'render.py');
const transitionTheme = path.join(root, 'tools', 'MechanicTransitionV14', 'production-light.json');
if (!fs.existsSync(transition) || fs.statSync(transitionRenderer).mtimeMs > fs.statSync(transition).mtimeMs || fs.statSync(transitionTheme).mtimeMs > fs.statSync(transition).mtimeMs) {
  fs.mkdirSync(transitionDir, {recursive: true});
  const venvPython = path.join(root, '.capture', 'promo-render-python', 'Scripts', 'python.exe');
  const python = process.env.PROMO_PYTHON || (fs.existsSync(venvPython) ? venvPython : 'python');
  run([python, transitionRenderer, '--theme-json', transitionTheme, '--output-dir', transitionDir]);
}
const transitionAsset = path.join(publicDir, 'mechanic-light', path.basename(transition));
fs.mkdirSync(path.dirname(transitionAsset), {recursive: true});
if (!fs.existsSync(transitionAsset) || fs.statSync(transition).mtimeMs > fs.statSync(transitionAsset).mtimeMs) fs.copyFileSync(transition, transitionAsset);
console.log(`Prepared ${media.reduce((n, m) => n + m.segments.length, 0)} clips for ${locale}.`);
