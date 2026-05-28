# OldPhonePad

A production-ready C# solution for the **OldPhonePad** coding challenge — decoding multi-tap key-press sequences from a classic 12-key mobile phone keypad into human-readable text.

---

## Table of Contents

- [Problem Explanation](#problem-explanation)
- [Keypad Mapping](#keypad-mapping)
- [Design Decisions](#design-decisions)
- [Examples](#examples)
- [Project Structure](#project-structure)
- [Build and Test](#build-and-test)
- [AI Prompt Disclosure](#ai-prompt-disclosure)
- [Author](#author)

---

## Problem Explanation

Before smartphones, text input on a mobile phone worked through **multi-tap**: each numeric key maps to a group of letters, and you cycle through them by pressing the key repeatedly.

| Press pattern | Meaning |
|---|---|
| Press `2` once | A |
| Press `2` twice | B |
| Press `2` three times | C |
| Press `2` again (after 3) | wraps back to A |

Because a single stream of digits is ambiguous — `222` could mean CCC or CA or C + start of another word — the keypad uses three special control characters:

| Character | Role | Behaviour |
|---|---|---|
| ` ` (space) | **Pause / separator** | Flushes the current key group so the _next_ press of the same key starts a new character rather than cycling further. |
| `*` | **Backspace** | Flushes the current key group, then removes the last character already committed to the output. |
| `#` | **Send** | Flushes the current key group and immediately returns the accumulated result. Everything after `#` is ignored. |

### Input rules

- Input is a single string containing digits `0–9`, spaces, `*`, and `#`.
- The string is always terminated by `#`.
- The same key pressed repeatedly without a pause or different key in between cycles through that key's characters.

---

## Keypad Mapping

| Key | Characters | Notes |
|:---:|---|---|
| `1` | `. , ! ? -` | Punctuation |
| `2` | `A B C` | |
| `3` | `D E F` | |
| `4` | `G H I` | |
| `5` | `J K L` | |
| `6` | `M N O` | |
| `7` | `P Q R S` | Four characters — cycles 1 → 2 → 3 → 4 → wrap |
| `8` | `T U V` | |
| `9` | `W X Y Z` | Four characters — cycles 1 → 2 → 3 → 4 → wrap |
| `0` | ` ` (space) | One press inserts a space character into the output |

---

## Design Decisions

### Dictionary&lt;char, string&gt; for the keypad

The mapping from key to characters is a simple, static lookup with O(1) average access time. A `Dictionary<char, string>` is the most expressive structure for this: each key character maps directly to a string of its possible outputs, and the press-count index into that string is computed on flush. The dictionary is declared `static readonly` so it is allocated once for the lifetime of the application, not on every call.

### Local `Flush()` function

Every state transition that can resolve the current key group — a different key being pressed, a space, a `*`, or a `#` — shares identical logic: write the resolved character, then reset `activeKey` and `pressCount` to zero. Rather than duplicating that block in every `switch` arm, a single local `Flush()` function encapsulates it. This eliminates the risk of the four call sites diverging over time and makes each branch trivially readable.

### Modulo wrapping with `(pressCount - 1) % chars.Length`

Cycling past the last character of a key group wraps back to the first. Using `(pressCount - 1) % chars.Length` as the array index handles this naturally without any bounds check or special case. The `- 1` converts the 1-based press count to a 0-based index before the modulo. For a standard 3-letter key, presses 1, 2, 3, 4 map to indices 0, 1, 2, 0 — correct and automatic.

### `StringBuilder` for the output buffer

Output characters accumulate incrementally and backspace (`*`) requires removing the last character. `StringBuilder` provides both `Append` and `Remove` in O(1) amortised time and avoids creating intermediate string allocations on every character.

### Graceful handling of missing `#`

If the input string contains no `#`, the loop exits naturally and a final `Flush()` is called before returning. This means the method never throws on malformed input — it simply returns whatever was accumulated.

---

## Examples

The four canonical examples from the challenge specification:

| Input | Step-by-step | Output |
|---|---|---|
| `33#` | `33` → key 3 × 2 → `"DEF"[1]` = **E** | `E` |
| `227*#` | `22` → B; `7` → P; `*` deletes P | `B` |
| `4433555 555666#` | `44`→H, `33`→E, `555`→L, _(pause)_, `555`→L, `666`→O | `HELLO` |
| `8 88777444666*664#` | `8`→T, _(pause)_, `88`→U, `777`→R, `444`→I, `666`→O, `*` deletes O, `66`→N, `4`→G | `TURING` |

---

## Project Structure

```
OldPhonePad/
├── src/
│   └── OldPhonePad/
│       ├── OldPhonePad.cs          # Core decoding logic
│       └── OldPhonePad.csproj      # Class library (.NET 8)
├── tests/
│   └── OldPhonePad.Tests/
│       ├── OldPhonePadTests.cs     # xUnit test suite (8 cases)
│       └── OldPhonePad.Tests.csproj
├── docs/
│   └── TestSummaryReport.md        # Full QA test summary
│   └── Passed Test Cases SS.png    # Screenshot evidence
├── README.md
├── .gitignore
└── OldPhonePad.sln
```

---

## Build and Test

**Prerequisites:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
# Restore dependencies and build the entire solution
dotnet build

# Run all tests with detailed output
dotnet test --verbosity normal

# Run tests with code coverage
dotnet test --collect:"XPlat Code Coverage"
```

Expected test output:

```
Test run for OldPhonePad.Tests.dll (.NETCoreApp,Version=v8.0)
Starting test execution, please wait...

Passed!  - Failed: 0, Passed: 8, Skipped: 0, Total: 8, Duration: 22 ms
```

---

## AI Prompt Disclosure

AI (Claude Sonnet 4.6 by Anthropic) was used to scaffold, implement, and document this solution. All prompts were written by Reevan D'Souza after independently understanding the problem and verifying all outputs manually.

See the full prompt log here: [AI-Prompt.md](./AI-Prompt.md)

---

## Author

**Reevan D'Souza**
