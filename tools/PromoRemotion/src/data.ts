import shotList from '../../../planning/ShotList.json';
import generatedAssets from './generatedAssets.json';

export type Locale = 'zh-CN' | 'en-US' | 'ja-JP';
export type MediaSegment = {
  asset: string;
  startFrame: number;
  endFrame: number;
  nativeSize: [number, number];
  role: string;
  alpha: boolean;
  sourcePath: string;
  sourceIn: number;
  sourceOut: number;
  sourceFrames: number;
  cursorPoints?: Array<{frame: number; x: number; y: number; width: number; height: number; buttons: number}>;
};
export type Shot = {
  id: string;
  chapter: string;
  title: string;
  startFrame: number;
  endFrameExclusive: number;
  onScreenText?: Array<{text?: string; locale?: Record<string, string>; startSeconds?: number; endSeconds?: number; x?: number; y?: number}>;
  localeTracks: Record<Locale, {status: string; sourceTracks: Array<{role: string; segments: MediaSegment[]}>; note?: string}>;
};
export const shots = (shotList as unknown as {shots: Shot[]}).shots;

type GeneratedSegment = MediaSegment & {trackIndex: number; segmentIndex: number};
const generated = generatedAssets as unknown as {locale: Locale; clips: Record<string, GeneratedSegment[]>};
for (const shot of shots) {
  for (const loc of ['zh-CN', 'en-US', 'ja-JP'] as const) {
    const localeTrack = shot.localeTracks[loc];
    if (!localeTrack) continue;
    localeTrack.sourceTracks = [];
    if (loc !== generated.locale) continue;
    const rows = generated.clips[shot.id] || [];
    const byIndex = new Map<number, {role: string; segments: MediaSegment[]}>();
    for (const segment of rows) {
      const group = byIndex.get(segment.trackIndex) || {role: segment.role, segments: []};
      group.segments.push(segment);
      byIndex.set(segment.trackIndex, group);
    }
    localeTrack.sourceTracks = [...byIndex.values()] as unknown as typeof localeTrack.sourceTracks;
  }
}

export const names: Record<Locale, Record<string, string>> = {
  'zh-CN': {
    D01: '赛事配置', D02: '导入队伍信息', D03: '调整队伍主题色', D04: '管理上场选手',
    D05: '地图 BP', D06: '角色 BP', D07: '对局引导', D08: '当前与全局禁用', D09: '搜索并提交角色',
    D10: '角色进入 BP 前台', D11: '监管者待选', D12: '角色立绘浮起', D13: '跨越至过场画面',
    D14: '天赋与特质选择', D15: '更新比分', D16: '智慧 BP', D17: '识别游戏状态', D18: '自动应用 BP',
    D19: '赛后数据识别', D20: '打开前台设计器', D21: '自由布局', D22: '修改属性字号',
    D23: '调整图层顺序', D24: '动画编辑器', D25: '管理布局包', D26: '切换三套布局',
    D27: '插件生态', D28: '经典模式', D29: '完整赛事前台', D30: 'neo-bpsys v3',
  },
  'en-US': {
    D01: 'Match setup', D02: 'Import team data', D03: 'Change team color', D04: 'Manage lineup',
    D05: 'Map BP', D06: 'Character BP', D07: 'Match guidance', D08: 'Current and global bans', D09: 'Search and pick',
    D10: 'Character selection', D11: 'Hunter selection', D12: 'Character lift', D13: 'Move into cutscene',
    D14: 'Talents and traits', D15: 'Update score', D16: 'Smart BP', D17: 'Recognize game state', D18: 'Apply BP automatically',
    D19: 'Post-match recognition', D20: 'Open the front-end designer', D21: 'Free layout', D22: 'Edit text size',
    D23: 'Reorder layers', D24: 'Animation editor', D25: 'Manage layout packages', D26: 'Switch layouts',
    D27: 'Plugin ecosystem', D28: 'Classic mode', D29: 'Full tournament display', D30: 'neo-bpsys v3',
  },
  'ja-JP': {
    D01: '大会設定', D02: 'チーム情報を読み込む', D03: 'チームカラーを変更', D04: '出場選手を管理',
    D05: 'マップBP', D06: 'キャラクターBP', D07: '対戦ガイド', D08: '現在と全体のBAN', D09: '検索して選択',
    D10: 'キャラクター選択', D11: 'ハンター選択', D12: '立ち絵を浮かせる', D13: 'カットシーンへ移動',
    D14: '人格と補助特質', D15: 'スコアを更新', D16: 'スマートBP', D17: 'ゲーム状態を認識', D18: 'BPを自動適用',
    D19: '試合後データの認識', D20: 'フロントエンドデザイナー', D21: '自由配置', D22: '文字サイズを編集',
    D23: 'レイヤー順を調整', D24: 'アニメーションエディター', D25: 'レイアウトパッケージ', D26: 'レイアウトを切り替え',
    D27: 'プラグイン', D28: 'クラシックモード', D29: '大会画面', D30: 'neo-bpsys v3',
  },
};
