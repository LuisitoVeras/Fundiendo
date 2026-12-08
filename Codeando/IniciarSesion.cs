using Codeando.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Media;
using System.Text;
using System.Windows.Forms;

namespace Codeando.Presentation
{
    public partial class IniciarSesion : Form
    {
        public IniciarSesion()
        {
            InitializeComponent();
            //prueba de commit
        }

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

        private bool mensajeConfirmar (string pregunta, string palabraConfirmacion)
        {
            DialogResult resultado = MessageBox.Show(pregunta, palabraConfirmacion, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                return true;
            }

            return false;
        }

        private async void abrirFormulario(Form form)
        {
            form.Show();
            this.Hide();
        }
        private async void verificarUsuario()
        {
            var usuario = new NUser();
            bool existe = usuario.verificarUsuario(txtUsuario.Text, txtContraseña.Text);

            if (existe)
            {
                ListadoProblemas dashBoard = new ListadoProblemas();
                await Task.Delay(1);
                abrirFormulario(dashBoard);
            }

            else
            {
                mensajeError("Datos incorrectos, intente nuevamente.");
            }
        }

        public void EmitirSonidoMinecraft()
        {
            //sonidoMinecraft.Play();
        }
        #endregion

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            verificarUsuario();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void IniciarSesion_Load(object sender, EventArgs e)
        {

        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            if (mensajeConfirmar("¿Está seguro de que desea salir?", "Confirmar salida"))
            {
                Application.Exit();
            }
        }
    }
}
