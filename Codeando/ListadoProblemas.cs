using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Codeando.Presentation
{
    public partial class ListadoProblemas : Form
    {
        public ListadoProblemas()
        {
            InitializeComponent();
        }

        #region Métodos
        private bool mensajeConfirmar(string pregunta, string palabraConfirmacion)
        {
            DialogResult resultado = MessageBox.Show(pregunta, palabraConfirmacion, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                return true;
            }

            return false;
        }
        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            if (mensajeConfirmar("¿Está seguro de que desea salir?", "Confirmar salida"))
            {
                Application.Exit();
            }
        }
    }
}
