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
using System.Windows.Shapes;

namespace WpfAppProyectoFinalP2C
{
    public partial class WpfCalificarEquipos : Window
    {
        private string _nombreCompetencia;

        // Rutas
        string rutaInscripciones = "c:\\signup\\inscripciones.txt";
        string rutaEquipos = "c:\\signup\\registroEquipos.txt";
        string rutaNotas = "c:\\signup\\registroNotas.txt";

        // Lista que se mostrará en la tabla
        public List<EquipoNota> ListaCalificaciones { get; set; }

        public WpfCalificarEquipos(string nombreCompetencia)
        {
            InitializeComponent();
            _nombreCompetencia = nombreCompetencia;
            txtNombreCompetencia.Text = "Evento: " + _nombreCompetencia;

            CargarEquipos();
        }

        private void CargarEquipos()
        {
            ListaCalificaciones = new List<EquipoNota>();

            // 1. OBTENER CÓDIGOS DE EQUIPOS INSCRITOS A ESTA COMPETENCIA
            List<string> codigosInscritos = new List<string>();
            if (File.Exists(rutaInscripciones))
            {
                var lineas = File.ReadAllLines(rutaInscripciones);
                foreach (var linea in lineas)
                {
                    var datos = linea.Split(',');
                    // Formato: NombreCompetencia, CodigoEquipo
                    if (datos.Length >= 2 && datos[0].Trim() == _nombreCompetencia)
                    {
                        codigosInscritos.Add(datos[1].Trim());
                    }
                }
            }

            // 2. OBTENER NOMBRES DE ESOS EQUIPOS
            Dictionary<string, string> nombresEquipos = new Dictionary<string, string>();
            if (File.Exists(rutaEquipos))
            {
                var lineas = File.ReadAllLines(rutaEquipos);
                foreach (var linea in lineas)
                {
                    var datos = linea.Split(',');
                    // Formato: Nombre, Institucion, Tipo, CODIGO, Comp
                    if (datos.Length >= 4)
                    {
                        string cod = datos[3].Trim();
                        string nom = datos[0].Trim();
                        if (!nombresEquipos.ContainsKey(cod))
                        {
                            nombresEquipos.Add(cod, nom);
                        }
                    }
                }
            }

            // 3. OBTENER NOTAS YA EXISTENTES (SI LAS HAY)
            Dictionary<string, string> notasExistentes = new Dictionary<string, string>();
            if (File.Exists(rutaNotas))
            {
                var lineas = File.ReadAllLines(rutaNotas);
                foreach (var linea in lineas)
                {
                    var datos = linea.Split(',');
                    // Formato: NombreCompetencia, CodigoEquipo, Nota
                    if (datos.Length >= 3 && datos[0].Trim() == _nombreCompetencia)
                    {
                        string cod = datos[1].Trim();
                        string nota = datos[2].Trim();
                        if (!notasExistentes.ContainsKey(cod))
                        {
                            notasExistentes.Add(cod, nota);
                        }
                    }
                }
            }

            // 4. ARMAR LA LISTA PARA LA TABLA
            foreach (string codigo in codigosInscritos)
            {
                string nombre = nombresEquipos.ContainsKey(codigo) ? nombresEquipos[codigo] : "Desconocido";
                string nota = notasExistentes.ContainsKey(codigo) ? notasExistentes[codigo] : "0";

                ListaCalificaciones.Add(new EquipoNota
                {
                    CodigoEquipo = codigo,
                    NombreEquipo = nombre,
                    Nota = nota
                });
            }

            // Asignar al DataGrid
            dgEquiposNotas.ItemsSource = ListaCalificaciones;
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            // --- PASO 1: VALIDACIÓN DE DATOS (Preventiva) ---
            // Antes de tocar cualquier archivo, verificamos que TODO esté correcto en la tabla.
            foreach (var item in ListaCalificaciones)
            {
                // A) Validar que sea un número entero
                if (!int.TryParse(item.Nota, out int notaNum))
                {
                    MessageBox.Show($"Error en el equipo: {item.NombreEquipo}\n" +
                                    $"La nota '{item.Nota}' no es un número válido.",
                                    "Error de Formato", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return; // Detenemos el guardado aquí mismo
                }

                // B) Validar el rango (0 a 100)
                // He puesto 0 como límite inferior porque a veces se pone 0, 
                // pero si quieres estrictamente 1, cambia el 0 por un 1.
                if (notaNum < 0 || notaNum > 100)
                {
                    MessageBox.Show($"Error en el equipo: {item.NombreEquipo}\n" +
                                    $"La nota debe estar entre 0 y 100.\n" +
                                    $"Valor ingresado: {notaNum}",
                                    "Nota Fuera de Rango", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return; // Detenemos el guardado
                }
            }

            // --- PASO 2: GUARDADO SEGURO (Si pasó las validaciones) ---
            try
            {
                List<string> lineasParaGuardar = new List<string>();

                // A) Conservar notas de OTRAS competencias
                if (File.Exists(rutaNotas))
                {
                    var lineasViejas = File.ReadAllLines(rutaNotas);
                    foreach (var linea in lineasViejas)
                    {
                        var datos = linea.Split(',');
                        if (datos.Length > 0)
                        {
                            // Si NO es de esta competencia, la guardamos tal cual
                            if (datos[0].Trim() != _nombreCompetencia)
                            {
                                lineasParaGuardar.Add(linea);
                            }
                        }
                    }
                }

                // B) Agregar las notas NUEVAS de esta competencia
                foreach (var item in ListaCalificaciones)
                {
                    // Como ya validamos arriba, sabemos que item.Nota es seguro
                    // Formato: NombreCompetencia,CodigoEquipo,Nota
                    string nuevaLinea = $"{_nombreCompetencia},{item.CodigoEquipo},{item.Nota}";
                    lineasParaGuardar.Add(nuevaLinea);
                }

                // C) Sobrescribir el archivo
                File.WriteAllLines(rutaNotas, lineasParaGuardar, Encoding.UTF8);

                MessageBox.Show("¡Notas guardadas y validadas correctamente!", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error crítico al guardar en disco: " + ex.Message);
            }
        }
        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    // Clase auxiliar simple para el DataGrid
    public class EquipoNota
    {
        public string CodigoEquipo { get; set; }
        public string NombreEquipo { get; set; }
        public string Nota { get; set; } // String para facilitar edición en TextBox, luego convertimos
    }
}