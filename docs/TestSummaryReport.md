# Test Summary Report

**Project:** OldPhonePad Coding Challenge
**Document version:** 1.0
**Date:** 2026-05-28
**Prepared by:** Reevan D'Souza

---

## Table of Contents

1. [Executive Summary](#1-executive-summary)
2. [Test Objectives and Scope](#2-test-objectives-and-scope)
3. [Test Environment](#3-test-environment)
4. [Test Cases](#4-test-cases)
5. [Quality Metrics](#5-quality-metrics)
6. [Risk Assessment](#6-risk-assessment)
7. [Test Evidence](#7-test-evidence)
8. [Verdict](#8-verdict)

---

## 1. Executive Summary

The OldPhonePad solution was subjected to a full unit-test run covering all required functional scenarios. All **8 of 8 test cases passed** with a total execution time of **22 ms** and **zero defects** identified post-implementation. The solution correctly handles normal multi-tap decoding, same-key disambiguation via space separators, mid-sequence backspace, and boundary edge cases including empty input and the space-output key.

| Metric | Result |
|---|---|
| Total tests | 8 |
| Passed | 8 |
| Failed | 0 |
| Skipped | 0 |
| Total duration | 22 ms |
| Overall verdict | **PASS** |

---

## 2. Test Objectives and Scope

### Objectives

- Verify that the `OldPhonePadInput` method correctly decodes every canonical example specified in the challenge.
- Confirm correct behaviour of all three control characters: space (separator), `*` (backspace), and `#` (send).
- Validate boundary and edge cases: empty send, backspace on a single character, and the space-output key (`0`).
- Ensure the modulo-wrapping press-count logic does not produce off-by-one errors.

### In scope

| Area | Details |
|---|---|
| Core decoding logic | Multi-tap cycling for keys `1–9` and `0` |
| Control characters | Space separator, `*` backspace, `#` send |
| Edge cases | Empty input (`#`), destructive backspace (`2*#`), same-key disambiguation (`222 2 22#`), space output (`0#`) |
| Integration | `ProjectReference` from test project to source library resolves correctly |

### Out of scope

- Performance benchmarking under large input volumes
- Internationalisation or non-ASCII character sets
- UI / console entry point
- Negative testing for `null` input (covered by `ArgumentNullException` guard in implementation; not tested here)

---

## 3. Test Environment

| Component | Details |
|---|---|
| Runtime | .NET 8.0.421 |
| Test framework | xUnit 2.7 |
| Test runner | `dotnet test` (CLI) |
| Operating system | Windows |
| Shell | PowerShell |
| IDE (authoring) | Visual Studio / Rider |
| CI | Not configured (local execution) |

---

## 4. Test Cases

All 8 test cases are defined as a single `[Theory]` with `[InlineData]` in `OldPhonePad.Tests/OldPhonePadTests.cs`. Each row runs as an independently named test in the xUnit runner.

| ID | Input | Expected Output | Actual Output | Status |
|:--:|---|:---:|:---:|:---:|
| TC-01 | `33#` | `E` | `E` | ✅ PASS |
| TC-02 | `227*#` | `B` | `B` | ✅ PASS |
| TC-03 | `4433555 555666#` | `HELLO` | `HELLO` | ✅ PASS |
| TC-04 | `8 88777444666*664#` | `TURING` | `TURING` | ✅ PASS |
| TC-05 | `#` | _(empty string)_ | _(empty string)_ | ✅ PASS |
| TC-06 | `2*#` | _(empty string)_ | _(empty string)_ | ✅ PASS |
| TC-07 | `222 2 22#` | `CAB` | `CAB` | ✅ PASS |
| TC-08 | `0#` | ` ` _(single space)_ | ` ` _(single space)_ | ✅ PASS |

### Test case rationale

| ID | Category | What is being validated |
|:--:|---|---|
| TC-01 | Functional | Single key, two presses — correctly resolves second character (`E`) |
| TC-02 | Functional + Control | Two keys with backspace — `*` deletes the flushed `P`, leaving `B` |
| TC-03 | Functional | Full word; space separator distinguishes back-to-back `555 555` sequences |
| TC-04 | Functional + Control | Full word with mid-sequence backspace; `*` removes `O`, then `66`→N, `4`→G |
| TC-05 | Edge case | Immediate send — no presses; result must be an empty string, not null |
| TC-06 | Edge case | Backspace on the only pending character — output buffer must be empty |
| TC-07 | Edge case | Same key (`2`) used three times in one input, separated by spaces |
| TC-08 | Edge case | Key `0` — its single mapped character is a literal space |

---

## 5. Quality Metrics

### 5.1 Pass Rate

> Percentage of test cases that executed and produced the expected result.

```
Pass Rate = (Tests Passed / Total Tests) × 100
           = (8 / 8) × 100
           = 100%
```

All 8 test cases passed on first run with no regressions.

---

### 5.2 Edge Case Coverage Index

> Proportion of test cases that target boundary conditions, control-character interaction, or non-standard input, rather than the canonical happy-path examples.

Edge cases identified:

| Test | Edge condition |
|---|---|
| TC-05 (`#`) | Empty input — no characters before send |
| TC-06 (`2*#`) | Backspace applied to a single buffered character, leaving empty output |
| TC-07 (`222 2 22#`) | Same-key disambiguation — three independent presses of key `2` in one string |
| TC-08 (`0#`) | Output-space key — result must be a literal space, not an empty string |
| TC-04 (`8 88777444666*664#`) | Mid-sequence backspace embedded inside a full-word decode |

```
Edge Case Coverage Index = (Edge Case Tests / Total Tests) × 100
                         = (5 / 8) × 100
                         = 62.5%
```

---

### 5.3 Defect Density

> Number of defects discovered after implementation was considered complete, relative to the size of the implementation.

```
Defect Density = Defects Found Post-Implementation / Tests Executed
               = 0 / 8
               = 0 defects
```

No bugs were discovered during the test run. The implementation passed all cases on first execution.

---

### 5.4 Test Execution Speed

> Average time taken to execute a single test case.

```
Total execution time  : 22 ms
Number of tests       : 8
Average per test      : 22 ms ÷ 8 = 2.75 ms per test
```

All tests ran well within an acceptable threshold. The low execution time confirms the implementation contains no blocking calls, excessive allocations, or unnecessary computation.

---

## 6. Risk Assessment

| Risk | Likelihood | Impact | Mitigation |
|---|:---:|:---:|---|
| Modulo wrap-around regression if key strings are edited | Low | Medium | Index is computed as `(pressCount - 1) % chars.Length`; changing string length automatically adjusts wrap point |
| Backspace applied to empty buffer throws exception | Low | High | `result.Length > 0` guard is checked before `StringBuilder.Remove` is called |
| Same-key disambiguation fails if separator logic changes | Low | High | TC-07 explicitly tests three space-separated same-key groups |
| `null` input causes `NullReferenceException` | Low | Medium | `ArgumentNullException.ThrowIfNull` guard at method entry; not exercised in this suite but covered by implementation contract |
| No `#` terminator in input | Very Low | Low | Post-loop `Flush()` + `return` handles missing send gracefully |

---

## 7. Test Evidence

A screenshot of the passing test run in the PowerShell terminal is provided as visual confirmation:

![Passed Test Cases](Passed%20Test%20Cases%20SS.png)

*Figure 1 — All 8 test cases reporting* `Passed` *in the `dotnet test` output. Tested manually via PowerShell by Reevan D'Souza.*

The test command used to produce this output:

```powershell
dotnet test .\OldPhonePad.sln --verbosity normal
```

Expected terminal output:

```
Build succeeded.

Test run for ...\OldPhonePad.Tests.dll (.NETCoreApp,Version=v8.0)
Starting test execution, please wait...
A total of 1 test files matched the specified pattern.

  Passed OldPhonePadTests.OldPhonePadInput_ReturnsExpectedOutput("33#","E") [< 1 ms]
  Passed OldPhonePadTests.OldPhonePadInput_ReturnsExpectedOutput("227*#","B") [< 1 ms]
  Passed OldPhonePadTests.OldPhonePadInput_ReturnsExpectedOutput("4433555 555666#","HELLO") [< 1 ms]
  Passed OldPhonePadTests.OldPhonePadInput_ReturnsExpectedOutput("8 88777444666*664#","TURING") [< 1 ms]
  Passed OldPhonePadTests.OldPhonePadInput_ReturnsExpectedOutput("#","") [< 1 ms]
  Passed OldPhonePadTests.OldPhonePadInput_ReturnsExpectedOutput("2*#","") [< 1 ms]
  Passed OldPhonePadTests.OldPhonePadInput_ReturnsExpectedOutput("222 2 22#","CAB") [< 1 ms]
  Passed OldPhonePadTests.OldPhonePadInput_ReturnsExpectedOutput("0#"," ") [< 1 ms]

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 22 ms
```

---

## 8. Verdict

| Item | Result |
|---|---|
| All required test cases executed | ✅ Yes |
| All test cases passed | ✅ Yes |
| No defects identified post-implementation | ✅ Yes |
| Edge case coverage index | ✅ 62.5% (5 / 8) |
| Test execution speed within threshold | ✅ 2.75 ms per test |

### OVERALL VERDICT: ✅ PASS

The OldPhonePad implementation satisfies all specified functional requirements and boundary conditions. The solution is considered ready for submission.

---

*Tested manually via PowerShell by **Reevan D'Souza**.*
