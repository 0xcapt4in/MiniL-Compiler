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
            string inputString = textBox1.Text;

            string keywords = @"\b(num|text|check|otherwise|until|repeat|then)\b";
            string identifiers = @"\b[a-zA-Z][a-zA-Z0-9]*\b";
            string numbers = @"\b[0-9]+\b";
            string operators = @"(:=|==|!=|[\+\-\*/<>])";
            string symbols = @"[;\{\}\(\)]";

            string masterPattern = $"{keywords}|{identifiers}|{numbers}|{operators}|{symbols}";

            DataTable dt = new DataTable();
            dt.Columns.Add("Lexeme");
            dt.Columns.Add("Token Type");

            MatchCollection matches = Regex.Matches(inputString, masterPattern);
            List<Token> allTokens = new List<Token>();

            foreach (Match m in matches)
            {
                string lex = m.Value.Trim();
                string type = "";

                if (Regex.IsMatch(lex, keywords)) type = "Keyword";
                else if (Regex.IsMatch(lex, numbers)) type = "Number";
                else if (Regex.IsMatch(lex, identifiers)) type = "Identifier";
                else if (lex == ":=") type = "Assignment_op";
                else if (lex == "==") type = "Equal_Op";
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

                allTokens.Add(new Token { Value = lex, Type = type });
                dt.Rows.Add(lex, type);
            }

            dataGridView1.DataSource = dt;

            try
            {
                if (allTokens.Count == 0) return;

                MiniLParser parser = new MiniLParser(allTokens);
                parser.ParseProgram();

                MessageBox.Show("Success: Your minil code is correct!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Syntax Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
        private List<Token> tokens;
        private int index = 0;
        private Token currentToken;

        public MiniLParser(List<Token> tokens)
        {
            this.tokens = tokens;
            if (tokens.Count > 0)
                currentToken = tokens[index];
        }

        private void Match(string expected)
        {
            if (index < tokens.Count && (currentToken.Value == expected || currentToken.Type == expected))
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

        public void ParseProgram()
        {
            ParseStatements();
        }

        private void ParseStatements()
        {
            ParseStatement();
            if (index < tokens.Count && currentToken.Value == ";")
            {
                Match(";");
                if (index < tokens.Count && currentToken.Value != "}" && currentToken.Value != "until")
                {
                    ParseStatements();
                }
            }
        }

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

        private void ParseDeclaration()
        {
            if (currentToken.Value == "num") Match("num");
            else Match("text");

            ParseAssignment();
        }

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

        private void ParseCheck()
        {
            Match("check");
            Match("(");
            ParseCondition();
            Match(")");
            ParseBlock();

            if (index < tokens.Count && currentToken.Value == "otherwise")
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
            Match("(");
            ParseCondition();
            Match(")");
        }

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

        private void ParseCondition()
        {
            ParseExpression();

            if (currentToken.Value == "<" || currentToken.Value == ">" || currentToken.Value == "==" || currentToken.Value == "!=")
            {
                Match(currentToken.Value);
                ParseExpression();
            }
            else
            {
                throw new Exception("Expected Relational Operator (<, >, ==, !=)");
            }
        }

        private void ParseExpression()
        {
            ParseTerm();
            while (index < tokens.Count && (currentToken.Value == "+" || currentToken.Value == "-"))
            {
                Match(currentToken.Value);
                ParseTerm();
            }
        }

        private void ParseTerm()
        {
            ParseFactor();
            while (index < tokens.Count && (currentToken.Value == "*" || currentToken.Value == "/"))
            {
                Match(currentToken.Value);
                ParseFactor();
            }
        }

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
    }
}