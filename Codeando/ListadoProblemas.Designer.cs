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
            Button button1;
            flowLayoutPanel1 = new FlowLayoutPanel();
            label1 = new Label();
            lblTituloApp = new Label();
            pBoxLineas = new PictureBox();
            panelTop = new Panel();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pBoxLineas).BeginInit();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImageLayout = ImageLayout.None;
            button1.Dock = DockStyle.Right;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("OCR A Extended", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(1307, 0);
            button1.Name = "button1";
            button1.Size = new Size(74, 55);
            button1.TabIndex = 16;
            button1.Text = "X";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(12, 187);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1357, 459);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("OCR A Extended", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(507, 124);
            label1.Name = "label1";
            label1.Size = new Size(328, 46);
            label1.TabIndex = 14;
            label1.Text = "Problem Set";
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
            panelTop.Controls.Add(button1);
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
            Controls.Add(flowLayoutPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ListadoProblemas";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)pBoxLineas).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private FlowLayoutPanel flowLayoutPanel1;
        private Label label1;
        private Label lblTituloApp;
        private PictureBox pBoxLineas;
        private Panel panelTop;
    }
}