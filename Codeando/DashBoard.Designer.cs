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
            BtnCompilar = new Button();
            panel1 = new Panel();
            linkLabel1 = new LinkLabel();
            panel2 = new Panel();
            lblDescripcionProblema = new Label();
            lblTituloProblema = new Label();
            panel3 = new Panel();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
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
            panel1.Controls.Add(linkLabel1);
            panel1.Location = new Point(808, 121);
            panel1.Name = "panel1";
            panel1.Size = new Size(682, 646);
            panel1.TabIndex = 7;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(245, 168);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(76, 20);
            linkLabel1.TabIndex = 0;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "linkLabel1";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(75, 85, 99);
            panel2.Controls.Add(lblDescripcionProblema);
            panel2.Controls.Add(lblTituloProblema);
            panel2.Location = new Point(316, 121);
            panel2.Name = "panel2";
            panel2.Size = new Size(460, 696);
            panel2.TabIndex = 8;
            // 
            // lblDescripcionProblema
            // 
            lblDescripcionProblema.AutoSize = true;
            lblDescripcionProblema.Font = new Font("OCR A Extended", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescripcionProblema.ForeColor = SystemColors.ControlLightLight;
            lblDescripcionProblema.Location = new Point(14, 87);
            lblDescripcionProblema.Name = "lblDescripcionProblema";
            lblDescripcionProblema.Size = new Size(122, 24);
            lblDescripcionProblema.TabIndex = 1;
            lblDescripcionProblema.Text = "Temporal";
            // 
            // lblTituloProblema
            // 
            lblTituloProblema.AutoSize = true;
            lblTituloProblema.Font = new Font("OCR A Extended", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloProblema.ForeColor = SystemColors.ControlLightLight;
            lblTituloProblema.Location = new Point(14, 20);
            lblTituloProblema.Name = "lblTituloProblema";
            lblTituloProblema.Size = new Size(201, 39);
            lblTituloProblema.TabIndex = 0;
            lblTituloProblema.Text = "Temporal";
            // 
            // panel3
            // 
            panel3.BackColor = Color.Gainsboro;
            panel3.Dock = DockStyle.Top;
            panel3.ForeColor = SystemColors.ButtonHighlight;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1528, 55);
            panel3.TabIndex = 9;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(142, 141);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 62);
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // DashBoard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(26, 26, 26);
            ClientSize = new Size(1528, 857);
            Controls.Add(pictureBox1);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(BtnCompilar);
            Name = "DashBoard";
            Text = "DashBoard";
            FormClosed += DashBoard_FormClosed;
            Load += DashBoard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button BtnCompilar;
        private Panel editorCodigo;
        private Panel panel1;
        private Panel panel2;
        private Label lblTituloProblema;
        private Label lblDescripcionProblema;
        private Panel panel3;
        private LinkLabel linkLabel1;
        private PictureBox pictureBox1;
    }
}