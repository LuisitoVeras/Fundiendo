using Codeando.Entidad;
using Codeando.Negocio;
using ScintillaNET;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace Codeando.Presentation
{
    public partial class DashBoard : Form
    {
        public bool volver { get; private set; } = false;

        public Problema problemaelegido;
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private Scintilla editorCodigo1;
        private Image imagenOriginal;

        public DashBoard()
        {
            InitializeComponent();

            // ===== Configuración del layout (lo nuevo) =====
            panelTop.Dock = DockStyle.Top;

            flpDashBoard.Dock = DockStyle.Fill;
            flpDashBoard.Padding = Padding.Empty;
            flpDashBoard.Margin = Padding.Empty;
            flpDashBoard.WrapContents = false;
            flpDashBoard.AutoScroll = false;
            flpDashBoard.FlowDirection = FlowDirection.LeftToRight;

            flpSideBar.Margin = new Padding(0);
            panelProblema.Margin = new Padding(0);
            panelCodigo.Margin = new Padding(0);

            flpDashBoard.BringToFront();
            // ================================================

            InicializarEditor();

            panelTop.MouseDown += MoverVentana_MouseDown;
            lblTituloApp.MouseDown += MoverVentana_MouseDown;

            this.WindowState = FormWindowState.Maximized;

            this.Resize += (s, e) => EstirarDashboard();
        }

        private void DashBoard_FormClosed(object sender, FormClosedEventArgs e)
        {
            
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
            panelLineasCodigo.Controls.Add(editorCodigo1);
        }

        private void InicializarFlechaAtras()
        {
            icbFlechaAtras.IconChar = IconChar.ArrowLeft;
            icbFlechaAtras.IconSize = 20;
        }
        private void EstirarDashboard()
        {
            if (this.ClientSize.Width <= 100 || this.ClientSize.Height <= 100) return;

            int altoColumna = flpDashBoard.ClientSize.Height;
            flpSideBar.Height = altoColumna;
            panelProblema.Height = altoColumna;
            panelCodigo.Height = altoColumna;

            BtnCompilar.Top = panelCodigo.ClientSize.Height - BtnCompilar.Height - 12;
            panelLineasCodigo.Height = BtnCompilar.Top - panelLineasCodigo.Top - 12;

            AjustarTitulo(lblTituloProblema.Text);
        }

        public void ponerTextoCodigo(string codigo)
        {
            NCompilacion compilador = new NCompilacion();
        }




        #endregion

        #region variables globales
        //SoundPlayer sonidoMinecraft = new SoundPlayer(
        //        "C:\\Sonidos Codeando\\minecraft-click_HRhlZ0U6.wav"
        //        );
        #endregion

        #region Metodos

        private void mensajeOk(string mensaje)
        {
            MessageBox.Show(mensaje, "Iniciar Sesion", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mensajeError(string mensaje)
        {
            MessageBox.Show(mensaje, "Iniciar Sesion", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void abrirFormulario(Form form)
        {
            form.Show();
            this.Hide();
        }

        public void EmitirSonidoMinecraft()
        {
            //sonidoMinecraft.Play();
        }

        private bool mensajeConfirmar(string pregunta, string palabraConfirmacion)
        {
            DialogResult resultado = MessageBox.Show(pregunta, palabraConfirmacion, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                return true;
            }

            return false;
        }

        private void cargarProblemas()
        {
            NProblema problema = new NProblema();
            List<Problema> listaProblemas = problema.listarProblemas();

            foreach (Problema prob in listaProblemas)
            {
                Panel tarjeta = crearTarjeta(prob, flpSideBar);
                Label titulo = crearTitulo(prob.id_problema, prob.titulo_problema, tarjeta.Width);
                Label dificultad = crearDificultad(prob.dificultad_problema);

                tarjeta.Controls.Add(titulo);

                dificultad.Location = new Point(10, titulo.Bottom + 4);
                tarjeta.Controls.Add(dificultad);

                tarjeta.Height = dificultad.Bottom + 8;

                flpSideBar.Controls.Add(tarjeta);

                tarjeta.Click += (s, e) => SeleccionarProblema(prob);
                titulo.Click += (s, e) => SeleccionarProblema(prob);
                dificultad.Click += (s, e) => SeleccionarProblema(prob);
            }
        }

        private Panel crearTarjeta(Problema prob, FlowLayoutPanel sidebar)
        {
            int ancho = sidebar.ClientSize.Width - 20;

            Panel tarjeta = new Panel
            {
                Width = ancho,
                Height = 60,
                BackColor = Color.FromArgb(37, 37, 38),
                Margin = new Padding(4, 0, 4, 8),
                Cursor = Cursors.Hand,
                Tag = prob
            };

            return tarjeta;
        }

        private Label crearTitulo(long idProblema, string tituloProblema, int anchoTarjeta)
        {
            Label lblTitulo = new Label
            {
                Text = $"{idProblema}. {tituloProblema}",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(10, 8),
                AutoSize = true,

                MaximumSize = new Size(anchoTarjeta - 20, 0)
            };

            return lblTitulo;
        }

        private Label crearDificultad(string dificultadProblema)
        {
            Label lblDificultad = new Label
            {
                Text = dificultadProblema,
                ForeColor = ObtenerColorDificultad(dificultadProblema),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                AutoSize = true
            };

            return lblDificultad;
        }

        private Color ObtenerColorDificultad(string dificultad)
        {
            switch (dificultad?.ToLower())
            {
                case "fácil": return Color.FromArgb(0, 184, 163);
                case "media": return Color.FromArgb(255, 192, 30);
                case "difícil": return Color.FromArgb(255, 55, 95);
                default: return Color.LightGray;
            }
        }

        #endregion

        private void DashBoard_Load(object sender, EventArgs e)
        {
            EstirarDashboard();
            SeleccionarProblema(problemaelegido);
            cargarProblemas();
            InicializarFlechaAtras();

            // Selecciona el primer problema automáticamente al abrir (opcional, pero evita que se vea "Temporal")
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

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            imagenOriginal = pBoxLineas.Image;

            pBoxLineas.Image = OscurecerImagen(imagenOriginal, 0.75f);
            pBoxLineas.Cursor = Cursors.Hand;

        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            pBoxLineas.Image = imagenOriginal;
        }

        private Bitmap OscurecerImagen(Image img, float brillo)
        {
            Bitmap bmpOscuro = new Bitmap(img.Width, img.Height);

            using (Graphics g = Graphics.FromImage(bmpOscuro))
            {
                float[][] matriz = {
            new float[] {brillo, 0, 0, 0, 0},
            new float[] {0, brillo, 0, 0, 0},
            new float[] {0, 0, brillo, 0, 0},
            new float[] {0, 0, 0, 1, 0},
            new float[] {0, 0, 0, 0, 1}
        };

                var atributos = new System.Drawing.Imaging.ImageAttributes();
                atributos.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix(matriz));

                g.DrawImage(img,
                    new Rectangle(0, 0, img.Width, img.Height),
                    0, 0, img.Width, img.Height,
                    GraphicsUnit.Pixel,
                    atributos);
            }

            return bmpOscuro;
        }

        private void BtnSalir_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Control btn)
            {
                btn.BackColor = Color.Silver;
            }
        }

        private void BtnSalir_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Control btn)
            {
                btn.BackColor = Color.Transparent;
            }

        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            if (mensajeConfirmar("¿Está seguro de que desea salir?", "Confirmar salida"))
            {
                Application.Exit();
            }
        }

        private void txtDescripcionProblema_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelProblema1_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Control panel)
            {
                panel.BackColor = Color.FromArgb(48, 48, 52);
            }
        }

        private void panelProblema1_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Control panel)
            {
                panel.BackColor = Color.FromArgb(37, 37, 38);
            }
        }

        private void pBoxLineas_Click(object sender, EventArgs e)
        {
            if (flpSideBar.Visible) flpSideBar.Visible = false;
            else flpSideBar.Visible = true;
        }

        private void flpDashBoard_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flpSideBar_Paint(object sender, PaintEventArgs e)
        {

        }

        public void SeleccionarProblema(Problema prob)
        {
            if (prob == null || editorCodigo1 == null || editorCodigo1.IsDisposed) return;

            AjustarTitulo(prob.titulo_problema ?? "");

            lblTituloProblema.Text = prob.titulo_problema ?? "";
            lblDificultad.Text = prob.dificultad_problema ?? "";
            lblDificultad.ForeColor = ObtenerColorDificultad(lblDificultad.Text);
            RtbDescripcionProblema.Text = prob.descripcion_problema ?? "";

            // ScintillaNET falla si le pasas null; usa ?? string.Empty
            editorCodigo1.Text = prob.setup_problema ?? string.Empty;
        }

        private void AjustarTitulo(string nuevoTitulo)
        {
            if (panelProblema.ClientSize.Width <= 40) return;

            // 1. Tamaño fijo legible
            lblTituloProblema.Font = new Font(lblTituloProblema.Font.FontFamily, 18f, lblTituloProblema.Font.Style);

            // 2. Activa el salto de línea por palabra al ancho exacto del panel
            lblTituloProblema.AutoSize = true;
            int anchoMaximo = panelProblema.ClientSize.Width - (lblTituloProblema.Left * 2);
            lblTituloProblema.MaximumSize = new Size(anchoMaximo, 0);

            lblTituloProblema.Text = nuevoTitulo;

            // 3. Empuja la dificultad y RtbDescripcionProblema debajo de donde terminó el título
            lblDificultad.Top = lblTituloProblema.Bottom + 8;
            RtbDescripcionProblema.Top = lblDificultad.Bottom + 16;
            RtbDescripcionProblema.Height = panelProblema.ClientSize.Height - RtbDescripcionProblema.Top - 16;
        }

        private void MoverVentana_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void panelLineasCodigo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void icbFlechaAtras_Click(object sender, EventArgs e)
        {
            volver = true;
            this.Close();
        }
    }
}
