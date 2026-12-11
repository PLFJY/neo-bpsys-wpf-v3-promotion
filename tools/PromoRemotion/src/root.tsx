import React from 'react';
import {Composition} from 'remotion';
import {PromoV14} from './show';

export const Root: React.FC = () => (
  <Composition
    id="PromoV14"
    component={PromoV14}
    width={1920}
    height={1080}
    fps={60}
    durationInFrames={5761}
    defaultProps={{locale: 'zh-CN'}}
  />
);
