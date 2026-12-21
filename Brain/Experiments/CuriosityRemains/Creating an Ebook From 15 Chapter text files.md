Curiosity creates possibilities. Discipline turns possibilities into progress.

# Book Review Artifact Process Test — Tomorrow

## Purpose

Test the simplest repeatable way to create a readable review copy of the completed manuscript.

This is not ebook publishing.

This is a manuscript review artifact for gathering reader feedback.

---

# Goal

Create a usable review file from the existing chapter files.

The goal is to:

* Validate the process
* Identify problems early
* Document the workflow
* Keep the simplest approach that works

---

# Source of Truth

The manuscript remains:

```
book/03_Chapters/

Chapter_01 through Chapter_15
```

The chapter files remain unchanged.

---

# Test Process

1. Assemble chapter files into a temporary review document.

2. Apply only necessary formatting:

   * Title
   * Chapter headings
   * Basic readability
   * Table of contents if practical

3. Generate:

```
Curiosity_Remains_Manuscript_Review_v0.1.odt
```

and

```
Curiosity_Remains_Manuscript_Review_v0.1.pdf
```

4. Review the output as a reader would.

---

# Observe

Capture:

* What works
* What is confusing
* What takes too much effort
* What formatting problems appear
* What should be automated later
* What should remain simple/manual

---

# Document Results

Update the process documentation with:

* Final steps
* Tools used
* Lessons learned
* Improvements for the next version

---

# Guiding Principles

Keep the process aligned with the project philosophy:

Learn → Build → Observe → Improve → Share

Avoid:

* Premature publishing workflows
* Unnecessary formatting complexity
* Tool decisions before understanding the need

The objective is not a perfect ebook.

The objective is a reliable way to create a review copy so the manuscript can receive user feedback.



# Creating an Ebook From 15 Chapter Text Files — Process Overview

## Goal

With 15 chapter text files already prepared, the next step is turning them into an electronic book. The best approach depends on where you want readers to use it and whether you want a simple document or a professional ebook.

## Ebook Format Choices

| Goal                                                           | Best Format  | Free Tools                  | Difficulty  |
| -------------------------------------------------------------- | ------------ | --------------------------- | ----------- |
| Read on phones, tablets, e-readers (Kindle, Kobo, Apple Books) | EPUB 3       | Calibre, Sigil              | Easy–Medium |
| Printable book or document sharing                             | PDF          | LibreOffice Writer, Scribus | Easy        |
| Professional ebook plus print version                          | EPUB 3 + PDF | LibreOffice + Calibre       | Medium      |

Recommended approach:

Create an EPUB 3 as the main ebook format, then create a PDF version afterward.

EPUB is the modern ebook standard because text adjusts properly for different screen sizes. PDF keeps a fixed page layout and works more like a digital printed book.

---

# Simple Free Workflow for Windows 11

## Step 1 — Combine the Chapters Into One Document

Install:

LibreOffice Writer

Create one master document containing:

* Title Page
* Copyright Page (optional)
* Table of Contents
* Chapter 1
* Chapter 2
* Chapter 3
* Through Chapter 15

Use proper heading styles:

* Chapter titles → Heading 1
* Subsections → Heading 2

Do not only make chapter titles bold. Ebook software uses heading structures to create navigation menus and tables of contents.

---

# Step 2 — Create the EPUB Ebook

## Option A — Calibre (Easiest)

Install:

Calibre ebook management software

Basic workflow:

1. Import your document
2. Add:

   * Title
   * Author
   * Cover image
3. Convert:

DOCX → EPUB

4. Open the ebook in Calibre's built-in reader and check the formatting.

Calibre handles most ebook conversion automatically.

---

## Option B — Sigil (More Control)

Install:

Sigil EPUB editor

Sigil allows more detailed editing of the ebook:

* Chapter organization
* Images
* Fonts
* Table of contents
* Metadata
* Layout adjustments

It is closer to professional ebook editing.

---

# Creating a PDF Version

For a PDF copy:

1. Format the book in LibreOffice Writer.
2. Add:

   * Page numbers
   * Headers and footers
   * Margins
   * Cover page
3. Export:

File → Export as PDF

This creates a clean printable/shareable PDF.

---

# Additional Items to Add Before Publishing

## Cover Design

Free options:

* Canva
* GIMP

Recommended ebook cover size:

* Approximately 1600 × 2560 pixels
* JPG or PNG format

---

## Ebook Metadata

Your ebook should include:

* Title
* Author name
* Description
* Language
* Copyright information
* Keywords

---

## Proofreading Checklist

Before publishing, check:

* Chapter titles are consistent
* Quotation marks are correct
* Paragraph spacing is clean
* Spelling is checked
* Extra blank lines are removed
* Chapter breaks work correctly

---

# Recommended Personal Workflow

If creating this book from the 15 chapter files, the process would be:

1. Combine all chapters into LibreOffice Writer
2. Apply Heading 1 formatting to chapter titles
3. Add:

   * Cover page
   * Title page
   * Copyright page
4. Save as DOCX
5. Convert DOCX → EPUB using Calibre
6. Open EPUB in Calibre Reader and inspect it
7. Export PDF from LibreOffice

This workflow uses free tools and creates a modern ebook suitable for most readers.

---

# Questions to Answer Before Starting the Actual Project

1. Is the book mostly:

   * Plain text (novel, memoir, essays)?
   * Or does it contain images, tables, or complex formatting?

2. Where will readers access it?

   * Kindle/Amazon
   * Personal website
   * Email sharing
   * Direct file download

3. Are the 15 chapter files already organized with chapter titles, or are they raw text files that need formatting?

---

# Summary

The project is not difficult. The main work is organizing the text correctly, applying ebook-friendly formatting, creating metadata and a cover, then converting the finished manuscript into EPUB and PDF formats.

The free-tool combination of:

* LibreOffice Writer
* Calibre
* Sigil (optional)
* Canva or GIMP (optional)

is enough to create a professional-looking ebook on a Windows 11 PC.
