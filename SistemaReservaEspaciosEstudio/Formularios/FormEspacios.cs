using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaReservaEspaciosEstudio.Clases;

namespace SistemaReservaEspaciosEstudio.Formularios
{
    public partial class FormEspacios : Form
    {
        public FormEspacios()
        {
            InitializeComponent();

            // Cargar los espacios disponibles al abrir el formulario
            CargarEspacios();
        }

        private void CargarEspacios()
        {
            // Limpia el ComboBox por si había datos anteriores
            cmbEspacios.DataSource = null;
            // Asigna la lista de espacios del sistema
            cmbEspacios.DataSource = Repositorio.Espacios;
            //Qué se muestra visualmente
            cmbEspacios.DisplayMember = "Nombre";
            // El valor interno que se puede obtener del ComboBox
            cmbEspacios.ValueMember = "Id";
            // Selecciona el primer elemento por defecto
            if (cmbEspacios.Items.Count > 0)
                cmbEspacios.SelectedIndex = 0;
        }
        private void cmbEspacios_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Validar que el ítem seleccionado sea un objeto Espacio
            if (cmbEspacios.SelectedItem is Espacio espacio)
            {
                txtCapacidad.Text = espacio.Capacidad.ToString();
                txtTipo.Text = espacio.Tipo;
                txtUbicacion.Text = espacio.Ubicacion;
            }
        }

        //Abre el formulario que muestra las horas disponibles/ocupadas
        private void btnVerHorarios_Click(object sender, EventArgs e)
        {
            if (cmbEspacios.SelectedItem is Espacio espacio)
            {
                // Abre el formulario en modo modal (bloquea la ventana actual)
                FormVerHorarios f = new FormVerHorarios(espacio);
                f.ShowDialog();
            }
            else
            {
                MessageBox.Show("Seleccione un espacio primero.");
            }
        }

        // Boton de cerrar y regresa al formulario del menu del usuario
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
