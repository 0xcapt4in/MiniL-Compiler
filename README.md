# MiniL Compiler - Phase 2: Syntax Analyzer (Parser)


The application is built using **C# Windows Forms** and utilizes a **Recursive Descent Parsing** algorithm to validate the structural integrity of the source code based on a predefined Context-Free Grammar (CFG)

<div style="display:flex">
  <img src="./example1.png" width="600">
  <img src="./example2.png" width=600>
</div>

## Features
* **Lexical Analysis (Scanner):** Reads the source code and groups characters into meaningful units called **Lexemes**, then classifies them into **Tokens** (Keywords, Identifiers, Numbers, Operators, etc.)
* **Syntax Analysis (Parser):** Consumes the token stream to ensure it strictly adheres to the **MiniL Grammar Rules**
* **Error Detection:** Provides descriptive feedback for syntax errors, identifying the exact point of failure (e.g., "A statement cannot start with a Number")
* **System Integration:** Seamlessly bridges the Scanner and Parser using a shared `Token` object list

## The MiniL Grammar (CFG)
The Parser validates the following rules for the MiniL language

1.  **Program Structure:** `Program → Statements`.
2.  **Statements:** `Statements → Statement ; Statements | ε`.
3.  **Statement Types:** Supports Assignment, Check (Conditional), and Repeat (Looping) statements.
4.  **Declaration & Assignment:** `AssignmentStmt → [num|text] identifier := Expression`.
5.  **Check Statement:** `CheckStmt → check (Condition) {Statements} [otherwise {Statements}]` .
6.  **Repeat Statement:** `RepeatStmt → repeat {Statements} until (Condition)`.
7.  **Arithmetic Expressions:** Implements operator precedence (Level 1: +, -, Level 2: *, /, Level 3: Factors).

## System Architecture
The integration follows a sequential processing model:
1.  **Feeding the Parser:** The Scanner identifies all tokens and passes a `List<Token>` to the Parser.
2.  **Sequential Processing:** The Parser iterates through the list using an index pointer.
3.  **Context Validation:** The Parser distinguishes between valid declarations and invalid structural sequences.
4.  **Feedback:** Triggers an immediate `Syntax Error` if any rule is broken.

## Testing & Results
### Case 1: Valid Structure
**Input:** `num x := 10 + 5 ;`
* **Result:** `Success: Your minil code is correct!`.

### Case 2: Syntax Error
**Input:** `10 := x ;`
* **Error:** `Syntax Error: A statement cannot start with '10' (Number)`.

## How to Run
1.  Clone the repository.
2.  Open the solution in **Visual Studio**.
3.  Build and Run the Windows Forms application.
4.  Enter your MiniL code in the text box and click **Analyze**.