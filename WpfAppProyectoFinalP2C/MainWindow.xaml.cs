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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfAppProyectoFinalP2C
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string rutaArchLogin = "c:\\signup\\registroUsuarios.txt";
        private readonly string rutaArchStaff = "c:\\signup\\registroStaff.txt";
        // private readonly string rutaArchEquipos = "c:\\signup\\registroEquipos.txt"; // No se usa en este bloque

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnInicioIngresar_Click(object sender, RoutedEventArgs e)
        {
            // 1. VALIDACIÓN BÁSICA: CAMPOS VACÍOS
            if (string.IsNullOrWhiteSpace(txtInicioUsuario.Text) || string.IsNullOrWhiteSpace(PwbInicioContraseña.Password))
            {
                mostrarAdvertencia();
                lblInicioAdvertencia.Content = "¡Debe llenar todos los campos!";
                return;
            }

            bool accesoParticipante = false;
            bool accesoStaff = false;

            // ---------------------------------------------------------
            // 2. BUSCAR EN USUARIOS (PARTICIPANTES)
            // ---------------------------------------------------------
            if (File.Exists(rutaArchLogin))
            {
                string[] lineas = File.ReadAllLines(rutaArchLogin);
                foreach (string linea in lineas)
                {
                    // PROTECCIÓN 1: Saltar líneas vacías
                    if (string.IsNullOrWhiteSpace(linea)) continue;

                    string[] datosUsuario = linea.Split(',');

                    // PROTECCIÓN 2: Verificar que tenga las 8 columnas necesarias
                    // (Nombre, Matricula, Fecha, Curso, Celular, Codigo, Usuario, Contraseña)
                    if (datosUsuario.Length >= 8)
                    {
                        string usuarioGuardado = datosUsuario[6].Trim();
                        string contraGuardado = datosUsuario[7].Trim();

                        if (usuarioGuardado == txtInicioUsuario.Text && contraGuardado == PwbInicioContraseña.Password)
                        {
                            accesoParticipante = true;
                            break; // Encontrado, salimos del bucle
                        }
                    }
                }
            }
            else
            {
                // Si no existe el archivo, no hacemos nada o mostramos aviso, 
                // pero dejamos que intente buscar en Staff por si acaso.
            }

            // ---------------------------------------------------------
            // 3. BUSCAR EN STAFF (Solo si no se encontró en Participantes)
            // ---------------------------------------------------------
            if (accesoParticipante == false)
            {
                if (!File.Exists(rutaArchStaff))
                {
                    // Creamos el archivo si no existe para evitar errores
                    File.Create(rutaArchStaff).Close();
                }

                if (File.Exists(rutaArchStaff))
                {
                    string[] lineas2 = File.ReadAllLines(rutaArchStaff);
                    foreach (string linea in lineas2)
                    {
                        if (string.IsNullOrWhiteSpace(linea)) continue;

                        string[] datosStaff = linea.Split(',');

                        // Asumo que Staff tiene al menos 6 columnas según tu código anterior (índices 4 y 5)
                        if (datosStaff.Length >= 6)
                        {
                            string staffGuardado = datosStaff[4].Trim();
                            string contraStaffGuardada = datosStaff[5].Trim();

                            if (staffGuardado == txtInicioUsuario.Text && contraStaffGuardada == PwbInicioContraseña.Password)
                            {
                                accesoStaff = true;
                                break;
                            }
                        }
                    }
                }
            }

            // ---------------------------------------------------------
            // 4. DECISIÓN FINAL Y REDIRECCIÓN
            // ---------------------------------------------------------
            if (accesoParticipante)
            {
                WpfBienvenido ventanaBienvenidoParticipante = new WpfBienvenido(txtInicioUsuario.Text);
                ventanaBienvenidoParticipante.Show();
                this.Close();
            }
            else if (accesoStaff)
            {
                WpfBienvenidoStaff ventanaBienvenidoStaff = new WpfBienvenidoStaff();
                ventanaBienvenidoStaff.Show();
                this.Close();
            }
            else
            {
                // Si llegamos aquí, no se encontró ni en Participantes ni en Staff
                mostrarAdvertencia();
                lblInicioAdvertencia.Content = "Usuario o contraseña incorrectos";
            }
        }

        private void btnInicioRegristrarMiembro_Click(object sender, RoutedEventArgs e)
        {
            RegistrarParticipante ventanaRegistrarP = new RegistrarParticipante();
            this.Close();
            ventanaRegistrarP.Show();
        }

        private void btnRegistrarStaff_Click(object sender, RoutedEventArgs e)
        {
            RegistrarStaff registrarStaff = new RegistrarStaff();
            this.Close();
            registrarStaff.Show();
        }

        private void mostrarAdvertencia()
        {
            lblInicioAdvertencia.Visibility = Visibility.Visible;
            lblInicioAdvertencia.Foreground = Brushes.Red;
        }
    }
}