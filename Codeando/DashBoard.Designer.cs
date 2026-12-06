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
            Button BtnSalir;
            BtnCompilar = new Button();
            panelLineasCodigo = new Panel();
            panelTop = new Panel();
            pBoxLineas = new PictureBox();
            panelProblema1 = new Panel();
            txtDescripcionProblema = new Label();
            flpSideBar = new FlowLayoutPanel();
            panelCodigo = new Panel();
            flpDashBoard = new FlowLayoutPanel();
            BtnSalir = new Button();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pBoxLineas).BeginInit();
            panelProblema1.SuspendLayout();
            flpSideBar.SuspendLayout();
            panelCodigo.SuspendLayout();
            flpDashBoard.SuspendLayout();
            SuspendLayout();
            // 
            // BtnSalir
            // 
            BtnSalir.BackColor = Color.Transparent;
            BtnSalir.BackgroundImageLayout = ImageLayout.None;
            BtnSalir.FlatAppearance.BorderSize = 0;
            BtnSalir.FlatStyle = FlatStyle.Flat;
            BtnSalir.Font = new Font("OCR A Extended", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnSalir.ForeColor = Color.Black;
            BtnSalir.Location = new Point(1454, 0);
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
            BtnCompilar.Location = new Point(206, 673);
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
            panelLineasCodigo.Size = new Size(691, 646);
            panelLineasCodigo.TabIndex = 7;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(BtnSalir);
            panelTop.Controls.Add(pBoxLineas);
            panelTop.Dock = DockStyle.Top;
            panelTop.ForeColor = SystemColors.ButtonHighlight;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1528, 55);
            panelTop.TabIndex = 9;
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
            // panelProblema1
            // 
            panelProblema1.BackColor = Color.FromArgb(37, 37, 38);
            panelProblema1.Controls.Add(txtDescripcionProblema);
            panelProblema1.Location = new Point(8, 13);
            panelProblema1.Name = "panelProblema1";
            panelProblema1.Padding = new Padding(5, 10, 5, 10);
            panelProblema1.Size = new Size(290, 69);
            panelProblema1.TabIndex = 0;
            panelProblema1.MouseEnter += panelProblema1_MouseEnter;
            panelProblema1.MouseLeave += panelProblema1_MouseLeave;
            // 
            // txtDescripcionProblema
            // 
            txtDescripcionProblema.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtDescripcionProblema.AutoSize = true;
            txtDescripcionProblema.Font = new Font("OCR A Extended", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescripcionProblema.ForeColor = Color.FromArgb(241, 241, 241);
            txtDescripcionProblema.Location = new Point(58, 18);
            txtDescripcionProblema.Name = "txtDescripcionProblema";
            txtDescripcionProblema.Size = new Size(158, 32);
            txtDescripcionProblema.TabIndex = 0;
            txtDescripcionProblema.Text = "temporal";
            txtDescripcionProblema.Click += txtDescripcionProblema_Click;
            // 
            // flpSideBar
            // 
            flpSideBar.AutoScroll = true;
            flpSideBar.BackColor = Color.FromArgb(24, 24, 24);
            flpSideBar.Controls.Add(panelProblema1);
            flpSideBar.Dock = DockStyle.Left;
            flpSideBar.FlowDirection = FlowDirection.TopDown;
            flpSideBar.Location = new Point(3, 3);
            flpSideBar.Name = "flpSideBar";
            flpSideBar.Padding = new Padding(5, 10, 5, 10);
            flpSideBar.Size = new Size(313, 748);
            flpSideBar.TabIndex = 10;
            flpSideBar.WrapContents = false;
            // 
            // panelCodigo
            // 
            panelCodigo.Controls.Add(BtnCompilar);
            panelCodigo.Controls.Add(panelLineasCodigo);
            panelCodigo.Location = new Point(322, 3);
            panelCodigo.Name = "panelCodigo";
            panelCodigo.Padding = new Padding(10);
            panelCodigo.Size = new Size(711, 748);
            panelCodigo.TabIndex = 11;
            // 
            // flpDashBoard
            // 
            flpDashBoard.BackColor = Color.Transparent;
            flpDashBoard.Controls.Add(flpSideBar);
            flpDashBoard.Controls.Add(panelCodigo);
            flpDashBoard.Location = new Point(0, 55);
            flpDashBoard.Name = "flpDashBoard";
            flpDashBoard.Size = new Size(1343, 803);
            flpDashBoard.TabIndex = 12;
            // 
            // DashBoard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(26, 26, 26);
            ClientSize = new Size(1528, 870);
            Controls.Add(panelTop);
            Controls.Add(flpDashBoard);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DashBoard";
            Text = "DashBoard";
            FormClosed += DashBoard_FormClosed;
            Load += DashBoard_Load;
            panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pBoxLineas).EndInit();
            panelProblema1.ResumeLayout(false);
            panelProblema1.PerformLayout();
            flpSideBar.ResumeLayout(false);
            panelCodigo.ResumeLayout(false);
            flpDashBoard.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button BtnCompilar;
        private Panel editorCodigo;
        private Panel panelLineasCodigo;
        private Panel panelTop;
        private PictureBox pBoxLineas;
        private Button BtnSalir;
        private Panel panelProblema1;
        private Label txtDescripcionProblema;
        private FlowLayoutPanel flpSideBar;
        private Panel panelCodigo;
        private FlowLayoutPanel flpDashBoard;
    }
}