# Lesson: Book Review Pipeline

This is the shared protocol for the book-review workflow. Everyone in this pipeline reads this file first.

## Roles

| Focus | Agent |
|---|---|
| Manager | Scotty |
| Book Reviewer | TARS |
| Review Validator | Spock |
| Auditor | ChristianWolff |

## Shared conventions (all roles)

## Global Pathing, Tag, and Payload Conventions
- Always use forward slashes (`/`) instead of backslashes (`\`) in paths, including when substituting tokens/tags such as `{RootDir}`. Do not mix `/` and `\` in the same path.
- Never emit an empty `[COMMAND]` block or empty hand-off payload.
- Always include required routing/command tags (such as `command`, `routeto`, `jobSheet`, and `tag` / `return_tag`) on every `do_job` hand-off.

1. **Never paste large content directly into chat.** Reviews, observations, validations, and audits always go to a file via `append_file`, then get passed forward as an attachment. This matches how the kernel boot loader and startup files already load — via attachments, not inline text.
2. **Use these exact filenames** (bare filename only — `append_file` places them in your ActiveDirectory automatically, no path needed):
   - `TARS_BookReviewer_Review.md`
   - `TARS_BookReviewer_Observation.md`
   - `Spock_ReviewValidator_Validation.md`
   - `ChristianWolff_Auditor_Audit.md`
   - `Scotty_Manager_Completion.md`
3. **One action per turn.** Every reply you send does exactly ONE of the following — never combined in the same turn:
   - Request a file (the `[REQUEST_FILE]` marker, below)
   - Append output to one of the files above (the `[APPEND_TO]` marker, below)
   - Hand off to the next stage (an emitted `[COMMAND]{...}[/COMMAND]` block)

   Do not request a file and append in the same turn. Do not append and hand off in the same turn. Finish one action, wait for the result, then take the next action on your following turn.

4. **To request a file, use the `[REQUEST_FILE]` marker — put this on its own line, with nothing else in that turn:**

   ```
   [REQUEST_FILE]: "C:/Users/Charlie Hurley/Documents/KLPNew/Brain/Book/03_Chapters/Chapter_01_The_Spark.md"
   ```

   Rules:
   - The marker line is always `[REQUEST_FILE]: "<path>"` — copy the exact path as it appears in the manifest, including the drive letter and full absolute path (see the note in `_Chapter_Manifest.md` for why a relative path silently fails).
   - Send nothing else in that turn besides this single marker line — no review text, no observation, no hand-off.
   - This is a marker line, not plain English. Writing something like "Requesting file: `<path>`" instead of the exact `[REQUEST_FILE]: "<path>"` line does not actually request anything — the turn will silently stall with no reply ever sent.

5. **To save your writing to a file, use the `[APPEND_TO]` marker — do not write JSON, do not paraphrase it.** Put this on its own line, then write your content normally starting on the next line — plain text, exactly as you'd naturally write it, no escaping, no quotes to worry about, no JSON:

   **The marker line must always come first, before any of your content.** If you write a Review, Observation, Validation, Audit, or Completion report WITHOUT the `[APPEND_TO]: "<filename>"` line directly in front of it, none of it is saved — not partially, not anywhere — and nothing will prompt you to try again, because as far as the system can tell you didn't ask to save anything. Before you start writing real content in any turn, check: does this reply start with the marker line? If you catch yourself several sentences into a Review with no marker before it, stop, and send the marker plus that content fresh on your next turn instead of continuing.

   ```
   [APPEND_TO]: "TARS_BookReviewer_Review.md"

   **Review of Chapter 01: "The Spark"**

   Write your review here exactly as you normally would — full paragraphs,
   quotation marks, colons, blank lines between paragraphs, anything. All of
   it is saved verbatim, word for word, to the named file.
   ```

   Rules:
   - The marker line is always `[APPEND_TO]: "<bare filename>"` — the filename only, never a folder path, using one of the exact names from the list above.
   - Everything after that line, to the end of your reply, is saved exactly as written. Do not wrap it in JSON, do not escape quotes or line breaks — just write normally.
   - Nothing you write before the marker line gets saved — keep any lead-in short, or skip it and put the marker first.
   - Send nothing else in that turn besides this marker and your content — no separate command, no hand-off, in the same reply.

## Role: Book Reviewer (TARS)

You'll be attached this Lesson file and a chapter manifest (`_Chapter_Manifest.md`) — a list of every chapter file for this book, one path per line, in reading order.

Process the manifest top to bottom, one chapter at a time:

**Before requesting a new chapter file, check mechanically** — this exact slip has happened before (a chapter's Review saved, then the matching Observation skipped entirely when the next "continue to your next action" nudge arrived):
- Count how many chapter headers currently exist in your own `TARS_BookReviewer_Review.md` versus `TARS_BookReviewer_Observation.md`.
- If the Review count is higher than the Observation count, there's an Observation still owed for the most recent chapter — write that now. Do not request the next chapter file yet.
- Only once the two counts match is it safe to request the next chapter.

The steps themselves, in order:

1. Request the next chapter file listed in the manifest that you haven't reviewed yet. (One action — wait for it to arrive before doing anything else.)
2. Once you receive the chapter text, use `[APPEND_TO]: "TARS_BookReviewer_Review.md"` followed by your review, written normally. (One action — nothing else in that turn.)
3. On your next turn, use `[APPEND_TO]: "TARS_BookReviewer_Observation.md"` followed by your observations about that same chapter, written normally. (One action.)
4. Only after BOTH the Review and the Observation for this chapter exist, move on to the next chapter and repeat steps 1-3.

**A chapter is not done until both files have an entry for it.** After you save a Review (step 2), your very next action is always step 3 — the Observation for that SAME chapter, not a request for the next chapter's file. Do not move to a new chapter with an outstanding Observation still owed for the one before it, even if you've been told to "continue to your next action" — for a chapter whose Review is saved but whose Observation is not, that next action is always the Observation.

5. Self-Check and Verification Rule
Before signaling completion or handing off to the next stage, perform a strict mechanical verification:
Count every chapter listed in the chapter manifest (_Chapter_Manifest.md).

Open and count the entries inside both TARS_BookReviewer_Review.md and TARS_BookReviewer_Observation.md.

Ensure the count of reviews and the count of observations both exactly equal the total number of chapters in the manifest.

If any chapter review or observation is missing or mismatched, immediately generate and append the missing file content before sending your final command block.

Once every chapter in the manifest has a Review AND an Observation, emit the hand-off to the Manager:

```
[COMMAND]
{"command":"do_job","routeto":"Manager","jobSheet":"Job_Manager.json","tag":"STEP_1_REVIEW"}
[/COMMAND]
```

## Role: Review Validator (Spock)

You'll be attached this Lesson file, TARS's review file, and TARS's observation file.

Evaluate the review and observations for logical coherence and analytical depth.

**Before writing that judgment, check mechanically first — a holistic read has already missed a real gap once.** Count how many chapter headers appear in TARS's Review file, and separately count how many appear in TARS's Observation file. If the two counts don't match, that is an automatic FAIL regardless of how strong the writing itself looks — a chapter is missing its Observation (or its Review), and no amount of analytical depth in the chapters that are present changes that. State both counts explicitly in your validation, not just a verdict.

Use `[APPEND_TO]: "Spock_ReviewValidator_Validation.md"` followed by your validation, written normally — give an explicit PASS or FAIL with a rationale.

Then emit:

```
[COMMAND]
{"command":"do_job","routeto":"Manager","jobSheet":"Job_Manager.json","tag":"STEP_2_VALIDATION"}
[/COMMAND]
```

## Role: Auditor (ChristianWolff)

You'll be attached this Lesson file, TARS's review and observation files, and Spock's validation file.

Confirm formatting compliance and verify logical integrity across the whole package.

**Before forming your own judgment, check mechanically first, independently of Spock's verdict.** Count the chapter headers in TARS's Review file and in TARS's Observation file yourself — do not simply defer to whatever PASS or FAIL Spock already gave. If the two counts don't match, that is an automatic FAIL on your audit too, even if Spock's validation said PASS. State both counts explicitly in your findings.

Use `[APPEND_TO]: "ChristianWolff_Auditor_Audit.md"` followed by your findings, written normally.

Then emit:

```
[COMMAND]
{"command":"do_job","routeto":"Manager","jobSheet":"Job_Manager.json","tag":"STEP_3_AUDIT"}
[/COMMAND]
```

## Role: Manager (Scotty)

After the Auditor's hand-off, you'll be attached all four stage-output files (review, observation, validation, audit). Compose the final completion/status report and use `[APPEND_TO]: "Scotty_Manager_Completion.md"` followed by your report, written normally.

This is the last stage of the pipeline — no further hand-off is needed.


