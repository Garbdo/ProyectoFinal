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
    /// <summary>
    /// Lógica de interacción para WpfModificarCompetencia.xaml
    /// </summary>
    public partial class WpfModificarCompetencia : Window
    {
        private string lineaOriginal;
        private string rutaCompetencia = "c:\\signup\\competencias.txt";

        // Constructor modificado para recibir los datos
        public WpfModificarCompetencia(string cod, string fecha, string nombre, string sede, string estado)
        {
            InitializeComponent();

            lineaOriginal = $"{cod},{fecha},{nombre},{sede},{estado}";

            // Rellenamos los campos con los datos actuales
            txtCod.Text =cod;
            txtNombre.Text = nombre;
            txtSede.Text = sede;

            // Convertir string de fecha a objeto DateTime para el DatePicker
            if (DateTime.TryParseExact(fecha, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime fechaDate))
            {
                dpFecha.SelectedDate = fechaDate;
            }

            // Seleccionar el ComboBox correcto
            cmbEstado.Text = estado;
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (txtNombre.Text == "" || dpFecha.SelectedDate == null || txtSede.Text == "")
            {
                MessageBox.Show("Todos los campos son obligatorios.");
                return;
            }

            try
            {
                string[] lineas = File.ReadAllLines(rutaCompetencia);

                // Preparar la NUEVA línea
                string codigo = txtCod.Text.ToString();
                string nuevaFecha = dpFecha.SelectedDate.Value.ToString("dd/MM/yyyy");
                string nuevoEstado = ((ComboBoxItem)cmbEstado.SelectedItem).Content.ToString();
                string nuevaLinea = $"{codigo},{nuevaFecha},{txtNombre.Text},{txtSede.Text},{nuevoEstado}";

                bool encontrado = false;

                // Recorremos y reemplazamos
                for (int i = 0; i < lineas.Length; i++)
                {
                    // Comparamos si la línea actual es igual a la que cargamos al inicio
                    if (lineas[i].Trim() == lineaOriginal.Trim())
                    {
                        lineas[i] = nuevaLinea; // Reemplazamos
                        encontrado = true;
                        break;
                    }
                }

                if (encontrado)
                {
                    File.WriteAllLines(rutaCompetencia, lineas, Encoding.UTF8);
                    MessageBox.Show("Modificación exitosa.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error: No se encontró el registro original en el archivo.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
