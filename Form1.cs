using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string inputString = textBox1.Text;

                string keywords = @"\b(num|text|check|otherwise|until|repeat|then)\b";
                string identifiers = @"\b[a-zA-Z][a-zA-Z0-9]*\b";
                string numbers = @"\b[0-9]+\b";
                string operators = @"(:=|==|!=|=|[\+\-\*/<>])";
                string symbols = @"[;\{\}\(\)]";
                string masterPattern = $"{keywords}|{identifiers}|{numbers}|{operators}|{symbols}";

                DataTable dt = new DataTable();
                dt.Columns.Add("Lexeme");
                dt.Columns.Add("Token Type");

                MatchCollection matches = Regex.Matches(inputString, masterPattern);
                List<Token> allTokens = new List<Token>();

                int lastIndex = 0;

                foreach (Match m in matches)
                {
                    // Detect unsupported characters between valid tokens.
                    string skippedText = inputString.Substring(lastIndex, m.Index - lastIndex);
                    if (!string.IsNullOrWhiteSpace(skippedText))
                    {
                        throw new Exception($"Lexical Error: Unknown token '{skippedText.Trim()}'");
                    }

                    string lex = m.Value.Trim();
                    string type = GetTokenType(lex, keywords, numbers, identifiers);

                    allTokens.Add(new Token { Value = lex, Type = type });
                    dt.Rows.Add(lex, type);

                    lastIndex = m.Index + m.Length;
                }

                // Detect unsupported characters after the last valid token.
                if (lastIndex < inputString.Length)
                {
                    string remainingText = inputString.Substring(lastIndex);
                    if (!string.IsNullOrWhiteSpace(remainingText))
                    {
                        throw new Exception($"Lexical Error: Unknown token '{remainingText.Trim()}'");
                    }
                }

                dataGridView1.DataSource = dt;

                if (allTokens.Count == 0)
                {
                    MessageBox.Show("Please enter MiniL code first.", "Empty Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MiniLParser parser = new MiniLParser(allTokens);
                parser.ParseProgram();

                MessageBox.Show("Success: Your MiniL code is correct!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetTokenType(string lex, string keywords, string numbers, string identifiers)
        {
            if (Regex.IsMatch(lex, keywords)) return "Keyword";
            if (Regex.IsMatch(lex, numbers)) return "Number";
            if (Regex.IsMatch(lex, identifiers)) return "Identifier";
            if (lex == ":=") return "Assignment_Op";
            if (lex == "==" || lex == "=") return "Equal_Op";
            if (lex == "!=") return "Not_Equal_Op";
            if (lex == "+") return "Plus_Op";
            if (lex == "-") return "Minus_Op";
            if (lex == "*") return "Multiply_Op";
            if (lex == "/") return "Divide_Op";
            if (lex == ">") return "Greater_Than_Op";
            if (lex == "<") return "Less_Than_Op";
            if (lex == ";") return "Semicolon";
            if (lex == "(") return "Left_Paren";
            if (lex == ")") return "Right_Paren";
            if (lex == "{") return "Left_Brace";
            if (lex == "}") return "Right_Brace";
            return "Unknown";
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void Form1_Load(object sender, EventArgs e) { }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }

    public class Token
    {
        public string Value { get; set; }
        public string Type { get; set; }
    }

    public class MiniLParser
    {
        private readonly List<Token> tokens;
        private int index = 0;
        private Token currentToken;

        public MiniLParser(List<Token> tokens)
        {
            this.tokens = tokens;
            if (tokens.Count > 0)
                currentToken = tokens[index];
        }

        private bool HasTokens()
        {
            return index < tokens.Count;
        }

        private void MoveNext()
        {
            index++;
            if (index < tokens.Count)
                currentToken = tokens[index];
            else
                currentToken = null;
        }

        private void Match(string expected)
        {
            if (HasTokens() && (currentToken.Value == expected || currentToken.Type == expected))
            {
                MoveNext();
            }
            else
            {
                string found = currentToken == null ? "End of input" : currentToken.Value;
                throw new Exception($"Expected '{expected}' but found '{found}'");
            }
        }

        public void ParseProgram()
        {
            ParseStatements();

            // Important validation: no extra tokens are allowed after a valid program.
            if (HasTokens())
            {
                throw new Exception($"Unexpected token '{currentToken.Value}' after end of program.");
            }
        }

        private void ParseStatements()
        {
            ParseStatement();

            while (HasTokens() && currentToken.Value == ";")
            {
                Match(";");

                // Stop when the current statement list ends.
                if (!HasTokens() || currentToken.Value == "}" || currentToken.Value == "until" || currentToken.Value == "otherwise")
                    break;

                ParseStatement();
            }
        }

        private void ParseStatement()
        {
            if (!HasTokens()) return;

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

        private void ParseDeclaration()
        {
            if (currentToken.Value == "num") Match("num");
            else Match("text");

            ParseAssignment();
        }

        private void ParseAssignment()
        {
            if (!HasTokens() || currentToken.Type != "Identifier")
            {
                string found = currentToken == null ? "End of input" : currentToken.Type;
                throw new Exception($"Cannot assign value to a {found}. It must be an Identifier.");
            }

            Match("Identifier");
            Match(":=");
            ParseExpression();
        }

        private void ParseCheck()
        {
            Match("check");

            // Supports both forms:
            // check (x > 10) then { y := 1; }
            // check (x > 10) { y := 1; }
            ParseConditionWithOptionalParentheses();

            if (HasTokens() && currentToken.Value == "then")
                Match("then");

            ParseBlock();

            if (HasTokens() && currentToken.Value == "otherwise")
            {
                Match("otherwise");
                ParseBlock();
            }
        }

        private void ParseRepeat()
        {
            Match("repeat");
            ParseBlock();
            Match("until");
            ParseConditionWithOptionalParentheses();
        }

        private void ParseBlock()
        {
            if (HasTokens() && currentToken.Value == "{")
            {
                Match("{");

                if (HasTokens() && currentToken.Value != "}")
                    ParseStatements();

                Match("}");
            }
            else
            {
                ParseStatement();
            }
        }

        private void ParseConditionWithOptionalParentheses()
        {
            if (HasTokens() && currentToken.Value == "(")
            {
                Match("(");
                ParseCondition();
                Match(")");
            }
            else
            {
                ParseCondition();
            }
        }

        private void ParseCondition()
        {
            ParseExpression();

            if (HasTokens() &&
                (currentToken.Value == "<" || currentToken.Value == ">" ||
                 currentToken.Value == "=" || currentToken.Value == "==" ||
                 currentToken.Value == "!="))
            {
                Match(currentToken.Value);
                ParseExpression();
            }
            else
            {
                throw new Exception("Expected Relational Operator (<, >, =, ==, !=)");
            }
        }

        private void ParseExpression()
        {
            ParseTerm();

            while (HasTokens() && (currentToken.Value == "+" || currentToken.Value == "-"))
            {
                Match(currentToken.Value);
                ParseTerm();
            }
        }

        private void ParseTerm()
        {
            ParseFactor();

            while (HasTokens() && (currentToken.Value == "*" || currentToken.Value == "/"))
            {
                Match(currentToken.Value);
                ParseFactor();
            }
        }

        private void ParseFactor()
        {
            if (!HasTokens())
            {
                throw new Exception("Expected Identifier, Number, or Expression but found End of input");
            }

            if (currentToken.Type == "Identifier")
            {
                Match("Identifier");
            }
            else if (currentToken.Type == "Number")
            {
                Match("Number");
            }
            else if (currentToken.Value == "(")
            {
                Match("(");
                ParseExpression();
                Match(")");
            }
            else
            {
                throw new Exception($"Expected Identifier or Number but found '{currentToken.Value}'");
            }
        }
    }
}
