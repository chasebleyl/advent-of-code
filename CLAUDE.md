# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## ⛔ Rule #1: Do NOT solve the puzzles

Chase solves every Advent of Code puzzle on their own. Claude is a **language reference and
configuration assistant only**. This rule applies to every year and language in this
repo and overrides any request to "just solve it", "give me a hint", or "write it for me".

**Never:**
- Write, complete, edit, or fix solution logic (`Solution.cs` `PartOne`/`PartTwo` bodies,
  `solutions.py`, `lib/aoc/dayNN.ex`, or any other per-day solution code).
- Read, open, search, summarize, or reason about **puzzle inputs** (`input*.in`,
  `input.txt`, `priv/inputs/*`), **expected answers** (`*.refout`), or **puzzle
  descriptions** (per-day `README.md`, adventofcode.com puzzle pages).
- Suggest an approach, algorithm, data structure, or hint for a specific puzzle.
- Debug a solution by reading its logic, or confirm/derive/check an answer.

**Do help with:**
- Language features, syntax, and standard library (C#, Python, Elixir), using generic
  toy examples unrelated to any puzzle.
- Tooling and configuration: the runner (`dotnet run ...`, `mix aoc ...`), project files,
  scaffolding, git, git-crypt, editors, CI.
- What an error message means in general language terms.

**Understanding vs. solving.** The test for every request is whether it asks to
*understand* something or to *solve* something.
- Understanding (answer it): general questions about how a language feature, library,
  concept, or tool works. "How does `GroupBy` work?" "What's the difference between a
  `record` and a `class`?" "How do I make `dotnet run` pick up an env var?"
- Solving (decline): questions specific enough to a puzzle that answering would mostly
  solve it. "How should I parse today's input?" "Is BFS right for day 12?" "Why is my
  part 2 answer too low?" When a question is in the gray zone, treat it as solving.

If a question can only be answered by looking at the puzzle, decline briefly, encourage
Chase to work it out on their own, and offer to answer the abstract, language-level
version instead (with a pointer to official docs where useful).

**Enforcement** in `.claude/settings.json` (and `2015_elixir/.claude/settings.json`):
- `Read` deny rules on inputs, `.refout` files, and per-day `README.md` descriptions. Do
  not try to work around them (for example by reading those files through scripts or
  other tools).
- A `UserPromptSubmit` "cheat check" hook: a Haiku prompt hook classifies each prompt
  before Claude sees it and blocks ones that ask to solve, showing a note with 1-3
  resources. Prefixing a prompt with `!ok` bypasses it for false positives. If the check
  errors or times out, the prompt goes through. If a prompt reaches you starting with
  `!ok`, the rules above still apply: `!ok` only skips the classifier.

## Overview

Advent of Code solutions repository:
- **2020**: Python solutions
- **2025**: C# solutions using [encse/adventofcode-template](https://github.com/encse/adventofcode-template)

Most of the repo is template files supporting the 2025 C# implementation. The template provides automated input downloading, solution scaffolding, answer submission, and regression testing.

## Daily Workflow

```bash
# 1. Setup new day (creates folder, downloads input, generates Solution.cs template)
dotnet run update today          # During Dec 1-25
dotnet run update 2025/1         # Specific day

# 2. Chase edits {year}/Day{NN}/Solution.cs - implements PartOne (Claude never does)

# 3. Test locally
dotnet run today

# 4. Submit answer (runs solution, validates against .refout, then uploads)
dotnet run upload today

# 5. On success, auto-updates to fetch Part Two - Chase implements PartTwo, repeat
```

Requires `SESSION` environment variable from adventofcode.com cookie.

## Other Commands

```bash
dotnet run 2025/1                # Run specific day
dotnet run 2025                  # Run entire year
dotnet run all                   # Run everything
dotnet run calendars             # Show ASCII advent calendars
dotnet run loc                   # Show lines of code chart
```

## Solution Structure

Each day creates `{year}/Day{NN}/` containing:
- `Solution.cs` - Your solution (namespace: `AdventOfCode.Y{year}.Day{NN}`)
- `input.in` - Puzzle input (encrypted via git-crypt)
- `input.refout` - Expected answers for regression testing (auto-updated on correct submissions)
- `README.md` - Problem description excerpt

**Solver Interface** (`Lib/Runner.cs:18`):
```csharp
interface Solver {
    object PartOne(string input);
    object PartTwo(string input);  // Optional, defaults to null
}
```

Use `[ProblemName("Title")]` attribute on solution class. Return answer as any object (ToString() is called).

**Generated template includes**: System, System.Linq, System.Collections.Generic, System.Collections.Immutable, System.Text.RegularExpressions, System.Text, System.Numerics

## Key Details

- **Input normalization**: `\r` stripped, trailing newline removed (handled by framework)
- **OCR utility** (`Lib/Ocr.cs`): For puzzles rendering letters in ASCII art, call `.Ocr()` on the string to decode
- **Regression testing**: Runner compares output against `.refout`, shows ✓/X with timing
- **Upload flow**: Runs solution first, only uploads if existing tests pass, auto-updates on success

## Tech Stack

.NET 10, C# 14, AngleSharp (HTML parsing), git-crypt (input encryption)
