import React from 'react';
import {AbsoluteFill, Img, staticFile, useCurrentFrame} from 'remotion';

/**
 * Lossless, deterministic bridge into the production Remotion project.
 * Copy generated frames/ to public/v14-mechanic/frames (do not commit art).
 * Composition: 1920x1080, fps=60, durationInFrames=180.
 * Review: durationInFrames=384 and firstMasterFrame=1440.
 * Camera/layer edits live in scene.json; render.py --review --png regenerates.
 */
export const MechanicTransitionV14: React.FC<{
  firstMasterFrame?: number;
  frameRoot?: string;
}> = ({firstMasterFrame = 1470, frameRoot = 'v14-mechanic/frames'}) => {
  const frame = useCurrentFrame() + firstMasterFrame;
  const path = `${frameRoot}/${String(frame).padStart(4, '0')}.png`;
  return (
    <AbsoluteFill>
      <Img src={staticFile(path)} style={{width: '100%', height: '100%'}} />
    </AbsoluteFill>
  );
};
