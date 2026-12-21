# Master Architecture & Operational Framework

## 1. System Topology & Isolation
- **Production Master:** C:\Users\Charlie Hurley\Documents\TARSV0.9\ (Locked, pristine production environment).
- **Staging Sandbox:** C:\Users\Charlie Hurley\Dropbox\TARS_WorkingCopy (Isolated environment where all AI actions, script execution, and test loops take place).
- **The Gatekeeper:** The Human Architect utilizes root-level WinMerge comparisons between the Working Copy and Production to verify changes before official promotion.

## 2. Multi-Agent Roles
- **TARS (The Builder):** Primary engineering and code implementation agent.
- **SPOCK (The Tester):** Logical regression and runtime boundary validation agent.
- **SCOTTY (The Manager):** Environment synchronization, operational flow, and backlog tracking.
- **WOLFGANG (The Code Reviewer):** First-tier code inspection and logic verification layer.
- **CHRISTIAN WOLFF (The Forensic Auditor):** Final integrity and audit check prior to production seals.

## 3. Core Principles
- **Disk-First Truth:** No state, lesson, or task status is valid unless physically backed by a file on disk.
- **Manual-First Calibration:** All workflows must be fully verified and repeatable via manual execution before any automation (APIs, GUIs) is introduced.
