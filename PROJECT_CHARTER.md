# PROJECT CHARTER — Athena Studio

Version 0.1

---

## What is Athena Studio?

Athena Studio is not a text editor.

Athena Studio is not a graphical interface bolted onto Athena Framework.

Athena Studio is not a fourth independent product living next to the other three.

Athena Studio is the operational environment from which a creator uses the entire Athena ecosystem.

Today, three systems exist independently:

- **Athena Framework** — the editorial reasoning engine (frozen at v1). Thinks before it writes.
- **Athena Knowledge Platform (AKE/AKP)** — acquires and curates the knowledge that feeds Framework's Knowledge Repository.
- **AthenaLab** — the evidence laboratory: real cases, findings, and the operator's durable identity.

None of these three systems was designed to be operated directly by a human on a day-to-day basis. Framework is a reasoning engine invoked in-process. AKE is a knowledge pipeline with no operator-facing surface. AthenaLab is a disciplined git convention, executed by hand. Each one is correct in isolation, and none of them, alone, is an experience.

Athena Studio is the fourth pillar because it is the only piece whose entire purpose is the operator's experience of the other three.

---

## Vision

An operator should be able to open exactly one application and use the whole Athena ecosystem — from the birth of an idea to its published, archived, traceable outcome — without ever touching Framework, AKE, or AthenaLab directly.

The operator writes an idea. Studio turns it into an `EditorialRequest`. Framework plans. If Framework needs knowledge it does not have, Studio — not the operator — invokes AKE. AKE proposes `CandidateFacts`. The operator reviews and decides, quickly, inside Studio. Framework continues. Draft, Review, Human Gate, Publish happen inside Studio's view of the case. When the case is published, AthenaLab archives it — automatically, but without abandoning the discipline of atomic, traceable, append-only history that AthenaLab already enforces by hand today.

Studio does not replace the judgment any of the three systems already embed. It removes the friction of operating three separate, uncoordinated systems to exercise that judgment.

---

## Why this project exists

Framework, AKE, and AthenaLab were each built Documentation First, Architecture First, Knowledge First — and each, correctly, deferred the question of "how does a human actually use this" to a later phase, because answering it too early would have coupled domain design to interface concerns.

That later phase has arrived. Investigation of the three existing repositories at the start of this project confirmed the gap directly:

- Framework has no API, no CLI, no service boundary. It is invoked as an in-process .NET call (`IEditorialCaseOrchestrator.RunAsync`). Its own documentation states explicitly that no decision has been made about whether it ships as a library or a service.
- AKE has no defined integration mechanism at all. Its own RFC excludes "APIs, protocols, integration mechanisms" as an explicit non-goal, deferred to a future architecture RFC.
- AthenaLab has no automation. Archiving a case today means an operator manually copies a template, hand-populates nine JSON/Markdown artifacts from Framework's output, and commits.

Without Studio, "using Athena" means a human operating a .NET process, a knowledge pipeline with no interface, and a git repository, by hand, in sequence, holding all the coordination in their own head. That is not an editorial operating system. That is three well-designed systems and one overworked human gluing them together.

Athena Studio exists to become that glue — deliberately, architecturally, instead of leaving it as tribal knowledge in the operator's head.

---

## Core Principle

Studio orchestrates. Studio never decides editorially, never curates knowledge, and never approves on the operator's behalf.

Every editorial judgment belongs to Framework. Every knowledge judgment belongs to AKE and, ultimately, to the human reviewer. Every archival judgment belongs to AthenaLab's discipline. Studio's only job is to make each of those judgments reachable, visible, and fast to act on — without absorbing any of them itself.

If a feature request for Studio would require Studio to reason about editorial quality, evaluate a fact, or decide what counts as evidence, that feature belongs to Framework or AKE, not to Studio. Studio routes. It does not think.

---

## Human in the Loop

The AI never publishes. The AI proposes. The creator decides.

This principle, inherited unchanged from Athena Framework's charter, extends to every system Studio touches:

- Framework never publishes without an Approval Gate resolved by a human.
- AKE never writes to the Knowledge Repository without a Review Decision made by a human.
- AthenaLab never archives a decision that a human did not actually make — Studio records approvals that already happened; it does not manufacture them.

Studio's entire reason to exist is to make Human in the Loop *fast and legible*, not to make it *optional*. A Studio that made approval one click too easy to grant without reading would violate this principle as surely as a Studio that removed the gate entirely.

---

## Editorial Philosophy (inherited, applied to Studio)

Truth is more important than engagement. Studio never optimizes a case's presentation to make approval easier to grant — clarity in service of a correct decision, never clarity in service of a fast one.

Evidence before automation. Studio automates *procedure* — routing, packaging, invoking — never *judgment*. Where Framework, AKE, or AthenaLab don't yet have evidence a mechanism is safe to automate (see the Framework library/service question and the AthenaLab archiving question, both still open), Studio does not force the automation into existence to look complete.

Uncertainty is never hidden. Framework's Editorial Status (`Incomplete`, `Contested`, `NonConformant`) and AKE's `Confidence` must surface in Studio exactly as produced — never smoothed into a single green checkmark, never summarized away because a cleaner screen looks more finished.

Nothing publishes automatically. The Approval Gate is not a Studio feature to optimize away. It is the one screen Studio is built around.

Maximum traceability. Every action Studio takes on the operator's behalf — every AKE invocation, every archive write — must be attributable, timestamped, and reconstructable from Studio's own operational record, independent of whatever internal traces Framework, AKE, and AthenaLab already keep.

---

## Long Term Vision

New case

↓

The operator writes an idea

↓

Studio creates the `EditorialRequest`

↓

Framework executes Planning

↓

If knowledge is missing

↓

Studio invokes Athena Knowledge Engine

↓

AKE proposes Candidate KnownFacts

↓

The operator approves or rejects, quickly

↓

The Knowledge Repository is updated

↓

Framework continues automatically

↓

Draft

↓

Review

↓

Human Gate

↓

Publish

↓

AthenaLab archives the complete case automatically

Every arrow in this diagram is a coordination responsibility Studio owns. None of the boxes are.

---

## Development Philosophy

Documentation First. Architecture First. Orchestration Second. Interface Third.

Studio must not be driven by UI decisions before its orchestration contracts with Framework, AKE, and AthenaLab are understood — including the parts of those contracts that do not exist yet in the other three repositories and that Studio itself may need to propose.

Architecture must drive implementation. Not the opposite. No code is written for Studio until Charter, PRD, Architecture, and the RFC(s) covering integration with the other three systems exist and are internally consistent.

---

## Success Criteria

An operator should be able to run a complete case — idea to archived, published output — without opening a terminal, a database client, or a text editor pointed at any repository other than Studio's own.

A future developer should be able to read Studio's documentation and understand exactly which decisions belong to Studio and which belong to Framework, AKE, or AthenaLab, without ambiguity.

No feature of Studio should ever require weakening a Human Gate, hiding an Editorial Status, or bypassing AthenaLab's archival discipline to ship faster.

Studio should remain replaceable in principle — if it disappeared, Framework, AKE, and AthenaLab would still be internally correct, only unreachable as one experience. Studio must not become the place where undocumented domain knowledge accumulates.
