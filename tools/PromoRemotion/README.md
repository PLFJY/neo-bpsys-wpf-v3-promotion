# neo-bpsys v3 · Remotion production

This is the editable V14 production master: 1920×1080, 60 fps, 5,761 frames, D01–D30. It reads the three locale timelines in `planning/ShotList.json`; composition and frame-based moves live in `src/show.tsx`. The shared window placement rules are in `boxFor()`, shot camera keys in `cameraFor()`, and localized labels in `src/data.ts`.

## Run on Windows

From this directory:

```powershell
npm ci
py -3.14 -m venv ..\..\.capture\promo-render-python
..\..\.capture\promo-render-python\Scripts\python.exe -m pip install -r ..\MechanicTransitionV14\requirements.txt
npm run prepare:zh
npm run studio
```

`prepare:zh` extracts only the selected Chinese source ranges, converts the WGC clips to frame-addressable H.264 or alpha-preserving ProRes 4444, maps the cursor sidecars, copies the EDL music candidate, and renders the approved D12–D13 mechanic animation on the light background. Original recordings are read in place and never overwritten. Generated media stays under this tool's ignored `public/generated/` and `.capture/` folders.

Render the complete Chinese director review with the candidate music:

```powershell
npm run render:zh
```

The review file is `.capture/delivery/promo-remotion/neo-bpsys-v3-zh-CN-review.mp4`. `render:en` and `render:ja` use the same frame ranges and motion with the en-US and ja-JP `localeTracks` and text, and run their matching media preparation before rendering. `prepare:en` or `prepare:ja` can also be run before opening Studio to inspect those tracks.

## Review notes

- The render keeps the approved D12–D13 camera, character geometry, registered endpoints, occlusion, crop and shadow from `tools/MechanicTransitionV14/scene.json`. Its light-theme palette is isolated in `production-light.json`; the earlier sample remains intact.
- The corrected Chinese D14 take starts at BASE 7.000 s / FRONT 5.2511119 s to preserve the actual event offset.
- D11 uses the verified MRC/Gr lineup clip and visibly marks the missing full hunter selector recording. D22–D23 show replaceable footage markers, D24 EN/JA is marked for localized pickup, D28 holds its V14 slot for replacement footage, and D27/D30 are post-production vector/text layers.
- The director HTML was read as the V14 visual reference. Its local file URL was blocked by the browser security policy in this session, so this production uses the approved machine timeline, shot list, motion notes and accepted mechanic implementation; the HTML player itself was not run here.
- `production-light.json`, `scene.json`, and editable source components are the main adjustments. Timeline boundaries stay in `planning/legacy/director-v14-mrc-timeline.json` and `planning/ShotList.json`.
