using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfAppProyectoFinalP2C
{
    public partial class WpfPodio : Window
    {
        // RUTAS DE LOS ARCHIVOS (Verifica que sean estas)
        string rutaEquipos = @"c:\signup\registroEquipos.txt";
        string rutaNotas = @"c:\signup\registroNotas.txt"; // AHORA USAMOS ESTE

        List<EquipoPodio> misEquipos = new List<EquipoPodio>();

        public WpfPodio()
        {
            InitializeComponent();
            CargarDatos();
            // Mostrar la primera opción al iniciar (Institucional)
            cmbCompetencia.SelectedIndex = 0;
            ActualizarTabla(0);
        }

        private void CargarDatos()
        {
            misEquipos.Clear();

            // -------------------------------------------------------
            // PASO 1: CARGAR EQUIPOS (Evitando duplicados)
            // -------------------------------------------------------
            if (File.Exists(rutaEquipos))
            {
                string[] lineas = File.ReadAllLines(rutaEquipos);
                foreach (var linea in lineas)
                {
                    if (string.IsNullOrWhiteSpace(linea)) continue;

                    var datos = linea.Split(',');
                    // Formato esperado: Nombre,Universidad,Tipo,Codigo,Categoria
                    if (datos.Length >= 4)
                    {
                        string nombre = datos[0].Trim();
                        string codigo = datos[3].Trim(); // El código único

                        // TRUCO: Si ya tenemos un equipo con este código, NO lo agregamos otra vez
                        // Esto soluciona que te salga "Chupacos" repetido.
                        bool yaExiste = misEquipos.Any(e => e.Codigo == codigo);

                        if (!yaExiste)
                        {
                            EquipoPodio nuevoEquipo = new EquipoPodio();
                            nuevoEquipo.Nombre = nombre;
                            nuevoEquipo.Codigo = codigo;
                            misEquipos.Add(nuevoEquipo);
                        }
                    }
                }
            }

            // -------------------------------------------------------
            // PASO 2: CARGAR NOTAS (Desde registroNotas.txt)
            // -------------------------------------------------------
            if (File.Exists(rutaNotas))
            {
                string[] lineasNotas = File.ReadAllLines(rutaNotas);
                foreach (var linea in lineasNotas)
                {
                    if (string.IsNullOrWhiteSpace(linea)) continue;

                    var datos = linea.Split(',');
                    // Formato esperado: Competencia, CodigoEquipo, Nota
                    // Ejemplo: Institucional, W5Q3-P1R7, 100

                    if (datos.Length >= 3)
                    {
                        string nombreCompetencia = datos[0].Trim(); // "Institucional", etc.
                        string codigoEquipo = datos[1].Trim();      // El código para buscar

                        // Intentar leer la nota (evita error si no es número)
                        int.TryParse(datos[2].Trim(), out int nota);

                        // BUSCAR AL EQUIPO
                        var equipoEncontrado = misEquipos.FirstOrDefault(e => e.Codigo == codigoEquipo);

                        if (equipoEncontrado != null)
                        {
                            // Asignar nota según qué diga el texto
                            if (nombreCompetencia.Contains("Institucional"))
                            {
                                equipoEncontrado.NotaInstitucional = nota;
                            }
                            else if (nombreCompetencia.Contains("Nacional"))
                            {
                                equipoEncontrado.NotaNacional = nota;
                            }
                            else if (nombreCompetencia.Contains("Internacional"))
                            {
                                equipoEncontrado.NotaInternacional = nota;
                            }
                        }
                    }
                }
            }
        }

        // Evento del ComboBox
        private void CmbCompetencia_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgListaPodio != null)
            {
                ActualizarTabla(cmbCompetencia.SelectedIndex);
            }
        }

        private void ActualizarTabla(int opcion)
        {
            // Opción 0: Institucional, 1: Nacional, 2: Internacional

            foreach (var eq in misEquipos)
            {
                if (opcion == 0) eq.NotaMostrada = eq.NotaInstitucional;
                if (opcion == 1) eq.NotaMostrada = eq.NotaNacional;
                if (opcion == 2) eq.NotaMostrada = eq.NotaInternacional;
            }

            // Ordenar de mayor a menor y actualizar posiciones
            var listaOrdenada = misEquipos.OrderByDescending(x => x.NotaMostrada).ToList();

            for (int i = 0; i < listaOrdenada.Count; i++)
            {
                listaOrdenada[i].Posicion = i + 1;
            }

            dgListaPodio.ItemsSource = listaOrdenada;
            dgListaPodio.Items.Refresh();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}