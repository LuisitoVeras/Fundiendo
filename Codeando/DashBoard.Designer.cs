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
            panel1 = new Panel();
            panel3 = new Panel();
            pBoxLineas = new PictureBox();
            panel4 = new Panel();
            panel2 = new Panel();
            txtDescripcionProblema = new Label();
            BtnSalir = new Button();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pBoxLineas).BeginInit();
            panel4.SuspendLayout();
            panel2.SuspendLayout();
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
            BtnCompilar.Location = new Point(834, 773);
            BtnCompilar.Name = "BtnCompilar";
            BtnCompilar.Size = new Size(314, 59);
            BtnCompilar.TabIndex = 6;
            BtnCompilar.Text = "Compílar";
            BtnCompilar.UseVisualStyleBackColor = false;
            BtnCompilar.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.Location = new Point(341, 80);
            panel1.Name = "panel1";
            panel1.Size = new Size(682, 646);
            panel1.TabIndex = 7;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(BtnSalir);
            panel3.Controls.Add(pBoxLineas);
            panel3.Dock = DockStyle.Top;
            panel3.ForeColor = SystemColors.ButtonHighlight;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1528, 55);
            panel3.TabIndex = 9;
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
            pBoxLineas.MouseEnter += pictureBox1_MouseEnter;
            pBoxLineas.MouseLeave += pictureBox1_MouseLeave;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(37, 37, 38);
            panel4.Controls.Add(panel2);
            panel4.ForeColor = Color.FromArgb(54, 49, 67);
            panel4.Location = new Point(0, 58);
            panel4.Name = "panel4";
            panel4.Size = new Size(317, 800);
            panel4.TabIndex = 10;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(45, 45, 48);
            panel2.Controls.Add(txtDescripcionProblema);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(311, 69);
            panel2.TabIndex = 0;
            // 
            // txtDescripcionProblema
            // 
            txtDescripcionProblema.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtDescripcionProblema.AutoSize = true;
            txtDescripcionProblema.Font = new Font("OCR A Extended", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescripcionProblema.ForeColor = Color.FromArgb(241, 241, 241);
            txtDescripcionProblema.Location = new Point(66, 19);
            txtDescripcionProblema.Name = "txtDescripcionProblema";
            txtDescripcionProblema.Size = new Size(158, 32);
            txtDescripcionProblema.TabIndex = 0;
            txtDescripcionProblema.Text = "temporal";
            txtDescripcionProblema.Click += txtDescripcionProblema_Click;
            // 
            // DashBoard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(26, 26, 26);
            ClientSize = new Size(1528, 870);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(BtnCompilar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DashBoard";
            Text = "DashBoard";
            FormClosed += DashBoard_FormClosed;
            Load += DashBoard_Load;
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pBoxLineas).EndInit();
            panel4.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button BtnCompilar;
        private Panel editorCodigo;
        private Panel panel1;
        private Panel panel3;
        private PictureBox pBoxLineas;
        private Button BtnSalir;
        private Panel panel4;
        private Panel panel2;
        private Label txtDescripcionProblema;
    }
}