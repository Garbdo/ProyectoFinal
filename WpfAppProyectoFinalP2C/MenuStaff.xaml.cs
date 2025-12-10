using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfAppProyectoFinalP2C
{
    public partial class MenuStaff : Window
    {
        string rutaCompetencias = "c:\\signup\\competencias.txt";

        public MenuStaff()
        {
            InitializeComponent();
            ActualizarTabla(); // Cargar datos al abrir
        }

        // --- FUNCIÓN HELPER: CALCULA EL SIGUIENTE CÓDIGO ---
        private string ObtenerSiguienteCodigo()
        {
            int ultimoNumero = 0;
            if (File.Exists(rutaCompetencias))
            {
                string[] lineas = File.ReadAllLines(rutaCompetencias);
                // Buscamos el código más alto en todas las líneas
                foreach (string linea in lineas)
                {
                    if (string.IsNullOrWhiteSpace(linea)) continue;

                    string[] datos = linea.Split(',');
                    // El código está en el índice [0]
                    if (datos.Length >= 5)
                    {
                        string codigoActual = datos[0];
                        // Extraemos el número después de "COD-"
                        if (codigoActual.StartsWith("COD-") && int.TryParse(codigoActual.Substring(4), out int numero))
                        {
                            if (numero > ultimoNumero)
                            {
                                ultimoNumero = numero;
                            }
                        }
                    }
                }
            }
            // Retorna el siguiente número (últimoNumero + 1)
            return $"COD-{ultimoNumero + 1}";
        }


        // --- BOTÓN: PUBLICAR EVENTO (con generación de código) ---
        private void btnGuardarCompetencia_Click(object sender, RoutedEventArgs e)
        {
            // He corregido el uso de cbTipoEvento a txtSedeEvento si tu XAML usa txtSedeEvento
            if (txtNombreEvento.Text == "" || dpFechaEvento.SelectedDate == null || cbTipoEvento.Text == "")
            {
                MessageBox.Show("Por favor, llene todos los campos del evento.");
                return;
            }

            DateTime fechaSeleccionada = dpFechaEvento.SelectedDate.Value.Date;
            DateTime fechaHoy = DateTime.Today;

            if (fechaSeleccionada < fechaHoy)
            {
                MessageBox.Show("No se pueden registrar competencias en fechas pasadas.",
                                "Fecha Inválida",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            try
            {
                // 1. GENERAR CÓDIGO ÚNICO
                string nuevoCodigo = ObtenerSiguienteCodigo();

                string estado = ((ComboBoxItem)cmbEstadoEvento.SelectedItem).Content.ToString();
                string fechaString = dpFechaEvento.SelectedDate.Value.ToString("dd/MM/yyyy");

                // 2. Crear línea CSV: CODIGO,FECHA,NOMBRE,SEDE,ESTADO
                string nuevaLinea = $"{nuevoCodigo},{fechaString},{txtNombreEvento.Text},{cbTipoEvento.Text},{estado}\n";

                File.AppendAllText(rutaCompetencias, nuevaLinea, Encoding.UTF8);

                MessageBox.Show("¡Competencia publicada correctamente!");

                // 3. LIMPIAR Y ACTUALIZAR
                txtNombreEvento.Text = "";
                dpFechaEvento.SelectedDate = null;
                cbTipoEvento.Text = "";

                ActualizarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // --- FUNCIÓN: LEER ARCHIVO Y LLENAR TABLA (con código) ---
        private void ActualizarTabla()
        {
            List<Competencia> lista = new List<Competencia>();

            if (File.Exists(rutaCompetencias))
            {
                string[] lineas = File.ReadAllLines(rutaCompetencias);
                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split(',');
                    // Ahora esperamos 5 campos
                    if (datos.Length >= 5)
                    {
                        lista.Add(new Competencia
                        {
                            Codigo = datos[0],  // NUEVO CAMPO: Código
                            Fecha = datos[1],
                            Nombre = datos[2],
                            Sede = datos[3],
                            Estado = datos[4]
                        });
                    }
                }
            }

            dgCompetenciasStaff.ItemsSource = null;
            dgCompetenciasStaff.ItemsSource = lista;
        }

        // --- BOTÓN MODIFICAR (Pasa el código a la ventana de edición) ---
        private void btnModificar_Click(object sender, RoutedEventArgs e)
        {
            var boton = sender as Button;
            var competencia = boton.DataContext as Competencia;

            if (competencia != null)
            {
                WpfModificarCompetencia ventanaModificar = new WpfModificarCompetencia(competencia.Codigo, competencia.Fecha, competencia.Nombre,
                    competencia.Sede, competencia.Estado);
                ventanaModificar.ShowDialog();
                ActualizarTabla();
            }
        }

        private void btnCalificar_Click(object sender, RoutedEventArgs e)
        {
            var boton = sender as Button;
            var competencia = boton.DataContext as Competencia; // Usamos tu clase existente

            if (competencia != null)
            {
                WpfCalificarEquipos ventanaNotas = new WpfCalificarEquipos(competencia.Nombre);
                ventanaNotas.ShowDialog();
            }
        }
        private void btnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }
    }
}
