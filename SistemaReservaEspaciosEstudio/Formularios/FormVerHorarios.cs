using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaReservaEspaciosEstudio.Clases;

namespace SistemaReservaEspaciosEstudio.Formularios
{
    public partial class FormVerHorarios : Form
    {
        // Guarda el espacio del cual se mostrarán los horarios
        private Espacio espacio;

        // El constructor
        // Recibe un espacio seleccionado y lo muestra en pantalla
        public FormVerHorarios(Espacio espacioSelcionado)
        {
            InitializeComponent();
            // Guardamos el espacio recibido
            espacio = espacioSelcionado;

            // Cambiamos el texto del label para mostrar cuál espacio se está viendo
            lblEspacioNombre.Text = "Espacio: " + espacio.Nombre;

            // Cargar los horarios disponibles del espacio
            CargarHorarios();
        }

        // CargarHorarios
        // Llena el DataGridView con los horarios disponibles
        private void CargarHorarios()
        {
            // Limpiar cualquier fila o columna previa
            dgvHorarios.Rows.Clear();
            dgvHorarios.Columns.Clear();

            // Crear columnas del DataGridView
            dgvHorarios.Columns.Add("Fecha", "Fecha");
            dgvHorarios.Columns.Add("Inicio", "Hora Inicio");
            dgvHorarios.Columns.Add("Fin", "Hora Fin");

            // Llenar DataGridView con los horarios disponibles
            foreach (var h in espacio.HorariosDisponibles)
            {
                dgvHorarios.Rows.Add(
                    h.Fecha.ToShortDateString(),          // Mostrar solo día/mes/año
                    h.HoraInicio.ToString(@"hh\:mm"),     // Formato 07:00
                    h.HoraFin.ToString(@"hh\:mm")         // Formato 18:00
                );
            }
        }

        // Botón para cerrar el formulario
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
