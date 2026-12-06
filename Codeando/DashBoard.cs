using Codeando.Negocio;
using ScintillaNET;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Codeando.Presentation
{
    public partial class DashBoard : Form
    {

        private Scintilla editorCodigo1;

        public DashBoard()
        {
            InitializeComponent();
            InicializarEditor();
        }

        private void DashBoard_FormClosed(object sender, FormClosedEventArgs e)
        {
            //Close unicamente temporal en lo que se hace un Front más decente (Esto no es necesariamente la mejor opción)
            Application.Exit();
        }

        #region metodos

        private void InicializarEditor()
        {
            editorCodigo1 = new Scintilla();

            editorCodigo1.LexerName = "cpp";
            editorCodigo1.StyleResetDefault();
            editorCodigo1.Styles[Style.Default].Font = "Consolas";
            editorCodigo1.Styles[Style.Default].Size = 11;
            editorCodigo1.Styles[Style.Default].BackColor = Color.FromArgb(30, 30, 30);
            editorCodigo1.Styles[Style.Default].ForeColor = Color.White;
            editorCodigo1.StyleClearAll();

            editorCodigo1.CaretForeColor = Color.White;
            editorCodigo1.CaretWidth = 2;
            editorCodigo1.CaretLineVisible = true;
            editorCodigo1.CaretLineBackColor = Color.FromArgb(45, 45, 48);

            editorCodigo1.UseTabs = false;
            editorCodigo1.TabWidth = 4;
            editorCodigo1.IndentWidth = 4;
            editorCodigo1.TabIndents = true;

            editorCodigo1.Styles[Style.BraceLight].BackColor = Color.FromArgb(65, 65, 65);
            editorCodigo1.Styles[Style.BraceLight].ForeColor = Color.Yellow;
            editorCodigo1.Styles[Style.BraceBad].ForeColor = Color.Red;

            editorCodigo1.UpdateUI += (s, e) =>
            {
                int pos = editorCodigo1.CurrentPosition;
                int bracePos1 = -1;
                if (pos > 0 && "()[]{}".IndexOf((char)editorCodigo1.GetCharAt(pos - 1)) != -1)
                    bracePos1 = pos - 1;
                else if ("()[]{}".IndexOf((char)editorCodigo1.GetCharAt(pos)) != -1)
                    bracePos1 = pos;

                if (bracePos1 >= 0)
                {
                    int bracePos2 = editorCodigo1.BraceMatch(bracePos1);
                    if (bracePos2 == Scintilla.InvalidPosition)
                        editorCodigo1.BraceBadLight(bracePos1);
                    else
                        editorCodigo1.BraceHighlight(bracePos1, bracePos2);
                }
                else
                {
                    editorCodigo1.BraceHighlight(Scintilla.InvalidPosition, Scintilla.InvalidPosition);
                }
            };

            editorCodigo1.CharAdded += (s, e) =>
            {
                if (e.Char == '\n')
                {
                    int lineaActual = editorCodigo1.LineFromPosition(editorCodigo1.CurrentPosition);
                    if (lineaActual > 0)
                    {
                        int indentacionAnterior = editorCodigo1.Lines[lineaActual - 1].Indentation;
                        string textoLineaAnterior = editorCodigo1.Lines[lineaActual - 1].Text.TrimEnd();

                        if (textoLineaAnterior.EndsWith("{"))
                        {
                            indentacionAnterior += 4;
                        }

                        editorCodigo1.Lines[lineaActual].Indentation = indentacionAnterior;
                        editorCodigo1.GotoPosition(editorCodigo1.Lines[lineaActual].IndentPosition);
                    }
                }
                else if (e.Char == '}')
                {
                    int lineaActual = editorCodigo1.LineFromPosition(editorCodigo1.CurrentPosition);
                    string textoAntes = editorCodigo1.Lines[lineaActual].Text.Trim();
                    if (textoAntes == "}" && editorCodigo1.Lines[lineaActual].Indentation >= 4)
                    {
                        editorCodigo1.Lines[lineaActual].Indentation -= 4;
                    }
                }
            };

            editorCodigo1.Styles[Style.Cpp.Word].ForeColor = Color.FromArgb(86, 156, 214);
            editorCodigo1.Styles[Style.Cpp.Word2].ForeColor = Color.FromArgb(78, 201, 176);
            editorCodigo1.Styles[Style.Cpp.String].ForeColor = Color.FromArgb(214, 157, 133);
            editorCodigo1.Styles[Style.Cpp.CommentLine].ForeColor = Color.FromArgb(87, 166, 74);

            editorCodigo1.SetKeywords(0, "public private class void int string bool return if else for while using namespace new");
            editorCodigo1.SetKeywords(1, "Console List");

            editorCodigo1.Margins[0].Width = 35;
            editorCodigo1.Styles[Style.LineNumber].BackColor = Color.FromArgb(30, 30, 30);
            editorCodigo1.Styles[Style.LineNumber].ForeColor = Color.Gray;

            editorCodigo1.Text = "using System;\r\n\r\npublic class Solution\r\n{\r\n    public void Prueba()\r\n    {\r\n        Console.WriteLine(\"Hola\");\r\n    }\r\n}";
            editorCodigo1.Dock = DockStyle.Fill;
            panel1.Controls.Add(editorCodigo1);
        }


        public void ponerTextoCodigo(string codigo)
        {
            NCompilacion compilador = new NCompilacion();
        }


        #endregion

        private void DashBoard_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ponerTextoCodigo(editorCodigo1.Text);
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
