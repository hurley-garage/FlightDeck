# Investigation Engine — Project Status

**Status:** Living Document  
**Version:** v0.1 Foundation  
**Last Updated:** August 2026

---

# Purpose of This Document

This document is the canonical startup context for the Investigation Engine project.

Its purpose is to preserve the durable knowledge needed to continue productive work across future sessions:

- Mission
- Relationship to TruthEngine
- Product direction
- Core concepts
- Architecture thinking
- Prototype strategy
- Current execution state
- Open questions
- Next steps

This document will evolve as Investigation Engine matures.

It is not intended to capture every exploration or temporary idea.

It exists to maintain alignment.

---

# Executive Summary

Investigation Engine (IE) is the first major capability being developed within the TruthEngine vision.

TruthEngine represents the larger mission:

Helping humans understand information through evidence, context, uncertainty, and transparent reasoning.

Investigation Engine represents the first system built to make that mission tangible.

The core idea:

**Expose reasoning so people can understand how conclusions are reached.**

The goal is not to create a system that tells people what to believe.

The goal is to create a system that helps people understand:

- What is being claimed
- What evidence exists
- How evidence supports or challenges a claim
- How strong the evidence appears
- What remains uncertain
- What could change the assessment

The user remains the final decision-maker.

---

# Relationship to TruthEngine

TruthEngine is the larger vision.

Investigation Engine is the first capability built within that vision.

TruthEngine defines the mission, category opportunity, and long-term direction.

Investigation Engine defines the first executable system that brings those ideas to life.

The relationship is intentionally simple:

TruthEngine

↓

Investigation Engine

↓

Applications

Applications may eventually include:

- Consumer experiences
- Enterprise services
- Education tools
- Research tools
- Future interfaces

TruthEngine defines **why**.

Investigation Engine defines **what**.

Applications define **where** it is used.

---

# Core Mission

Create a system that transforms questions, claims, and information into transparent investigations.

The purpose is not simply answering questions.

The purpose is exposing reasoning.

A successful investigation helps a person understand:

- What is known
- What is uncertain
- Why evidence matters
- Why disagreement exists
- How confidence is formed

---

# Core Product Insight

The value of Investigation Engine is not the answer.

Answers already exist through:

- Search engines
- AI systems
- Experts
- Publications

The missing capability is understanding.

The product value is helping users move from:

## Certainty Seeking

"I heard something. Is it true?"

to:

## Evidence Seeking

"How strong is the evidence?"

"What supports this?"

"What challenges this?"

"What should I understand before deciding?"

---

# User Experience Principle

A user should experience:

## Understanding, Not Instruction

The system explains.

The user decides.

---

## Transparency, Not Authority

The system shows reasoning.

The system does not claim ownership of truth.

---

## Evidence, Not Opinion

The system organizes information.

The user evaluates meaning.

---

# Investigation Engine Core Object

The primary object within Investigation Engine is the Investigation.

An Investigation represents a structured evaluation of a question or claim.

An Investigation contains:

- Question
- Claims
- Evidence
- Sources
- Context
- Supporting evidence
- Contradicting evidence
- Evidence evaluation
- Confidence assessment
- Limitations
- Explanation
- Decision considerations
- Future updates

Investigations should be:

- Reusable
- Expandable
- Updateable
- Connected over time

---

# Development Philosophy

Investigation Engine follows the same development philosophy used for Energy Simulator.

Do not start with the complete system.

Start with the experience.

Then build the deeper capability.

Development pattern:

Simple Model

↓

Visible Experience

↓

User Learning

↓

Improved System

↓

Deeper Capability

---

# Prototype Strategy

## Prototype v0.1

**Investigation Engine Prototype v0.1 — Reasoning Experience Demonstrator**

Purpose:

Demonstrate what transparent reasoning feels like before building the complete automated engine.

The prototype validates:

- Does the experience make sense?
- Does transparency create trust?
- Do users understand evidence evaluation?
- Does seeing reasoning improve understanding?

The prototype is not the engine.

The prototype is the instrument used to discover what the engine should become.

---

# Prototype v0.1 Experience Flow

The first experience follows this progression:

Question

↓

Claim Identification

↓

Evidence Map

↓

Evidence Evaluation

↓

Confidence Assessment

↓

Explanation

↓

Human Decision

The user should be able to see the reasoning path.

# Investigation Engine — Project Status (Part 2)

---

# Prototype Example

Example investigation:

Question:

**Does coffee increase cancer risk?**

The experience demonstrates the reasoning process rather than simply presenting an answer.

## Claim Identification

Possible claims:

- Coffee causes cancer.
- Coffee does not significantly increase overall cancer risk.
- The effects of coffee vary depending on preparation, consumption, and individual context.

---

## Evidence Map

Supporting Evidence

- Study A
- Study C

Challenging Evidence

- Study B
- Study D

The purpose is to show that multiple pieces of evidence can exist simultaneously and that evidence often points in different directions.

---

## Evidence Evaluation

Rather than hiding the reasoning, the user can see how different aspects contribute to confidence.

Example dimensions:

Evidence Quality

████████░░

Consistency

███████░░░

Causality

█████░░░░░

These are explanations, not mysterious scores.

---

## Confidence

Example:

**MODERATE–HIGH**

Why?

- Many independent studies exist.
- Findings are generally consistent.
- Some important limitations remain.
- Human health research is inherently complex.

---

## Human Decision

TruthEngine does not make the final decision.

The investigation concludes with:

**You decide.**

The purpose is to improve understanding while preserving human judgment.

---

# Prototype v0.2

**Investigation Engine Prototype v0.2 — Minimum Functional Engine**

Purpose:

Build the smallest real system capable of producing the investigation experience demonstrated in Prototype v0.1.

Potential capabilities include:

- Question understanding
- Claim extraction
- Evidence retrieval
- Evidence organization
- Evidence classification
- Confidence assessment
- Report generation

The sequence remains intentional.

Energy Simulator followed:

Visual experience

↓

Physics engine

Investigation Engine follows:

Reasoning experience

↓

Investigation engine

The experience is validated before the automation.

---

# Architecture Direction

The architecture should support the investigation experience without introducing unnecessary complexity.

High-level direction:

User Interface

↓

Investigation Engine

↓

Evidence Processing

↓

Knowledge Sources

↓

Structured Investigation

The interface may evolve over time.

The investigation model should remain stable.

---

# Initial Technical Principles

The system should:

- Keep components modular and replaceable.
- Separate the engine from user interfaces.
- Preserve the Investigation as the central object.
- Avoid dependence on any single AI model or vendor.
- Build around concepts rather than specific technologies.
- Add complexity only when real user needs justify it.

---

# Initial Product Definition

### User

Someone who encounters information and wants to understand the reasoning behind it.

---

### Input

Possible inputs include:

- A question
- A claim
- A URL
- A block of text

---

### Output

A structured Investigation.

The investigation should explain:

- Claims
- Evidence
- Sources
- Confidence
- Limitations
- Explanation
- Decision considerations

---

### Promise

Help people understand the evidence, uncertainty, and reasoning behind information.

---

# Initial Prototype Goals

The first prototype should determine whether:

- Users understand the investigation format.
- Transparent reasoning increases trust.
- Showing uncertainty improves understanding.
- People feel more confident making their own decisions.
- Users would want to use the experience again.

The objective is learning, not feature completeness.

---

# Initial Demonstration Topics

Example investigations:

Health

- Does coffee increase cancer risk?

Technology

- Is this AI-generated claim supported by evidence?

Environment

- Are electric vehicles better for the environment?

Work

- Does remote work improve productivity?

Consumer

- Does this product claim have supporting evidence?

These topics are demonstrations of the investigation process.

They are not intended to define the long-term product scope.

# Investigation Engine — Project Status (Part 3)

---

# Business Connection

Investigation Engine is intentionally independent of any single market or interface.

The underlying capability should support many different products without requiring changes to the core investigation model.

Possible future applications include:

- Consumer information understanding
- Enterprise intelligence
- Journalism and media
- Education
- Research assistance
- AI output verification
- Decision support systems
- Future AI applications

The market should emerge from demonstrated value rather than assumptions.

The Investigation Engine is the capability.

Products are applications of that capability.

---

# Product Evolution

The long-term progression is expected to follow a natural path.

Investigation Engine

↓

Investigation Platform

↓

Evidence Network

↓

Reasoning Infrastructure

Each stage should emerge because users find value in the previous stage.

The goal is not to force a roadmap.

The goal is to allow the architecture to evolve naturally through learning.

---

# Current Focus

Near-term priorities:

1. Establish Investigation Engine as an independent project.
2. Complete the Prototype v0.1 planning.
3. Build the Reasoning Experience Demonstrator.
4. Test the experience with real users.
5. Learn what users value.
6. Refine the investigation model.
7. Build only the minimum functionality needed for Prototype v0.2.

The emphasis remains:

Build first.

Learn.

Then expand.

---

# Open Questions

Important questions still to answer:

- What creates the strongest "wow moment"?
- What is the smallest investigation that creates obvious value?
- Who is the first ideal user?
- Which parts of the investigation process should become automated first?
- What information is most valuable to users?
- Which interfaces best support the Investigation Engine?

These questions should be answered through prototypes rather than assumptions.

---

# Documentation Strategy

Investigation Engine should gradually develop its own living documentation.

Expected core artifacts include:

- project-status.md
- product-definition.md
- investigation-model.md
- prototype-v0.1.md
- technology-architecture.md
- roadmap.md

Additional documents should only be created when they reduce complexity or improve understanding.

Documentation should grow alongside the project rather than ahead of it.

---

# Relationship to TruthEngine

TruthEngine remains the larger vision.

TruthEngine defines:

- Mission
- Philosophy
- Responsible AI principles
- Human-centered reasoning
- Long-term category opportunity

Investigation Engine defines:

- The first executable capability
- The first architecture
- The first reusable investigation model
- The first practical demonstration of the TruthEngine philosophy

TruthEngine explains why the company exists.

Investigation Engine demonstrates how the mission begins.

---

# Founder Operating Principle

The founder's responsibilities include:

- Protect the mission.
- Define values.
- Make final decisions.
- Maintain architectural direction.
- Learn from reality.
- Keep the system human-centered.

AI collaboration is used to:

- Organize ideas.
- Accelerate exploration.
- Support research.
- Draft documentation.
- Assist implementation.
- Reduce unnecessary effort.

The operating model remains:

Human direction

↓

AI leverage

↓

Human judgment

↓

Continuous learning

---

# Current Milestone

Completed:

- Investigation Engine identified as the first buildable capability.
- Relationship to TruthEngine established.
- Core Investigation object defined.
- Development philosophy established.
- Prototype strategy defined.
- Initial architecture direction documented.

Next milestone:

Create **Investigation Engine Prototype v0.1 — Reasoning Experience Demonstrator**.

The objective is to validate that transparent reasoning creates value before building deeper automation.

---

# Guiding Principle

Build the smallest thing that proves the biggest idea.

Do not begin by building the ultimate investigation system.

Begin by creating the smallest experience that helps someone understand how evidence, reasoning, confidence, and uncertainty work together.

If that experience creates understanding, trust, and repeatable value, the Investigation Engine has earned the right to evolve.

That is the foundation upon which the broader TruthEngine vision can grow.