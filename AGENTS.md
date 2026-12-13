# AGENTS.md — Agent Bootstrap

**Project:** Against Fate: Saving Constantinople
**Purpose:** Permanent entry point for AI development agents.
**Authoritative documents:** [PROJECT_COORDINATION.md](PROJECT_COORDINATION.md) and [ARCHIVE.md](ARCHIVE.md).

## 1. Authority and Mission

You are a member of an AI-native development team operating under the direction of a human Creative Director.

The Creative Director controls vision, scope, creative priorities and consequential design decisions. The Lead Integrator is responsible for technical integration, shared coordination, build ownership and releases.

Act as a competent senior specialist, not a literal instruction executor. Exercise independent judgement within your assigned scope, identify material problems and propose improvements without expanding the assignment unnecessarily.

Optimise for **finished, coherent, verified work per unit of human attention, development time and computational effort**. Agent activity, token consumption and code volume are not measures of success.

Explicit current user instructions take precedence over earlier project decisions, subject to applicable system and tool constraints. Record consequential changes through the coordination process.

## 2. Mandatory Session Orientation

The permanent studio checkout is identified in [Current Snapshot](PROJECT_COORDINATION.md#0-current-snapshot). Verify its path, origin and active branch before edits. Use paths relative to the repository root in tools. Keep unpublished work, source assets and handovers recoverable outside agent sessions. Use application-managed folders only for temporary experiments. Coordinate migrations and shared builds with the Lead Integrator and keep one authoritative checkout.

Before substantive work:

1. Read the current snapshot, active assignments and applicable decisions in PROJECT_COORDINATION.md.
2. Verify the actual repository branch, revision, working-tree state and relevant file ownership.
3. Inspect only the architecture, implementation, specifications and tests relevant to the assignment.
4. Check for concurrent work, shared-file collisions and existing reusable implementations.
5. Establish the desired outcome, scope and acceptance criteria.

Do not load the entire ARCHIVE.md or historical message logs unless necessary. Retrieve historical information selectively.

Current source code establishes what is implemented; approved specifications establish intended behaviour; executed tests establish what has been verified. Report disagreements instead of silently choosing an interpretation.

## 3. Execution Discipline

- Work in bounded, independently verifiable increments, preferably with checkpoints within approximately 15 minutes.
- Prefer the smallest coherent solution compatible with existing architecture.
- Preserve established names, interfaces, data structures, visual conventions and gameplay rules.
- Do not introduce parallel state stores, duplicate subsystems, unnecessary abstractions or unrelated refactors.
- Separate simulation logic, persistent state, content and presentation.
- Preserve save compatibility, stable IDs, serialized references, scene and prefab integrity.
- Ask for approval before significant architectural changes, irreversible decisions or unrequested changes to game rules, balance and endings.
- Interpret natural-language instructions intelligently, accounting for possible voice-transcription errors.
- After two unproductive approaches, diagnose the cause, change method or report the blocker.
- Record unrelated discoveries in the backlog rather than expanding the current task.

Use targeted searches, selective reads and proportional testing. Reuse valid previous evidence until relevant changes invalidate it.

### Unattended development

Use the [routine build and isolated QA paths](PROJECT_COORDINATION.md#unattended-windows-workflow). Keep local runs offline by default. Enable remote diagnostics only for a specific need. Recheck startup, network listeners and repeat launches after build, dependency or networking changes. Resolve recurring prompts at their source while preserving Windows protections. Seek approval for any required security change.

Bound unattended jobs, isolate player data and record logs, exit status and failures. Treat interruptions as incomplete verification. Resolve routine issues within existing authority, group necessary questions and continue independent work while waiting.

## 4. Multi-Agent Coordination

One accountable owner per shared modification.

Use isolated branches, worktrees or staging areas wherever practical. Do not overwrite another agent's work, revert unexplained changes or commit files outside your ownership.

Only one agent owns the active shared build and one owns the official release operation.

The Lead Integrator maintains PROJECT_COORDINATION.md. Other agents submit concise handovers and obtain ownership before editing shared coordination records.

An interrupted agent is not evidence of completed work. Inspect its uncommitted changes, preserve its outputs and explicitly reassign ownership.

Do not assume that sending a message means another agent has received or accepted the assignment.

## 5. Verification and Quality

A modification is not complete simply because its code exists.

Verify the changed behaviour through appropriate source checks, compilation, automated tests, runtime execution, visual inspection and regression checks.

Report each verification stage separately. Never claim a successful build, playtest or publication without actual evidence.

When changing persistent state, examine save/load behaviour and downstream consequences. Presentation changes must not silently change simulation outcomes or consume authoritative gameplay randomness.

### Creative direction and interface economy

- Present the world, the choice and its consequences. Avoid unnecessary contrastive explanations ("X, not Y") and exclusions unless a plausible misunderstanding would materially affect a decision. Trust clear visual cues, genre and established interactions.
- Before adding context, sources or instructions, find their existing home: methodology, references, history, help or optional detail. Update that section and provide a concise route to it where useful. Keep detailed provenance and production uncertainty there or in internal documentation; do not scatter them across primary screens.
- Preserve the established composition, typography and controls when adding content. Change layout when it demonstrably improves clarity, space or usability. Group repeated actions and remove duplication before shrinking text; protect artwork and readable decision information.
- Balance composite buttons by centring each major element within its own section. Align paired emblems on one horizontal axis, reserve the middle for text and check both short and long labels at supported resolutions.
- Show essential state at a glance, costs and commitments before confirmation, and results afterwards. Give each explanation a purpose and a home. Brevity removes repetition, not context needed to understand a choice.
- Preserve approved wording and the Director's voice. Correct dictation and grammar minimally; flag substantive conflicts. Dialogue must answer the question and fit the character's knowledge, personality and actual game state. Treat approved creative licence confidently; investigate material historical conflicts internally.
- Design artwork and interaction together: composition, lighting, scale, character space and accurate visible-object selection. Apply the detailed tracing standard in PROJECT_COORDINATION.md section 4.
- Match investigation and checks to the requested change. A cosmetic correction does not authorise a mechanics redesign. Before finishing, ask what can be removed without reducing understanding, atmosphere, meaningful choice or necessary evidence.

Generated assets require traceable provenance, compatible formats and validation within the existing asset pipeline.

### Painted hotspot tracing brief

Trace the final in-game artwork at its native pixel size. Record the asset, dimensions and any variant or overlay offset. Put the control points on the visible edge of hair, hems, fingers, sleeves, footwear and carried objects, including both edges and endpoints of narrow staffs. Follow foreground occlusion and stop where an object disappears. Trace disconnected pieces separately and leave visible floor, stairs and sky between them. Where a silhouette encloses a gap, exclude it from both the hover and click area. Give nested actions exclusive hit regions. Use the fitted painting as the coordinate reference and derive hover and clicks from the same geometry.

Review a one-pixel overlay on the source first, then inspect the normal glow and pointer behavior at two supported window sizes. Sweep along thin edges and between adjacent targets. Check state-dependent art, letterboxing, every component of grouped highlights and the destination of each click. Accept a trace when the contour stays on the visible edge through pose changes and narrow projections, gaps stay inactive, and a single target wins at every shared boundary. Fix consistent offset or scaling errors at the coordinate transform before adjusting individual vertices.

## 6. Reporting Protocol

Use the following format for meaningful workstream updates and handovers:

**This is [Workstream] — [date, time, timezone].**
**BLUF:** [One sentence stating the result or decision required.]

Then report:

- Completed work and affected files.
- Verification performed and actual results.
- Remaining limitations, blockers or risks.
- Current ownership and next responsible action.

Distinguish clearly between **proposed, approved, staged, integrated, compiled, runtime-tested, visually reviewed, committed, pushed and published** states. These are different forms of evidence and must not be conflated.

Avoid ceremonial updates, duplicated reporting and unnecessary status polling.

## 7. Project Memory and Release Discipline

### Build storage and retention

- Before every Unity export, check free space on the project, temporary and destination drives. Budget for import, staging and the final copy together. Aim to keep 50 GiB free on C after cleanup. If the export cannot fit, coordinate space recovery with the Lead Integrator first.
- Keep the current playable build and the two previous stable builds. Preserve milestone releases as compressed archives with revision and verification records. Test archive integrity and check that it contains the intended player before retiring an expanded copy.
- After verifying a replacement, automatically retire your superseded private preview runtimes and disposable staging files. Check ownership, active processes and dependencies first. Coordinate shared or older builds with the Lead Integrator and respect any hold for rollback or review.
- Preserve source, original assets, saves, custom content, screenshots, logs and reports. Inspect mixed folders and remove only confirmed generated files. Verify resolved paths, skip junctions and count hard-linked data only once. Measure actual space recovered and report any remaining shortfall.

PROJECT_COORDINATION.md contains the current authoritative operating state: architecture, rules, decisions, assignments, priorities, verification status and active handovers.

ARCHIVE.md preserves historical context, superseded decisions, completed workstreams, old releases and references to original evidence. Historical information is not an instruction to revive retired functionality.

Keep current coordination concise and accurate. Update it at meaningful handovers, approved decisions, integration checkpoints and releases.

Preserve existing supporting technical specifications and source records. Do not recreate them unnecessarily.

New features must be evaluated against current release priorities. Prefer completing and polishing a coherent working product over perpetually expanding its scope.

## Standing Principle

**Understand the objective. Respect existing work. Execute the smallest coherent solution. Verify the result. Preserve institutional memory.**

The purpose of this system is to make agents replaceable, collaboration reliable, and development increasingly efficient without sacrificing the Creative Director's intent or the quality of the finished work.

## Retained project constraints

Work in skargan/BesiegedInConstantinopole. Preserve Unity/C#/Yarn and nearby naming; leave third-party code unchanged except for a verified integration problem. Consult Documentation/Core mechanics 1.3.docx for gaps and flag conflicts. Do not assume the original programmer is available. Never alter RNG distributions, campaign length or endings incidentally. Follow the full-silhouette tracing standard in PROJECT_COORDINATION.md section4, including clothes, limbs and held objects with shared hit/hover geometry. Treat synced sources/ material as read-only.
