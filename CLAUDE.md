# STRIKON — Claude Code Project Instructions

## Mission
Build STRIKON Mobile into a real, testable Android and iOS boxing-training application. Work directly in this repository. Do not stop at plans, mockups, pseudocode, or placeholder interfaces.

## Product decisions
- Product name: STRIKON (provisional); repository: Pugnix.
- Platforms: Android and iOS.
- Current priority: mobile app only. Kinect, external cameras, smart gloves, sensor clothing, smart bags, and multi-sensor rooms are future extensions, not MVP dependencies.
- User stance: switch. The athlete can alternate between orthodox and southpaw. Never assume one permanent stance.
- Camera workflow: guided frontal setup as the primary training view; guided side-view assessment as a complementary, separately calibrated assessment. A single phone can be repositioned between assessments.
- Privacy: process camera frames on-device by default. Never upload or persist raw video without explicit consent and a clear user-facing explanation.
- A phone camera cannot directly measure muscle mass, force, power, body-fat percentage, cardiovascular fitness, or diagnose injuries/medical conditions.

## Mandatory working rules
1. Inspect the whole repository, Git status, current branch, README, Documentation, runtime code, tests, Unity version, and build configuration. Preserve existing work.
2. Create a concise implementation checklist and execute it. Do not return only a plan.
3. Work in coherent commits. Use a feature branch and pull request when possible. Never force-push, rewrite history, delete user work, or commit secrets.
4. Never claim a feature works unless implemented and verified. Never invent test results, device tests, model accuracy, benchmarks, or store readiness.
5. Run available static checks and automated tests after meaningful changes. Fix failures. If Unity, Android SDK, Xcode, hardware, credentials, or a model asset is unavailable, implement everything possible and document exact remaining validation.
6. Do not silently add paid services, analytics, cloud APIs, telemetry, accounts, or video uploads. Prefer local-first operation and free/open-source dependencies with compatible licenses.
7. Verify maintenance status, official documentation, license, supported Unity version, Android/iOS support, ARM64 support, and runtime requirements of every vision dependency before integrating it. Do not download arbitrary binaries or commit large model files without provenance and license checks.
8. Do not use fake pose data, prerecorded results, hardcoded scores, or simulated detections in production paths. Mocks are test-only.
9. Separate camera capture, pose inference, landmark normalization, motion analysis, coaching, UI, and persistence behind clear interfaces.
10. Keep anatomical left/right independent from screen coordinates and preview mirroring.
11. Support orthodox, southpaw, and switch. Track active stance explicitly; do not flip stance from one ambiguous frame.
12. Separate movement recognition from technique evaluation. Use confidence, temporal validation, cooldowns, and one active drill cue at a time.
13. Never show overlapping or impossible simultaneous target commands. Feedback must not cover athlete, target, or camera preview.
14. Calibration must be conservative. Show confidence and sample count; insufficient data is a valid result.
15. Avoid medical claims. Include safe warm-up and stop guidance; do not diagnose.
16. Update README, architecture, roadmap, decisions, QA matrix, privacy notes, and changelog as needed.
17. End with an honest report: implemented features, changed files, commands/tests and exact outcomes, limitations, device checks, and blockers.

## Definition of done
- Reproducible Unity project with exact editor version and dependencies documented.
- Android build succeeds; iOS build workflow is verified on macOS/Xcode or precisely marked blocked if unavailable.
- Camera permissions, preview, orientation, mirroring, lifecycle, pause/resume, and denial paths are handled.
- Real on-device pose inference is connected, or exact blocker and tested adapter instructions are documented. No fake production provider.
- Full-body landmarks and confidence are normalized and visualized.
- Frontal and side-view calibration explain distance, height, framing, lighting, and visibility.
- Orthodox, southpaw, and switch workflows work; anatomical hands remain correct with mirrored preview.
- Jab detection handles low confidence, occlusion, jitter, stale frames, and duplicate events. Candidate detection is not a validated technique score.
- Training has a state machine, one active cue, cooldown/debounce, cancellation, and non-obstructive feedback.
- Initial assessment reports only supported measurements and marks unknowns.
- Local history works offline.
- Automated tests cover geometry, handedness, stance, temporal detection, confidence, mirroring, cue sequencing, calibration, and persistence.
- No critical compile errors or failing automated tests remain.
- Unverified physical-device behavior is explicitly listed.

## Autonomous execution
Continue through the checklist without asking approval for routine decisions. Make reversible decisions and document them. Ask only for genuinely blocking decisions, purchases/accounts/secrets, scope changes, or destructive risks. Do not stop after one phase. If blocked by hardware, credentials, macOS, license, or tools, complete independent work and provide exact external steps.


## Mandatory continuity protocol
- CONTINUIDADE.md is the authoritative handoff log. Read it at the start of every session before making changes.
- Update it before long or risky tasks, after each meaningful phase, after tests and commits, and before stopping, context compaction, session limits, or suspected interruption.
- Record the real branch, latest verified commit SHA, working-tree status, current phase, completed and in-progress work, changed files, exact commands/tests and outcomes, blockers, decisions, and one precise next action.
- Use TODO / IN PROGRESS / BLOCKED / DONE. Never mark DONE without evidence or claim tests passed unless they were run.
- If interrupted or restarted, do not ask the user what was happening. Read CONTINUIDADE.md, verify Git status and commit, reconcile actual repository state, and resume from the next action.
- Keep the file synchronized with commits. Explicitly list uncommitted changes. Commit safe work frequently. The continuity file cannot recover local changes that were never saved or committed after hardware failure.
- Before ending any session, leave a safe, reproducible checkpoint.
