namespace Codeando.Presentation
{
    partial class ListadoProblemas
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
            Button BtnMinimizar;
            flpProblemas = new FlowLayoutPanel();
            label1 = new Label();
            lblTituloApp = new Label();
            pBoxLineas = new PictureBox();
            panelTop = new Panel();
            BtnSalir = new Button();
            BtnMinimizar = new Button();
            ((System.ComponentModel.ISupportInitialize)pBoxLineas).BeginInit();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // BtnSalir
            // 
            BtnSalir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnSalir.BackColor = Color.Transparent;
            BtnSalir.BackgroundImageLayout = ImageLayout.None;
            BtnSalir.FlatAppearance.BorderSize = 0;
            BtnSalir.FlatStyle = FlatStyle.Flat;
            BtnSalir.Font = new Font("OCR A Extended", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnSalir.ForeColor = Color.Black;
            BtnSalir.Location = new Point(1307, 0);
            BtnSalir.Name = "BtnSalir";
            BtnSalir.Size = new Size(74, 55);
            BtnSalir.TabIndex = 16;
            BtnSalir.Text = "X";
            BtnSalir.UseVisualStyleBackColor = false;
            BtnSalir.Click += BtnSalir_Click;
            // 
            // BtnMinimizar
            // 
            BtnMinimizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnMinimizar.BackColor = Color.Transparent;
            BtnMinimizar.BackgroundImageLayout = ImageLayout.None;
            BtnMinimizar.FlatAppearance.BorderSize = 0;
            BtnMinimizar.FlatStyle = FlatStyle.Flat;
            BtnMinimizar.Font = new Font("OCR A Extended", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnMinimizar.ForeColor = Color.Black;
            BtnMinimizar.Location = new Point(1236, 0);
            BtnMinimizar.Name = "BtnMinimizar";
            BtnMinimizar.Size = new Size(74, 55);
            BtnMinimizar.TabIndex = 17;
            BtnMinimizar.Text = "_";
            BtnMinimizar.UseVisualStyleBackColor = false;
            BtnMinimizar.Click += BtnMinimizar_Click;
            // 
            // flpProblemas
            // 
            flpProblemas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpProblemas.AutoScroll = true;
            flpProblemas.FlowDirection = FlowDirection.TopDown;
            flpProblemas.Location = new Point(12, 187);
            flpProblemas.Name = "flpProblemas";
            flpProblemas.Size = new Size(1357, 459);
            flpProblemas.TabIndex = 2;
            flpProblemas.WrapContents = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("OCR A Extended", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(551, 124);
            label1.Name = "label1";
            label1.Size = new Size(328, 46);
            label1.TabIndex = 14;
            label1.Text = "Problem Set";
            label1.TextAlign = ContentAlignment.MiddleCenter;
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
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(BtnMinimizar);
            panelTop.Controls.Add(BtnSalir);
            panelTop.Controls.Add(lblTituloApp);
            panelTop.Controls.Add(pBoxLineas);
            panelTop.Dock = DockStyle.Top;
            panelTop.ForeColor = SystemColors.ButtonHighlight;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1381, 55);
            panelTop.TabIndex = 15;
            // 
            // ListadoProblemas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 24, 27);
            ClientSize = new Size(1381, 646);
            Controls.Add(panelTop);
            Controls.Add(label1);
            Controls.Add(flpProblemas);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(850, 500);
            Name = "ListadoProblemas";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)pBoxLineas).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private FlowLayoutPanel flpProblemas;
        private Label label1;
        private Label lblTituloApp;
        private PictureBox pBoxLineas;
        private Panel panelTop;
    }
}