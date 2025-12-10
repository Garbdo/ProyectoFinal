using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace WpfAppProyectoFinalP2C
{
    public partial class WpfMenuParticipante : Window
    {
        // --- RUTAS DE ARCHIVOS ---
        private readonly string rutaArchLogin = "c:\\signup\\registroUsuarios.txt";
        private readonly string rutaArchEquipos = "c:\\signup\\registroEquipos.txt";
        private readonly string rutaCompetencias = "c:\\signup\\competencias.txt";
        private readonly string rutaInscripciones = "c:\\signup\\inscripciones.txt";
        private readonly string rutaNotas = "c:\\signup\\registroNotas.txt";

        // Variables Globales
        string participante;
        string miCodigoDeEquipo = "SIN-DATOS";

        // NUEVA VARIABLE: Aquí guardaremos si tu equipo es Institucional, Nacional, etc.
        string miTipoCompetencia = "";

        public WpfMenuParticipante(string participante)
        {
            InitializeComponent();
            this.participante = participante;

            // 1. Cargar datos básicos y OBTENER EL TIPO DE COMPETENCIA DEL EQUIPO
            actualizarDatos();

            // 2. Cargar miembros
            CargarMiembrosEquipo();

            // 3. Cargar competencias (AHORA FILTRADAS)
            CargarCompetencias();
        }

        private void btnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            MainWindow logIn = new MainWindow();
            logIn.Show();
            this.Close();
        }

        private void actualizarDatos()
        {
            // --- PARTE 1: BUSCAR USUARIO Y OBTENER CÓDIGO DE EQUIPO ---
            if (File.Exists(rutaArchLogin))
            {
                var lineas = File.ReadAllLines(rutaArchLogin);
                foreach (var line in lineas)
                {
                    var datos = line.Split(',');
                    // Index 6 es correo
                    if (datos.Length > 6 && datos[6].Trim() == participante)
                    {
                        txtBienvenida.Text = "Bienvenido " + datos[0];
                        miCodigoDeEquipo = datos[5].Trim();
                        break;
                    }
                }
            }

            // --- PARTE 2: BUSCAR EQUIPO Y OBTENER SU TIPO ---
            if (File.Exists(rutaArchEquipos) && miCodigoDeEquipo != "SIN-DATOS")
            {
                bool equipoEncontrado = false;
                var lineas2 = File.ReadAllLines(rutaArchEquipos);

                foreach (var line in lineas2)
                {
                    var datos2 = line.Split(',');
                    // Estructura: Nombre[0], Institucion[1], TipoInst[2], CODIGO[3], TipoCompetencia[4]

                    if (datos2.Length >= 5 && datos2[3].Trim() == miCodigoDeEquipo)
                    {
                        txtNombreEquipo.Text = datos2[0];
                        txtCodigoEquipo.Text = datos2[3];

                        // ¡AQUI CAPTURAMOS EL DATO CLAVE!
                        miTipoCompetencia = datos2[4].Trim();

                        equipoEncontrado = true;
                        break;
                    }
                }

                if (!equipoEncontrado)
                {
                    txtNombreEquipo.Text = "Equipo Desconocido";
                    txtCodigoEquipo.Text = miCodigoDeEquipo;
                    miTipoCompetencia = "Desconocido"; // Para que no muestre nada si falla
                }
            }
        }

        private void CargarMiembrosEquipo()
        {
            if (miCodigoDeEquipo == "SIN-DATOS" || !File.Exists(rutaArchLogin))
            {
                txtMiembros.Text = "No hay datos.";
                return;
            }

            List<string> nombresMiembros = new List<string>();
            string[] lineas = File.ReadAllLines(rutaArchLogin);

            foreach (string linea in lineas)
            {
                string[] partes = linea.Split(',');
                if (partes.Length > 5 && partes[5].Trim() == miCodigoDeEquipo)
                {
                    nombresMiembros.Add("- " + partes[0]);
                }
            }

            if (nombresMiembros.Count > 0)
                txtMiembros.Text = string.Join("\n", nombresMiembros);
            else
                txtMiembros.Text = "- Sin miembros";
        }

        private void CargarCompetencias()
        {
            List<Competencia> lista = new List<Competencia>();

            // 1. LEER INSCRIPCIONES
            List<string> competenciasInscritas = new List<string>();
            if (File.Exists(rutaInscripciones))
            {
                string[] lineasInsc = File.ReadAllLines(rutaInscripciones);
                foreach (var l in lineasInsc)
                {
                    var p = l.Split(',');
                    if (p.Length >= 2 && p[1].Trim() == miCodigoDeEquipo)
                    {
                        competenciasInscritas.Add(p[0].Trim());
                    }
                }
            }

            // 2. LEER NOTAS
            Dictionary<string, string> notasEquipo = new Dictionary<string, string>();
            if (File.Exists(rutaNotas))
            {
                string[] lineasNotas = File.ReadAllLines(rutaNotas);
                foreach (var l in lineasNotas)
                {
                    var p = l.Split(',');
                    if (p.Length >= 3 && p[1].Trim() == miCodigoDeEquipo)
                    {
                        if (!notasEquipo.ContainsKey(p[0].Trim()))
                        {
                            notasEquipo.Add(p[0].Trim(), p[2].Trim());
                        }
                    }
                }
            }

            // 3. LEER COMPETENCIAS (CON FILTRO DE TIPO)
            if (File.Exists(rutaCompetencias))
            {
                string[] lineas = File.ReadAllLines(rutaCompetencias);
                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split(',');
                    // Formato: CODIGO[0], FECHA[1], NOMBRE[2], TIPO[3], ESTADO[4]

                    if (datos.Length >= 5)
                    {
                        // Solo procesamos la competencia si el TIPO coincide con el de MI EQUIPO
                        string tipoCompetencia = datos[3].Trim();

                        if (tipoCompetencia.Equals(miTipoCompetencia, StringComparison.OrdinalIgnoreCase))
                        {
                            Competencia comp = new Competencia
                            {
                                Fecha = datos[1].Trim(),
                                Nombre = datos[2].Trim(),
                                Sede = tipoCompetencia,
                                Estado = datos[4].Trim()
                            };

                            if (competenciasInscritas.Contains(comp.Nombre))
                                comp.YaInscrito = true;

                            if (notasEquipo.ContainsKey(comp.Nombre))
                                comp.Nota = notasEquipo[comp.Nombre];
                            else
                                comp.Nota = "-";

                            lista.Add(comp);
                        }
                    }
                }
            }
            dgCompetencias.ItemsSource = lista;
        }

        private void btnInscribirse_Click(object sender, RoutedEventArgs e)
        {
            Button botonPresionado = (Button)sender;
            Competencia comp = (Competencia)botonPresionado.DataContext;

            if (comp.YaInscrito)
            {
                MessageBox.Show("Ya te encuentras inscrito en esta competencia.");
                return;
            }

            if (comp.Estado == "Abierto")
            {
                try
                {
                    string registro = $"{comp.Nombre},{miCodigoDeEquipo}\n";
                    File.AppendAllText(rutaInscripciones, registro, Encoding.UTF8);

                    MessageBox.Show($"¡Inscripción Confirmada!\n\n" +
                                    $"Evento: {comp.Nombre}\n" +
                                    $"Equipo Inscrito: {miCodigoDeEquipo}",
                                    "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                    CargarCompetencias();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error de archivo: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Competencia no disponible.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnVerPodio_Click(object sender, RoutedEventArgs e)
        {
            WpfPodio wpfPodio = new WpfPodio();
            this.Close();
            wpfPodio.Show();
        }
    }
}