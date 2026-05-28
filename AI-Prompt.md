# AI Prompt Documentation

**Tool used:** Claude Code by Anthropic  
**Model:** Claude Sonnet 4.6  

---

## Prompt 1 — Project Scaffold

Create a GitHub-ready C# solution folder structure for the OldPhonePad coding challenge inside this project folder with the following layout:

```
OldPhonePad/
├── src/
│   └── OldPhonePad/
│       ├── OldPhonePad.cs
│       └── OldPhonePad.csproj
├── tests/
│   └── OldPhonePad.Tests/
│       ├── OldPhonePadTests.cs
│       └── OldPhonePad.Tests.csproj
├── docs/
│   └── TestSummaryReport.md
├── README.md
├── .gitignore
└── OldPhonePad.sln
```

Use dotnet CLI commands to initialise the solution and projects properly. Just create the structure and empty files for now. No code yet.

---

## Prompt 2 — Implementation and Tests

Now implement the full solution in the existing files.

Fill in `src/OldPhonePad/OldPhonePad.cs`:
- Full keypad dictionary (1-9, 0)
- Read input character by character
- Count consecutive presses of same button → get letter
- Space = pause/separator between same-button letters
- `*` = backspace, delete last character
- `#` = stop and return result
- Full XML documentation on class and method

Fill in `tests/OldPhonePad.Tests/OldPhonePadTests.cs`:

Test these exact cases:
- `33#` → E
- `227*#` → B
- `4433555 555666#` → HELLO
- `8 88777444666*664#` → TURING
- `#` → empty string
- `2*#` → empty string (backspace on single char)
- `222 2 22#` → CAB
- `0#` → single space

Use xUnit. Keep existing namespaces and file locations.

---

## Prompt 3 — Documentation

Now complete the two remaining documents. Follow Iron Software's production-ready standards throughout.

Fill in `README.md` with:
- Project title and description
- Problem explanation (old phone keypad, cycling letters, pause, backspace, send)
- Keypad mapping table
- Design decisions — why Dictionary, why Flush(), why modulo wrapping
- How to build: `dotnet build`
- How to run tests: `dotnet test`
- All 4 examples from the challenge with expected output
- Project folder structure
- Author: Reevan D'Souza

Fill in `docs/TestSummaryReport.md` with:
- Executive summary
- Test objectives and scope
- Test environment: .NET 8.0.421, xUnit 2.7, Windows, PowerShell
- Full test cases table: ID | Input | Expected Output | Actual Output | Status
- All 8 test cases listed
- Reference the screenshot at `docs/Passed Test Cases SS.png` as evidence
- Test results: 8 passed, 0 failed, 0 skipped, duration 22ms
- Define and include these custom quality metrics:
  1. **Pass Rate** — 8/8 = 100%
  2. **Edge Case Coverage Index** — 5 edge cases out of 8 total = 62.5%
  3. **Defect Density** — 0 defects found post implementation
  4. **Test Execution Speed** — 22ms for 8 tests = 2.75ms per test
- Risk assessment section
- Overall verdict: PASS
- Tested manually via PowerShell by Reevan D'Souza

---

## Note on AI Usage

AI was used to scaffold, implement, and document this solution.  
All prompts were written by Reevan D'Souza after independently understanding 
the problem and verifying all 8 test cases manually via PowerShell before submission.
