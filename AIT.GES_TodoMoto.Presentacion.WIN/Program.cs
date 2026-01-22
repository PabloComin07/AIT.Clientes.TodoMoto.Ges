using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AIT.GES_TodoMoto.Presentacion.WIN
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            

            AIT.Base.Entidades.Negocio.SetearSucursalPorDefecto();
            AIT.Base.Entidades.Negocio.Setear_Cadena_Conexion_Default();

            Application.Run(new frmPrincipal());
        }
    }
}
