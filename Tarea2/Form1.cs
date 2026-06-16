using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tarea2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Recoger datos de los cuadros de texto
                string nombre = txtNombre.Text;
                int edad = int.Parse(txtEdad.Text);
                double calif = double.Parse(txtCalificacion.Text);

                // 2. Crear el objeto (Instanciación del Tema 2)
                Estudiante nuevoEstudiante = new Estudiante(nombre, edad);

                // 3. Usar los métodos del objeto con control de errores
                nuevoEstudiante.AsignarCalificacion(calif);

                // 4. Mostrar el resultado en el TextBox grande
                txtResultado.Text = nuevoEstudiante.ObtenerInformacion();
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, introduce números válidos en Edad y Calificación.",
                                "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                // Captura el error de rango (Excepciones del Tema 2)
                MessageBox.Show(ex.Message, "Error de Rango", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
