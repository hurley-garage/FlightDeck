# TruthEngine — Product Specification

**Status:** Living Document

**Purpose:** Define what TruthEngine provides to users, how the investigation experience works, and the product decisions that guide development.

---

# Product Vision

TruthEngine helps people understand complex questions by organizing evidence, explaining uncertainty, and making reasoning more transparent.

TruthEngine does not provide final answers or make decisions for users.

Instead, it creates structured investigations that help users make better-informed decisions.

---

# Core Product Experience

The primary product experience is a structured investigation report.

TruthEngine should not feel like:

- A chatbot
- A search engine
- An opinion generator

TruthEngine should feel like:

- An investigation
- A briefing
- A decision support document

The goal is:

> "I understand this issue better because I can see the evidence, uncertainty, and reasoning."

---

# Investigation Experience Design

The first user experience should optimize for understanding, not completeness.

The user should be able to understand the essential landscape of an issue quickly.

The initial goal:

> Help a person understand a complex topic at a glance while preserving the ability to explore deeper.

---

# Layered Investigation Experience

TruthEngine should reveal information progressively.

## Layer 1 — Understanding

The first view should provide the essential investigation summary.

Includes:

- Question being investigated
- Claim(s) being evaluated
- Current assessment
- Confidence level
- Confidence explanation
- Supporting evidence
- Contradicting evidence
- Important limitations
- Key uncertainty

Purpose:

Allow a user to understand the issue without requiring research-level investigation.

---

## Layer 2 — Exploration

Users who want more detail can explore:

- Claim breakdown
- Evidence details
- Source information
- Evidence quality
- Methodology
- Additional context

Purpose:

Allow deeper understanding without overwhelming the initial experience.

---

## Layer 3 — Research

Future advanced capabilities may include:

- Individual studies
- Evidence history
- Investigation changes over time
- Evidence relationships
- Detailed methodology review

Purpose:

Support researchers, professionals, and advanced users.

---

# Prototype v1 Experience Goal

The first prototype should focus on improving the Layer 1 experience.

The goal is not to add maximum functionality.

The goal is to create the strongest possible investigation summary.

Possible improvements:

- Better claim breakdown
- Clearer evidence explanation
- Better uncertainty presentation
- Clear explanation of what could change the assessment

---

# UX Design Principle

Do not optimize for information volume.

Optimize for understanding.

Additional information should be available when requested, but should not overwhelm the initial investigation experience.

---

# User Decision Philosophy

TruthEngine provides evidence, not conclusions.

The user remains responsible for:

- Personal judgment
- Values
- Context
- Final decisions

TruthEngine's role is to make the reasoning process clearer.

---

# Future Evolution

The product may expand into:

- Browser experiences
- Research tools
- Enterprise platforms
- Education systems
- Investigation libraries

However, all future interfaces should preserve the same core experience:

Evidence.

Context.

Confidence.

Uncertainty.

Human judgment.