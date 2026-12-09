using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Codeando.Entidad;
using Codeando.Negocio;

namespace Codeando.Presentation
{
    public partial class ListadoProblemas : Form
    {
        // Guardamos la lista en memoria para filtrarla fácil después
        private List<Problema> listaProblemas = new List<Problema>();
        public bool entrar { get; private set; } = false;
        public Problema problemaElegido { get; private set; } 

        public ListadoProblemas()
        {
            InitializeComponent();
            ConfigurarFormato();
            CargarProblemas();
        }

        #region Lógica y Datos

        private void CargarProblemas()
        {
            NProblema nProblema = new NProblema();
            listaProblemas = nProblema.listarProblemas();

            MostrarProblemas(listaProblemas);
        }

        private void MostrarProblemas(List<Problema> problemas)
        {
            flpProblemas.SuspendLayout();
            flpProblemas.Controls.Clear();

            foreach (Problema prob in problemas)
            {
                TableLayoutPanel tarjeta = CrearTarjeta(prob);
                Label titulo = CrearTitulo(prob.id_problema, prob.titulo_problema);
                Label dificultad = CrearDificultad(prob.dificultad_problema);
                Label descripcion = CrearDescripcion(prob.descripcionCorta_problema);

                // Colocamos cada texto en su columna (columna, fila)
                tarjeta.Controls.Add(titulo, 0, 0);
                tarjeta.Controls.Add(dificultad, 1, 0);
                tarjeta.Controls.Add(descripcion, 2, 0);

                ConectarEventosTarjeta(tarjeta, prob);
                flpProblemas.Controls.Add(tarjeta);
            }

            flpProblemas.ResumeLayout();
            AjustarAnchoTarjetas();
        }

        private void AbrirProblema(Problema prob)
        {
            entrar = true;
            problemaElegido = prob;
            this.Close();
        }

        private async void abrirFormulario(Form form)
        {
            form.Show();
            this.Hide();
        }

        private bool mensajeConfirmar(string pregunta, string palabraConfirmacion)
        {
            DialogResult resultado = MessageBox.Show(pregunta, palabraConfirmacion, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            return resultado == DialogResult.Yes;
        }

        #endregion

        #region Formato y Responsive

        // Centraliza la configuración base del formulario y el contenedor de tarjetas
        private void ConfigurarFormato()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(850, 500);

            flpProblemas.FlowDirection = FlowDirection.TopDown;
            flpProblemas.WrapContents = false;
            flpProblemas.AutoScroll = false;
            flpProblemas.HorizontalScroll.Enabled = false;
            flpProblemas.HorizontalScroll.Visible = false;
            flpProblemas.HorizontalScroll.Maximum = 0;
            flpProblemas.AutoScroll = true;
            flpProblemas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // Recalcula el ancho al abrir el form y cada vez que se redimensiona
            this.Load += (s, e) => AjustarAnchoTarjetas();
            flpProblemas.SizeChanged += (s, e) => AjustarAnchoTarjetas();

            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
            this.WindowState = FormWindowState.Maximized;
        }

        private void AjustarAnchoTarjetas()
        {
            int nuevoAncho = flpProblemas.ClientSize.Width - 16 ;
            if (nuevoAncho < 350) return;

            flpProblemas.SuspendLayout();
            foreach (Control ctrl in flpProblemas.Controls)
            {
                ctrl.Width = nuevoAncho;
            }
            flpProblemas.ResumeLayout();
        }

        private TableLayoutPanel CrearTarjeta(Problema prob)
        {
            TableLayoutPanel tarjeta = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                Height = 82, // Espacio cómodo para 2 líneas de texto
                BackColor = Color.FromArgb(37, 37, 38),
                Margin = new Padding(4, 0, 4, 10),
                Padding = new Padding(14, 8, 14, 8),
                Cursor = Cursors.Hand,
                Tag = prob
            };

            // Columnas proporcionales (responsive)
            tarjeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));   // Título
            tarjeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F)); // Dificultad
            tarjeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));   // Descripción
            tarjeta.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            return tarjeta;
        }

        private Label CrearTitulo(long idProblema, string tituloProblema)
        {
            return new Label
            {
                Text = $"{idProblema}. {tituloProblema}",
                ForeColor = Color.White,
                Font = new Font("Consolas", 11.5f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 0, 10, 0),
                AutoEllipsis = true
            };
        }

        private Label CrearDificultad(string dificultadProblema)
        {
            return new Label
            {
                Text = dificultadProblema,
                ForeColor = ObtenerColorDificultad(dificultadProblema),
                Font = new Font("Consolas", 11f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private Label CrearDescripcion(string descripcionCorta)
        {
            return new Label
            {
                Text = string.IsNullOrWhiteSpace(descripcionCorta) ? "Sin descripción" : descripcionCorta,
                ForeColor = Color.FromArgb(215, 215, 215),
                Font = new Font("Consolas", 10.5f, FontStyle.Regular),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                AutoEllipsis = true
            };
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

        private void ConectarEventosTarjeta(TableLayoutPanel tarjeta, Problema prob)
        {
            EventHandler alHacerClic = (s, e) => AbrirProblema(prob);
            EventHandler alEntrar = (s, e) => tarjeta.BackColor = Color.FromArgb(50, 50, 54);
            EventHandler alSalir = (s, e) =>
            {
                if (!tarjeta.ClientRectangle.Contains(tarjeta.PointToClient(Cursor.Position)))
                {
                    tarjeta.BackColor = Color.FromArgb(37, 37, 38);
                }
            };

            tarjeta.Click += alHacerClic;
            tarjeta.MouseEnter += alEntrar;
            tarjeta.MouseLeave += alSalir;

            foreach (Control ctrl in tarjeta.Controls)
            {
                ctrl.Click += alHacerClic;
                ctrl.MouseEnter += alEntrar;
                ctrl.MouseLeave += alSalir;
            }
        }

        #endregion

        #region Eventos

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            if (mensajeConfirmar("¿Está seguro de que desea salir?", "Confirmar salida"))
            {
                Application.Exit();
            }
        }

        #endregion

        private void BtnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}