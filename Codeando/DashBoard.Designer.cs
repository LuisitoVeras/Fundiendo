namespace Codeando.Presentation
{
    partial class DashBoard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Button BtnSalir;
            BtnCompilar = new Button();
            panelLineasCodigo = new Panel();
            panelTop = new Panel();
            icbFlechaAtras = new FontAwesome.Sharp.IconButton();
            lblTituloApp = new Label();
            pBoxLineas = new PictureBox();
            flpSideBar = new FlowLayoutPanel();
            panelCodigo = new Panel();
            flpDashBoard = new FlowLayoutPanel();
            panelProblema = new Panel();
            RtbDescripcionProblema = new RichTextBox();
            lblDificultad = new Label();
            lblTituloProblema = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            BtnSalir = new Button();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pBoxLineas).BeginInit();
            panelCodigo.SuspendLayout();
            flpDashBoard.SuspendLayout();
            panelProblema.SuspendLayout();
            SuspendLayout();
            // 
            // BtnSalir
            // 
            BtnSalir.BackColor = Color.Transparent;
            BtnSalir.BackgroundImageLayout = ImageLayout.None;
            BtnSalir.Dock = DockStyle.Right;
            BtnSalir.FlatAppearance.BorderSize = 0;
            BtnSalir.FlatStyle = FlatStyle.Flat;
            BtnSalir.Font = new Font("OCR A Extended", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnSalir.ForeColor = Color.Black;
            BtnSalir.Location = new Point(1756, 0);
            BtnSalir.Name = "BtnSalir";
            BtnSalir.Size = new Size(74, 55);
            BtnSalir.TabIndex = 11;
            BtnSalir.Text = "X";
            BtnSalir.UseVisualStyleBackColor = false;
            BtnSalir.Click += BtnSalir_Click;
            BtnSalir.MouseEnter += BtnSalir_MouseEnter;
            BtnSalir.MouseLeave += BtnSalir_MouseLeave;
            // 
            // BtnCompilar
            // 
            BtnCompilar.BackColor = Color.FromArgb(189, 189, 189);
            BtnCompilar.BackgroundImageLayout = ImageLayout.None;
            BtnCompilar.FlatStyle = FlatStyle.Popup;
            BtnCompilar.Font = new Font("OCR A Extended", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnCompilar.ForeColor = Color.Black;
            BtnCompilar.Location = new Point(303, 680);
            BtnCompilar.Name = "BtnCompilar";
            BtnCompilar.Size = new Size(314, 59);
            BtnCompilar.TabIndex = 6;
            BtnCompilar.Text = "Compílar";
            BtnCompilar.UseVisualStyleBackColor = false;
            BtnCompilar.Click += button1_Click;
            // 
            // panelLineasCodigo
            // 
            panelLineasCodigo.Dock = DockStyle.Top;
            panelLineasCodigo.Location = new Point(10, 10);
            panelLineasCodigo.Name = "panelLineasCodigo";
            panelLineasCodigo.Size = new Size(979, 646);
            panelLineasCodigo.TabIndex = 7;
            panelLineasCodigo.Paint += panelLineasCodigo_Paint;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(icbFlechaAtras);
            panelTop.Controls.Add(BtnSalir);
            panelTop.Controls.Add(lblTituloApp);
            panelTop.Controls.Add(pBoxLineas);
            panelTop.Dock = DockStyle.Top;
            panelTop.ForeColor = SystemColors.ButtonHighlight;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1830, 55);
            panelTop.TabIndex = 9;
            // 
            // icbFlechaAtras
            // 
            icbFlechaAtras.Dock = DockStyle.Right;
            icbFlechaAtras.FlatAppearance.BorderSize = 0;
            icbFlechaAtras.FlatStyle = FlatStyle.Flat;
            icbFlechaAtras.IconChar = FontAwesome.Sharp.IconChar.None;
            icbFlechaAtras.IconColor = Color.Black;
            icbFlechaAtras.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icbFlechaAtras.IconSize = 30;
            icbFlechaAtras.Location = new Point(1662, 0);
            icbFlechaAtras.Name = "icbFlechaAtras";
            icbFlechaAtras.Size = new Size(94, 55);
            icbFlechaAtras.TabIndex = 13;
            icbFlechaAtras.UseVisualStyleBackColor = true;
            icbFlechaAtras.Click += icbFlechaAtras_Click;
            // 
            // lblTituloApp
            // 
            lblTituloApp.AutoSize = true;
            lblTituloApp.BackColor = Color.Transparent;
            lblTituloApp.Font = new Font("OCR A Extended", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloApp.ForeColor = SystemColors.ActiveCaptionText;
            lblTituloApp.Location = new Point(82, 4);
            lblTituloApp.Name = "lblTituloApp";
            lblTituloApp.Size = new Size(272, 46);
            lblTituloApp.TabIndex = 12;
            lblTituloApp.Text = "FUNDIENDO";
            // 
            // pBoxLineas
            // 
            pBoxLineas.BackColor = Color.Transparent;
            pBoxLineas.BackgroundImageLayout = ImageLayout.None;
            pBoxLineas.Image = Properties.Resources.lineas_horizontales_boton;
            pBoxLineas.Location = new Point(12, 3);
            pBoxLineas.Name = "pBoxLineas";
            pBoxLineas.Size = new Size(50, 49);
            pBoxLineas.SizeMode = PictureBoxSizeMode.Zoom;
            pBoxLineas.TabIndex = 10;
            pBoxLineas.TabStop = false;
            pBoxLineas.Click += pBoxLineas_Click;
            pBoxLineas.MouseEnter += pictureBox1_MouseEnter;
            pBoxLineas.MouseLeave += pictureBox1_MouseLeave;
            // 
            // flpSideBar
            // 
            flpSideBar.AutoScroll = true;
            flpSideBar.BackColor = Color.FromArgb(24, 24, 24);
            flpSideBar.Dock = DockStyle.Left;
            flpSideBar.FlowDirection = FlowDirection.TopDown;
            flpSideBar.Location = new Point(3, 3);
            flpSideBar.Name = "flpSideBar";
            flpSideBar.Padding = new Padding(5, 10, 5, 10);
            flpSideBar.Size = new Size(310, 784);
            flpSideBar.TabIndex = 10;
            flpSideBar.WrapContents = false;
            flpSideBar.Paint += flpSideBar_Paint;
            // 
            // panelCodigo
            // 
            panelCodigo.Controls.Add(BtnCompilar);
            panelCodigo.Controls.Add(panelLineasCodigo);
            panelCodigo.Location = new Point(746, 3);
            panelCodigo.Name = "panelCodigo";
            panelCodigo.Padding = new Padding(10);
            panelCodigo.Size = new Size(999, 773);
            panelCodigo.TabIndex = 11;
            // 
            // flpDashBoard
            // 
            flpDashBoard.BackColor = Color.Transparent;
            flpDashBoard.Controls.Add(flpSideBar);
            flpDashBoard.Controls.Add(panelProblema);
            flpDashBoard.Controls.Add(panelCodigo);
            flpDashBoard.Dock = DockStyle.Bottom;
            flpDashBoard.Location = new Point(0, 61);
            flpDashBoard.Name = "flpDashBoard";
            flpDashBoard.Size = new Size(1830, 809);
            flpDashBoard.TabIndex = 12;
            flpDashBoard.Paint += flpDashBoard_Paint;
            // 
            // panelProblema
            // 
            panelProblema.BackColor = Color.FromArgb(41, 41, 44);
            panelProblema.Controls.Add(RtbDescripcionProblema);
            panelProblema.Controls.Add(lblDificultad);
            panelProblema.Controls.Add(lblTituloProblema);
            panelProblema.ForeColor = Color.WhiteSmoke;
            panelProblema.Location = new Point(316, 0);
            panelProblema.Margin = new Padding(0);
            panelProblema.Name = "panelProblema";
            panelProblema.Size = new Size(427, 790);
            panelProblema.TabIndex = 13;
            // 
            // RtbDescripcionProblema
            // 
            RtbDescripcionProblema.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            RtbDescripcionProblema.BackColor = Color.FromArgb(41, 41, 44);
            RtbDescripcionProblema.BorderStyle = BorderStyle.None;
            RtbDescripcionProblema.ForeColor = Color.FromArgb(218, 218, 222);
            RtbDescripcionProblema.Location = new Point(15, 146);
            RtbDescripcionProblema.Name = "RtbDescripcionProblema";
            RtbDescripcionProblema.ReadOnly = true;
            RtbDescripcionProblema.ScrollBars = RichTextBoxScrollBars.Vertical;
            RtbDescripcionProblema.Size = new Size(399, 627);
            RtbDescripcionProblema.TabIndex = 2;
            RtbDescripcionProblema.Text = "";
            // 
            // lblDificultad
            // 
            lblDificultad.AutoSize = true;
            lblDificultad.Font = new Font("OCR A Extended", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDificultad.Location = new Point(48, 100);
            lblDificultad.Name = "lblDificultad";
            lblDificultad.Size = new Size(122, 24);
            lblDificultad.TabIndex = 1;
            lblDificultad.Text = "Temporal";
            // 
            // lblTituloProblema
            // 
            lblTituloProblema.AutoSize = true;
            lblTituloProblema.Font = new Font("OCR A Extended", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloProblema.Location = new Point(26, 28);
            lblTituloProblema.Name = "lblTituloProblema";
            lblTituloProblema.Size = new Size(323, 63);
            lblTituloProblema.TabIndex = 0;
            lblTituloProblema.Text = "Temporal";
            // 
            // DashBoard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(26, 26, 26);
            ClientSize = new Size(1830, 870);
            Controls.Add(panelTop);
            Controls.Add(flpDashBoard);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DashBoard";
            Text = "DashBoard";
            FormClosed += DashBoard_FormClosed;
            Load += DashBoard_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pBoxLineas).EndInit();
            panelCodigo.ResumeLayout(false);
            flpDashBoard.ResumeLayout(false);
            panelProblema.ResumeLayout(false);
            panelProblema.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button BtnCompilar;
        private Panel editorCodigo;
        private Panel panelLineasCodigo;
        private Panel panelTop;
        private PictureBox pBoxLineas;
        private Button BtnSalir;
        private FlowLayoutPanel flpSideBar;
        private Panel panelCodigo;
        private FlowLayoutPanel flpDashBoard;
        private Label lblTituloApp;
        private Panel panelProblema;
        private Label lblTituloProblema;
        private Label lblDificultad;
        private RichTextBox RtbDescripcionProblema;
        private FontAwesome.Sharp.IconButton icbFlechaAtras;
        private System.Windows.Forms.Timer timer1;
    }
}