using Codeando.Entidad;
using Codeando.Presentation;

namespace Codeando
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            bool entrar = false;
            Problema problemaSeleccionado;

            using (IniciarSesion iniciarSesionPagina = new IniciarSesion()) {
                Application.Run(iniciarSesionPagina);

                entrar = iniciarSesionPagina.entrar;

                if (entrar) {

                    bool mantenerSesion = true;

                    while (mantenerSesion)
                    {
                        bool irADashBoard = false;

                        using (ListadoProblemas listadoProblemasPagina = new ListadoProblemas())
                        {
                            Application.Run(listadoProblemasPagina);
                            irADashBoard = listadoProblemasPagina.entrar;
                            problemaSeleccionado = listadoProblemasPagina.problemaElegido;
                        }

                        if (irADashBoard && problemaSeleccionado != null)
                        {
                            using (var DashBoardPagina = new DashBoard())
                            {
                                DashBoardPagina.problemaelegido = problemaSeleccionado;
                                Application.Run(DashBoardPagina);


                                if (DashBoardPagina.volver)
                                {
                                    continue;
                                }
                            }
                        }

                        mantenerSesion = false;

                    }
                }

            }
        }
        //probadando el github con el pajaro de lui
    }
}