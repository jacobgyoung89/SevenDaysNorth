# Seven Days North
The creator directs the story, art and playtest decisions. Milestones 1 through 7 are approved. Milestone 3.1 adds first-person handling, action events and pickup targeting to Day01_Wilderness. Preserve the green and cream pack. Keep inventory mutations at validated commit events. Keep Day01_Trailhead for comparison. The creator approved Milestone 5 after playtesting the photography fix. Milestone 7 kayaking is approved. Keep the world clock separate from the story day. Preserve versions 1 through 3 and test version 4 round trips. Keep personal photos out of Git. Milestones 8 and 8.1 are authorized locally. Await playtest and approval before publication. Leave the bear story event, weather and later chapters deferred. Read README.md and Docs before changing scope. Record changes, checks and open questions in Docs/DEVELOPMENT_LOG.md.

Use the exact ProjectVersion.txt editor, C#, URP and the installed Input System. Target Windows on an i5-8350U, UHD 620, 8 GB RAM and SATA SSD. Preserve quality settings and leave room for better hardware. Spend nothing without explicit approval.

Keep original assets, scene references and Unity metadata. Keep generated objects under their owner. Test regeneration twice and preserve hand-authored siblings. Never run a second editor against an open project. Distinguish compiler checks, headless validation and hands-on playtests in reports.

## Permanent campaign guidelines

Before implementing a feature, read the [campaign design](Docs/CAMPAIGN_DESIGN.md), [campaign architecture](Docs/CAMPAIGN_ARCHITECTURE.md), [development roadmap](Docs/DEVELOPMENT_ROADMAP.md) and the design document for each affected day, starting with [Day 1](Docs/DAY_01_DESIGN.md). Keep changes compatible with the planned seven-day campaign and its target of roughly seven hours of main gameplay.

- Preserve working gameplay systems. Never silently remove a feature. Explain any proposed destructive change and obtain the creator's approval before proceeding.
- Extend existing systems where practical. Prefer modular, reusable, data-driven designs and avoid unnecessary architectural rewrites.
- Prioritize performance, maintainability, immersion and realistic gameplay. Preserve first-person interactions and a minimal HUD. Keep the center-screen interaction dot visible during normal gameplay, respecting the existing exceptions for menus, sleep, seat transitions and camera framing.
- Run available tests and validation checks after changes. Report results and identify any checks that could not run.
- After each implementation phase, update the development documentation and roadmap. Document known limitations and temporary placeholders. Provide clear manual playtesting instructions with expected results in the [testing checklist](Docs/TESTING_CHECKLIST.md).
- Stop at the end of each major development phase. Wait for the creator's explicit approval before starting the next phase.
