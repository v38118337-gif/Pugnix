# STRIKON Mobile — Implementation Master Plan

## Objective
Deliver a useful mobile boxing coach that uses a phone camera to observe movement, guide drills, identify recurring technical patterns, and track progress. Be explicit about what monocular video can and cannot measure.

## MVP scope
- Unity app for Android and iOS.
- On-device camera capture and pose estimation.
- Guided camera setup and calibration.
- Full-body pose visualization.
- Orthodox/southpaw/switch stance management.
- Reliable first punch workflow: jab movement detection, with technique feedback evaluated separately.
- One-at-a-time drill cues and non-obstructive feedback.
- Conservative initial movement assessment.
- Local athlete profile, session history, and progress summaries.
- Brazilian Portuguese first; localization-ready architecture.

## Out of scope
Kinect, external cameras, smart gloves, sensor clothing, smart bags, multi-sensor rooms, cloud accounts, social features, subscriptions, video upload, medical diagnosis, muscle-mass measurement, force/power measurement, and full 3D avatar animation before the core loop is stable.

## Target architecture
Keep responsibilities separated:
- Runtime/Core: domain types, session state, configuration, events.
- Runtime/Camera: permissions, device selection, orientation, preview.
- Runtime/Pose: pose interface, landmark schema, coordinate transforms, inference adapter, smoothing.
- Runtime/Analysis: stance, motion segmentation, punch candidates, technique checks, confidence.
- Runtime/Training: drills, cue scheduler, state machine, cooldown, lifecycle.
- Runtime/Assessment: guided frontal/side assessment, baseline, report.
- Runtime/Presentation: screens, skeleton overlay, non-blocking HUD, accessibility.
- Runtime/Persistence: local profile and session history.
- Tests/EditMode and Tests/PlayMode: deterministic tests.

Adapt existing code rather than duplicating it.

## Phases and exit criteria

### Phase 0 — Unity project integrity
Inspect existing work; establish a complete Unity project and exact editor version; configure package manifest, assembly definitions, scenes, build settings, platform settings, and CI where practical. Exit: project opens without missing scripts/packages and baseline test report exists.

### Phase 1 — Mobile shell and camera
Build functional onboarding, camera setup, calibration, home, training, assessment, history, and settings screens. Handle permission denial/retry, front/back camera, orientation, aspect ratio, mirror preview versus anatomical coordinates, pause/resume, and framing. Exit: camera lifecycle paths tested.

### Phase 2 — Real pose inference
Compare maintained options for Unity mobile. Verify official documentation, license, support, model provenance, ARM64, Android/iOS compatibility, latency, memory, and thermal impact. Choose one provider behind IPoseSource. Normalize full-body landmarks, timestamps, confidence, coordinate spaces; handle dropped/stale frames and occlusion; draw skeleton overlay. Exit: real on-device inference produces correctly mapped timestamped landmarks. Mocks remain test-only.

### Phase 3 — Calibration and stance
Guided front-view calibration and optional side-view assessment; explain phone repositioning. Verify visibility. Keep anatomical identity separate from screen coordinates and preview mirroring. User explicitly selects/confirms stance; support switch with quick toggle. Exit: tests prove mirror invariance and correct lead/rear mapping.

### Phase 4 — Motion analysis and jab
Replace screen-x-only heuristics with body-relative geometry, normalized distances, temporal windows, and explicit 2D limitations. Segment preparation, extension, peak, retraction, and guard recovery where supported. Reject low-confidence, occluded, stale, out-of-frame, and implausible data. Add smoothing, debounce, cooldown, duplicate suppression, and reset on stance/tracking changes. Separate movement event from technique score. Exit: tests cover both stances/hands, mirroring, body proportions, dropped frames, jitter, occlusion, and repeated punches.

### Phase 5 — Training engine and UX
Explicit states: Idle, Preparing, AwaitingAction, TrackingAction, Feedback, Paused, Completed, Error. Exactly one cue active. Add cooldown, duplicate suppression, timeout, pause/resume, cancellation. Never cover athlete or target. Support configurable visual/audio/haptic feedback. Exit: stress tests prove no simultaneous cues and no stale cues after pause/stop/restart.

### Phase 6 — Initial assessment
Measure only supported observations: visible joint angles/trajectories, range-of-motion proxies, consistency, timing, left/right differences, balance proxies, and changes across repeated sessions. Label each result Observed, Estimated, Insufficient data, or Not measurable by phone camera. Show sample count, camera angle, confidence. Never estimate muscle mass, strength, punch force/power, body fat, cardiovascular fitness, injury, or diagnosis. Exit: conservative reproducible reports with tests for missing data.

### Phase 7 — Local progress
Persist profile, stance preference, calibration metadata, sessions, drills, and trends locally. Use schema versioning and migrations. Do not store raw video by default. Exit: offline history, migrations, and corruption handling tested.

### Phase 8 — Quality and release
Test representative Android/iPhone devices when available. Record FPS, inference latency, dropped frames, memory, battery, thermals, and startup reliability. Add accessibility, PT-BR, privacy disclosures, licenses, and store checklist. Exit: reproducible Android build and iOS workflow, QA evidence, and known limitations.

## Acceptance principles
Correctness over feature count. Uncertainty is a valid result. No fake production data. No overlapping cues. Local-first privacy. Claims must be supported by measurable evidence.


## Protocolo transversal — continuidade
Todas as fases devem manter CONTINUIDADE.md atualizado. A continuidade não é uma fase opcional: deve acontecer durante todo o ciclo. No início de cada sessão, ler o arquivo e reconciliar com Git. Após cada etapa, registrar evidências, testes, commit e próxima ação. Antes de parar ou quando houver risco de perda de contexto, criar checkpoint. Em caso de reinício, retomar pelo arquivo e validar o estado real, sem depender do histórico do chat.
