# MiniL Scanner and Parser Documentation

<div>
  <img src="./example1.png">
</div>
<div>
  <img src="./example2.png">
</div>

## 1. Project Overview

This project implements a simple front-end compiler phase for a small language called **MiniL** using **C# Windows Forms**.

The project combines two main compiler phases:

1. **Lexical Analysis Scanner**
2. **Syntax Analysis Parser**

The scanner reads the input source code from the user, divides it into lexemes, and classifies each lexeme into a token type.
After that, the parser receives the generated list of tokens and checks whether the token sequence follows the MiniL grammar rules.

The main goal of this phase is not only to recognize words, but also to validate the structure of the program according to the required CFG grammar.

---

## 2. User Interface Description

The Windows Forms application contains three main UI elements:

| Component       | Purpose                                        |
| --------------- | ---------------------------------------------- |
| `textBox1`      | Allows the user to enter MiniL source code     |
| `button1`       | Starts the scanning and parsing process        |
| `dataGridView1` | Displays the generated lexemes and token types |

When the user writes MiniL code and clicks the button, the program performs lexical analysis, displays the tokens in the table, then runs the parser to check syntax correctness.

---

## 3. General Workflow of the Code

The workflow of the program is:

1. Read source code from `textBox1`.
2. Use regular expressions to detect valid lexemes.
3. Classify each lexeme into a token type.
4. Store tokens in a `List<Token>`.
5. Display tokens in `dataGridView1`.
6. Send the token list to the parser.
7. Validate the syntax using recursive descent parsing.
8. Show either a success message or a syntax error message.

Example from the code:

```csharp
string inputString = textBox1.Text;

MatchCollection matches = Regex.Matches(inputString, masterPattern);
List<Token> allTokens = new List<Token>();

foreach (Match m in matches)
{
    string lex = m.Value.Trim();
    string type = "";

    // Token classification happens here

    allTokens.Add(new Token { Value = lex, Type = type });
    dt.Rows.Add(lex, type);
}

dataGridView1.DataSource = dt;

MiniLParser parser = new MiniLParser(allTokens);
parser.ParseProgram();
```

This shows that the scanner generates tokens first, then the parser receives these tokens and checks the program structure.

---

# 4. Lexical Analyzer Scanner

## 4.1 Purpose of the Scanner

The scanner is responsible for reading the input as text and dividing it into meaningful units called **lexemes**.

Each lexeme is classified into a token type such as:

* Keyword
* Identifier
* Number
* Operator
* Symbol

The scanner does not check the full structure of the program. It only recognizes individual tokens.

---

## 4.2 Regular Expressions Used in the Scanner

The scanner uses regular expressions to detect different token categories.

Example from the code:

```csharp
string keywords = @"\b(num|text|check|otherwise|until|repeat|then)\b";
string identifiers = @"\b[a-zA-Z][a-zA-Z0-9]*\b";
string numbers = @"\b[0-9]+\b";
string operators = @"(:=|==|!=|=|[\+\-\*/<>])";
string symbols = @"[;\{\}\(\)]";
```

### Explanation

| Regex Variable | Description                                              |
| -------------- | -------------------------------------------------------- |
| `keywords`     | Detects reserved words in MiniL                          |
| `identifiers`  | Detects variable names                                   |
| `numbers`      | Detects integer numbers                                  |
| `operators`    | Detects assignment, arithmetic, and relational operators |
| `symbols`      | Detects semicolon, braces, and parentheses               |

The scanner supports MiniL keywords such as:

```text
num, text, check, otherwise, until, repeat, then
```

---

## 4.3 Master Pattern

All token patterns are combined into one master pattern.

```csharp
string masterPattern = $"{keywords}|{identifiers}|{numbers}|{operators}|{symbols}";
```

This allows the scanner to search for all possible valid tokens in the input source code.

---

## 4.4 Token Classification

After extracting each lexeme, the program determines its token type.

Example from the code:

```csharp
if (Regex.IsMatch(lex, keywords)) type = "Keyword";
else if (Regex.IsMatch(lex, numbers)) type = "Number";
else if (Regex.IsMatch(lex, identifiers)) type = "Identifier";
else if (lex == ":=") type = "Assignment_Op";
else if (lex == "==") type = "Equal_Op";
else if (lex == "=") type = "Equal_Op";
else if (lex == "!=") type = "Not_Equal_Op";
else if (lex == "+") type = "Plus_Op";
else if (lex == "-") type = "Minus_Op";
else if (lex == "*") type = "Multiply_Op";
else if (lex == "/") type = "Divide_Op";
else if (lex == ">") type = "Greater_Than_Op";
else if (lex == "<") type = "Less_Than_Op";
else if (lex == ";") type = "Semicolon";
else if (lex == "(") type = "Left_Paren";
else if (lex == ")") type = "Right_Paren";
else if (lex == "{") type = "Left_Brace";
else if (lex == "}") type = "Right_Brace";
else type = "Unknown";
```

This part proves that the scanner can classify different MiniL tokens correctly.

---

# 5. Token Class

## 5.1 Purpose of the Token Class

The `Token` class is used to store each lexeme with its token type.

Example from the code:

```csharp
public class Token
{
    public string Value { get; set; }
    public string Type { get; set; }
}
```

Each token contains:

| Property | Meaning                                                                        |
| -------- | ------------------------------------------------------------------------------ |
| `Value`  | The actual lexeme, such as `x`, `:=`, or `10`                                  |
| `Type`   | The category of the lexeme, such as `Identifier`, `Number`, or `Assignment_Op` |

Example:

| Lexeme | Token Type    |
| ------ | ------------- |
| `num`  | Keyword       |
| `x`    | Identifier    |
| `:=`   | Assignment_Op |
| `10`   | Number        |
| `;`    | Semicolon     |

This class helps the parser because it receives ready-made token objects instead of raw text.

---

# 6. Lexical Error Handling

## 6.1 Purpose

The modified code checks whether the scanner skipped any invalid characters.

For example, if the user enters:

```text
num x := 10 @;
```

The symbol `@` is not part of the MiniL language.
So the program should report a lexical error.

Example logic from the modified code:

```csharp
if (match.Index != currentPosition)
{
    string invalidPart = inputString.Substring(currentPosition, match.Index - currentPosition).Trim();

    if (!string.IsNullOrWhiteSpace(invalidPart))
    {
        throw new Exception($"Lexical Error: Invalid token '{invalidPart}'");
    }
}
```

This proves that the scanner does not silently ignore invalid characters.

---

# 7. Parser Overview

## 7.1 Purpose of the Parser

The parser receives the list of tokens generated by the scanner and checks whether the source code follows the MiniL grammar.

Unlike the scanner, the parser checks the full structure of the program.

For example, the scanner can recognize this input:

```text
10 := x;
```

But the parser rejects it because an assignment statement must start with an identifier, not a number.

---

## 7.2 Parser Main Variables

The parser uses three important variables:

```csharp
private List<Token> tokens;
private int index = 0;
private Token currentToken;
```

### Explanation

| Variable       | Purpose                                    |
| -------------- | ------------------------------------------ |
| `tokens`       | Stores all tokens generated by the scanner |
| `index`        | Points to the current token position       |
| `currentToken` | Stores the token currently being processed |

This allows the parser to consume tokens one by one.

---

# 8. Match Function

## 8.1 Purpose

The `Match()` function checks whether the current token matches the expected value or expected type.

Example from the code:

```csharp
private void Match(string expected)
{
    if (index < tokens.Count && 
       (currentToken.Value == expected || currentToken.Type == expected))
    {
        index++;

        if (index < tokens.Count)
            currentToken = tokens[index];
    }
    else
    {
        throw new Exception($"Expected '{expected}' but found '{currentToken?.Value}'");
    }
}
```

## 8.2 How It Works

If the current token is correct, the parser moves to the next token.

If the current token is wrong, the parser throws a syntax error.

Example:

```csharp
Match("Identifier");
Match(":=");
ParseExpression();
```

This means the parser expects:

```text
identifier := expression
```

---

# 9. Program Rule

## 9.1 Grammar Rule

```text
Program → Statements
```

## 9.2 Code Implementation

```csharp
public void ParseProgram()
{
    ParseStatements();

    if (index < tokens.Count)
    {
        throw new Exception($"Unexpected token '{currentToken.Value}' after end of program.");
    }
}
```

## 9.3 Explanation

The program starts by parsing a list of statements.

The modified version also checks that no extra tokens remain after parsing.
This is important because it prevents invalid code from being accepted.

Example invalid input:

```text
num x := 10 20;
```

Without end-of-input validation, the parser might accept `num x := 10` and ignore `20`.

With the modified code, this will produce an error.

---

# 10. Statements Rule

## 10.1 Grammar Rule

```text
Statements → Statement State
State → ; Statements | ε
```

## 10.2 Code Implementation

```csharp
private void ParseStatements()
{
    ParseStatement();

    if (index < tokens.Count && currentToken.Value == ";")
    {
        Match(";");

        if (index < tokens.Count && 
            currentToken.Value != "}" && 
            currentToken.Value != "until" &&
            currentToken.Value != "otherwise")
        {
            ParseStatements();
        }
    }
}
```

## 10.3 Explanation

This method parses one statement first.

Then, if it finds a semicolon, it checks whether another statement exists.

It stops when it reaches tokens that usually end a block or structure, such as:

```text
}
until
otherwise
```

This supports multiple statements such as:

```text
num x := 10;
x := x + 5;
```

---

# 11. Statement Types

## 11.1 Supported Statements

The parser supports:

* Declaration statements
* Assignment statements
* Check statements
* Repeat statements
* Block statements

## 11.2 Code Implementation

```csharp
private void ParseStatement()
{
    if (index >= tokens.Count) return;

    if (currentToken.Value == "num" || currentToken.Value == "text")
    {
        ParseDeclaration();
    }
    else if (currentToken.Type == "Identifier")
    {
        ParseAssignment();
    }
    else if (currentToken.Value == "check")
    {
        ParseCheck();
    }
    else if (currentToken.Value == "repeat")
    {
        ParseRepeat();
    }
    else if (currentToken.Value == "{")
    {
        ParseBlock();
    }
    else
    {
        throw new Exception($"A statement cannot start with '{currentToken.Value}' ({currentToken.Type})");
    }
}
```

## 11.3 Explanation

This method decides the type of statement based on the current token.

For example:

| Start Token     | Parser Method        |
| --------------- | -------------------- |
| `num` or `text` | `ParseDeclaration()` |
| Identifier      | `ParseAssignment()`  |
| `check`         | `ParseCheck()`       |
| `repeat`        | `ParseRepeat()`      |
| `{`             | `ParseBlock()`       |

Invalid example:

```text
10 := x;
```

The parser rejects it because a statement cannot start with a number.

---

# 12. Declaration Statement

## 12.1 Purpose

A declaration statement declares a variable and assigns a value to it.

Examples:

```text
num x := 10;
text name := user;
```

## 12.2 Code Implementation

```csharp
private void ParseDeclaration()
{
    if (currentToken.Value == "num") 
        Match("num");
    else 
        Match("text");

    ParseAssignment();
}
```

## 12.3 Explanation

The declaration starts with a data type:

```text
num
text
```

Then the parser expects an assignment.

So this:

```text
num x := 10;
```

is parsed as:

```text
num + identifier + := + expression
```

---

# 13. Assignment Statement

## 13.1 Grammar Rule

```text
AssignmentStmt → identifier := Expression
```

## 13.2 Code Implementation

```csharp
private void ParseAssignment()
{
    if (currentToken.Type != "Identifier")
    {
        throw new Exception($"Cannot assign value to a {currentToken.Type}. It must be an Identifier.");
    }

    Match("Identifier");
    Match(":=");
    ParseExpression();
}
```

## 13.3 Explanation

An assignment must start with an identifier.

Valid example:

```text
x := 10;
```

Invalid example:

```text
10 := x;
```

The invalid example is rejected because `10` is a number, not an identifier.

---

# 14. Check Statement

## 14.1 Grammar Rule

```text
CheckStmt → check Condition then Statements OtherwisePart
OtherwisePart → otherwise Statements | ε
```

## 14.2 Modified Code Implementation

```csharp
private void ParseCheck()
{
    Match("check");
    Match("(");
    ParseCondition();
    Match(")");
    Match("then");
    ParseBlock();

    if (index < tokens.Count && currentToken.Value == "otherwise")
    {
        Match("otherwise");
        ParseBlock();
    }
}
```

## 14.3 Explanation

The modified code now supports the required `then` keyword.

Valid example:

```text
check (x > 10) then { y := 1; } otherwise { y := 2; }
```

Parsing steps:

1. Match `check`
2. Match opening parenthesis `(`
3. Parse condition `x > 10`
4. Match closing parenthesis `)`
5. Match `then`
6. Parse the first block
7. Optionally parse `otherwise` block

This proves that the parser implements the required check statement structure.

---

# 15. Repeat Statement

## 15.1 Grammar Rule

```text
RepeatStmt → repeat Statements until Condition
```

## 15.2 Code Implementation

```csharp
private void ParseRepeat()
{
    Match("repeat");
    ParseBlock();
    Match("until");
    Match("(");
    ParseCondition();
    Match(")");
}
```

## 15.3 Explanation

The repeat statement executes a block until a condition becomes true.

Valid example:

```text
repeat { x := x + 1; } until (x > 10)
```

Parsing steps:

1. Match `repeat`
2. Parse the loop block
3. Match `until`
4. Parse the condition inside parentheses

---

# 16. Block Parsing

## 16.1 Purpose

A block is a group of statements surrounded by braces.

Example:

```text
{
    x := 10;
    y := x + 5;
}
```

## 16.2 Code Implementation

```csharp
private void ParseBlock()
{
    if (currentToken.Value == "{")
    {
        Match("{");
        ParseStatements();
        Match("}");
    }
    else
    {
        ParseStatement();
    }
}
```

## 16.3 Explanation

If the parser finds `{`, it parses all statements inside the block until it reaches `}`.

This allows `check` and `repeat` statements to contain multiple statements.

---

# 17. Condition Parsing

## 17.1 Grammar Rule

```text
Condition → Expression RelOp Expression
RelOp → < | > | = | !=
```

The modified code also supports `==`.

## 17.2 Code Implementation

```csharp
private void ParseCondition()
{
    ParseExpression();

    if (currentToken.Value == "<" || currentToken.Value == ">" ||
        currentToken.Value == "=" || currentToken.Value == "==" ||
        currentToken.Value == "!=")
    {
        Match(currentToken.Value);
        ParseExpression();
    }
    else
    {
        throw new Exception("Expected Relational Operator (<, >, =, ==, !=)");
    }
}
```

## 17.3 Explanation

A condition must contain:

```text
Expression + Relational Operator + Expression
```

Valid examples:

```text
x > 10
x < y
x = 5
x == 5
x != 0
```

Invalid example:

```text
x 10
```

This is invalid because there is no relational operator between `x` and `10`.

---

# 18. Expression Parsing

## 18.1 Grammar Rule

```text
Expression → Term ExpTail
ExpTail → + Term ExpTail | - Term ExpTail | ε
```

## 18.2 Code Implementation

```csharp
private void ParseExpression()
{
    ParseTerm();

    while (index < tokens.Count && 
          (currentToken.Value == "+" || currentToken.Value == "-"))
    {
        Match(currentToken.Value);
        ParseTerm();
    }
}
```

## 18.3 Explanation

This method parses addition and subtraction.

Valid examples:

```text
x + 5
a - b
x + y - 3
```

The loop allows multiple addition and subtraction operations.

---

# 19. Term Parsing

## 19.1 Grammar Rule

```text
Term → Factor TermTail
TermTail → * Factor TermTail | / Factor TermTail | ε
```

## 19.2 Code Implementation

```csharp
private void ParseTerm()
{
    ParseFactor();

    while (index < tokens.Count && 
          (currentToken.Value == "*" || currentToken.Value == "/"))
    {
        Match(currentToken.Value);
        ParseFactor();
    }
}
```

## 19.3 Explanation

This method parses multiplication and division.

Valid examples:

```text
x * 5
y / 2
a * b / c
```

This also gives multiplication and division higher priority than addition and subtraction.

For example:

```text
x + y * 2
```

The parser handles `y * 2` as a term before completing the addition.

---

# 20. Factor Parsing

## 20.1 Grammar Rule

```text
Factor → identifier | number | ( Expression )
```

## 20.2 Code Implementation

```csharp
private void ParseFactor()
{
    if (currentToken.Type == "Identifier") 
        Match("Identifier");

    else if (currentToken.Type == "Number") 
        Match("Number");

    else if (currentToken.Value == "(")
    {
        Match("(");
        ParseExpression();
        Match(")");
    }
    else
    {
        throw new Exception($"Expected Identifier or Number but found {currentToken.Value}");
    }
}
```

## 20.3 Explanation

A factor can be:

* Identifier
* Number
* Expression inside parentheses

Valid examples:

```text
x
10
(x + 5)
```

Invalid example:

```text
x + ;
```

The parser rejects this because after `+`, it expects another factor.

---

# 21. Parser Error Handling

The parser uses exceptions to stop when it finds an invalid structure.

Example from the code:

```csharp
throw new Exception($"A statement cannot start with '{currentToken.Value}' ({currentToken.Type})");
```

Another example:

```csharp
throw new Exception("Expected Relational Operator (<, >, =, ==, !=)");
```

These messages help the user understand the syntax error.

---

# 22. Success and Error Messages

After parsing, the program shows a success message if the code is correct.

Example:

```csharp
MessageBox.Show(
    "Success: Your minil code is correct!",
    "Success",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information
);
```

If there is an error, it shows an error message:

```csharp
catch (Exception ex)
{
    MessageBox.Show(
        "Syntax Error: " + ex.Message,
        "Error",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error
    );
}
```

---

# 23. Evidence That Requirements Are Implemented

## 23.1 Scanner Requirement

### Requirement

The program should scan source code and classify lexemes into tokens.

### Code Evidence

```csharp
MatchCollection matches = Regex.Matches(inputString, masterPattern);

foreach (Match m in matches)
{
    string lex = m.Value.Trim();
    string type = "";

    if (Regex.IsMatch(lex, keywords)) type = "Keyword";
    else if (Regex.IsMatch(lex, numbers)) type = "Number";
    else if (Regex.IsMatch(lex, identifiers)) type = "Identifier";

    allTokens.Add(new Token { Value = lex, Type = type });
    dt.Rows.Add(lex, type);
}
```

### Explanation

This proves that the code extracts lexemes, classifies them, stores them in a token list, and displays them in the table.

---

## 23.2 Token Class Requirement

### Requirement

The scanner and parser should communicate using token objects.

### Code Evidence

```csharp
public class Token
{
    public string Value { get; set; }
    public string Type { get; set; }
}
```

### Explanation

This proves that each lexeme is stored with its type inside a structured object.

---

## 23.3 Parser Input Requirement

### Requirement

The parser should receive the list of tokens from the scanner.

### Code Evidence

```csharp
MiniLParser parser = new MiniLParser(allTokens);
parser.ParseProgram();
```

### Explanation

This proves that the parser does not read raw text directly.
Instead, it receives the token list generated by the scanner.

---

## 23.4 Assignment Statement Requirement

### Requirement

The parser should support:

```text
identifier := Expression
```

### Code Evidence

```csharp
private void ParseAssignment()
{
    Match("Identifier");
    Match(":=");
    ParseExpression();
}
```

### Explanation

This proves that assignment statements are implemented according to the grammar.

---

## 23.5 Check Statement Requirement

### Requirement

The parser should support:

```text
check Condition then Statements otherwise Statements
```

### Code Evidence

```csharp
private void ParseCheck()
{
    Match("check");
    Match("(");
    ParseCondition();
    Match(")");
    Match("then");
    ParseBlock();

    if (index < tokens.Count && currentToken.Value == "otherwise")
    {
        Match("otherwise");
        ParseBlock();
    }
}
```

### Explanation

This proves that the parser supports `check`, condition parsing, `then`, and optional `otherwise`.

---

## 23.6 Repeat Statement Requirement

### Requirement

The parser should support:

```text
repeat Statements until Condition
```

### Code Evidence

```csharp
private void ParseRepeat()
{
    Match("repeat");
    ParseBlock();
    Match("until");
    Match("(");
    ParseCondition();
    Match(")");
}
```

### Explanation

This proves that the parser supports repeat-until loops.

---

## 23.7 Expression Requirement

### Requirement

The parser should support arithmetic expressions with operator precedence.

### Code Evidence

```csharp
private void ParseExpression()
{
    ParseTerm();

    while (index < tokens.Count && 
          (currentToken.Value == "+" || currentToken.Value == "-"))
    {
        Match(currentToken.Value);
        ParseTerm();
    }
}
```

```csharp
private void ParseTerm()
{
    ParseFactor();

    while (index < tokens.Count && 
          (currentToken.Value == "*" || currentToken.Value == "/"))
    {
        Match(currentToken.Value);
        ParseFactor();
    }
}
```

### Explanation

This proves that the parser handles arithmetic expressions and gives multiplication/division higher priority than addition/subtraction.

---

## 23.8 Factor Requirement

### Requirement

The parser should support:

```text
identifier | number | ( Expression )
```

### Code Evidence

```csharp
private void ParseFactor()
{
    if (currentToken.Type == "Identifier") Match("Identifier");
    else if (currentToken.Type == "Number") Match("Number");
    else if (currentToken.Value == "(")
    {
        Match("(");
        ParseExpression();
        Match(")");
    }
    else
    {
        throw new Exception($"Expected Identifier or Number but found {currentToken.Value}");
    }
}
```

### Explanation

This proves that identifiers, numbers, and parenthesized expressions are supported.

---

# 24. Test Cases

## Test Case 1: Valid Declaration

### Input

```text
num x := 10;
```

### Expected Output

```text
Success: Your minil code is correct!
```

### Reason

The statement follows the declaration and assignment structure.

---

## Test Case 2: Valid Assignment

### Input

```text
x := 5 + 3;
```

### Expected Output

```text
Success: Your minil code is correct!
```

### Reason

The assignment starts with an identifier, followed by `:=`, then a valid expression.

---

## Test Case 3: Valid Multiple Statements

### Input

```text
num x := 10;
x := x + 5;
```

### Expected Output

```text
Success: Your minil code is correct!
```

### Reason

The parser supports multiple statements separated by semicolons.

---

## Test Case 4: Valid Check Statement

### Input

```text
check (x > 10) then { y := 1; } otherwise { y := 2; }
```

### Expected Output

```text
Success: Your minil code is correct!
```

### Reason

The statement follows the required check structure with `then` and optional `otherwise`.

---

## Test Case 5: Valid Repeat Statement

### Input

```text
repeat { x := x + 1; } until (x > 10)
```

### Expected Output

```text
Success: Your minil code is correct!
```

### Reason

The statement follows the repeat-until structure.

---

## Test Case 6: Invalid Statement Starter

### Input

```text
10 := x;
```

### Expected Output

```text
Syntax Error: A statement cannot start with '10' (Number)
```

### Reason

A statement cannot start with a number.

---

## Test Case 7: Missing Assignment Operator

### Input

```text
num x 10;
```

### Expected Output

```text
Syntax Error: Expected ':=' but found '10'
```

### Reason

After an identifier in a declaration, the parser expects the assignment operator `:=`.

---

## Test Case 8: Missing Relational Operator

### Input

```text
check (x 10) then { y := 1; }
```

### Expected Output

```text
Syntax Error: Expected Relational Operator (<, >, =, ==, !=)
```

### Reason

The condition must contain a relational operator between two expressions.

---

## Test Case 9: Invalid Extra Token

### Input

```text
num x := 10 20;
```

### Expected Output

```text
Syntax Error: Unexpected token '20' after end of program.
```

### Reason

The parser should not accept extra tokens after a complete valid statement.

---

## Test Case 10: Lexical Error

### Input

```text
num x := 10 @;
```

### Expected Output

```text
Lexical Error: Invalid token '@'
```

### Reason

The symbol `@` is not part of the MiniL language.

---

# 25. Conclusion

This project successfully implements a scanner and parser for the MiniL language.

The scanner converts source code into a list of classified tokens using regular expressions.
The parser then checks whether these tokens follow the required grammar rules using recursive descent parsing.

The final version supports:

* Variable declarations using `num` and `text`
* Assignment statements
* Arithmetic expressions
* Conditions
* `check then otherwise` statements
* `repeat until` loops
* Blocks using braces
* Syntax error detection
* Lexical error detection
* End-of-input validation

Therefore, the implementation satisfies the main requirements of the MiniL parser phase and demonstrates the connection between lexical analysis and syntax analysis.
