using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfAppProyectoFinalP2C
{
    /// <summary>
    /// Lógica de interacción para WpfBienvenido.xaml
    /// </summary>
    public partial class WpfBienvenido : Window
    {
        private readonly string rutaArchLogin = "c:\\signup\\registroUsuarios.txt";
        private readonly string rutaArchEquipos = "c:\\signup\\registroEquipos.txt";
        private string participanteLg;
        public WpfBienvenido(string participanteLg)
        {
            InitializeComponent();
            this.participanteLg = participanteLg;
            cargarDatos(participanteLg);
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            MainWindow ventanaPrincipal = new MainWindow();
            this.Close();
            ventanaPrincipal.Show();
        }

        private void btnIngresar_Click(object sender, RoutedEventArgs e)
        {
            WpfMenuParticipante menuParticipante = new WpfMenuParticipante(participanteLg);
            this.Close();
            menuParticipante.Show();
        }
        
        private void cargarDatos(string usuario)
        {
            string codigo="";
            string codigoEquipo = "";
            string nombreEquipo = "SIN EQUIPO";

            if (File.Exists(rutaArchLogin))
            {
                var lineas = File.ReadAllLines(rutaArchLogin);
                var lineas2 = File.ReadAllLines(rutaArchEquipos);
                foreach (var line in lineas)
                {
                    var datos = line.Split(',');
                    if (datos[6] == usuario)
                    {
                        codigo = datos[5];
                        lblNombre.Content = datos[0];
                    }
                }
                foreach (var line in lineas2)
                {
                    var datos2 = line.Split(',');
                    if (datos2[3] == codigo)
                    {
                        lblNombreEquipo2.Content = datos2[0];
                        txtCodigo.Text = datos2[3];
                    }
                }
            }
        }
    }
}
