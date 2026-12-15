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
    public partial class FormReservas : Form
    {
        // Usuario que está realizando la reserva
        private Usuario usuarioLogueado;
        public FormReservas(Usuario usuario)
        {
            InitializeComponent();

            // Guardamos el usuario que inició sesión
            usuarioLogueado = usuario;

            // Cargar combos de espacios y horas
            CargarEspacios();
            CargarHoras();



            // Evento para actualizar horas fin cuando cambia la hora de inicio
            comboHoraInicio.SelectedIndexChanged += new EventHandler(comboHoraInicio_SelectedIndexChanged);
        }

        // Cargar espacios disponibles
        private void CargarEspacios()
        {
            comboEspacios.Items.Clear();

            // Agregar nombre de cada espacio registrado
            foreach (Espacio esp in Repositorio.Espacios)
            {
                comboEspacios.Items.Add(esp.Nombre);
            }

            // Seleccionar el primer espacio por defecto
            if (comboEspacios.Items.Count > 0)
                comboEspacios.SelectedIndex = 0;
        }

        // Cargar horas disponibles
        private void CargarHoras()
        {
            comboHoraInicio.Items.Clear();
            comboHoraFin.Items.Clear();

            // Horas de 7:00 AM a 6:00 PM
            for (int hora = 7; hora <= 18; hora++)
            {
                string h = hora.ToString("00") + ":00";
                comboHoraInicio.Items.Add(h);
                comboHoraFin.Items.Add(h);
            }

            // Seleccionar la primera hora inicio
            comboHoraInicio.SelectedIndex = 0;
            ActualizarHorasFin();
        }

        // Actualizar las horas Fin para que siempre sean una hora despues de la hora inicio
        private void ActualizarHorasFin()
        {
            if (comboHoraInicio.SelectedItem == null) return;

            int indexHoraInicio = comboHoraInicio.SelectedIndex;

            comboHoraFin.Items.Clear();

            // // Solo agregamos horas posteriores a la hora de inicio
            for (int i = indexHoraInicio + 1; i < comboHoraInicio.Items.Count; i++)
            {
                comboHoraFin.Items.Add(comboHoraInicio.Items[i]);
            }

            // Siempre seleccionar la primera hora disponible
            if (comboHoraFin.Items.Count > 0)
                comboHoraFin.SelectedIndex = 0;
        }
        private void comboHoraInicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarHorasFin();
        }

        // Guardar la reserva
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar selección de espacio
            if (comboEspacios.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un espacio.");
                return;
            }

            // Obtener el espacio seleccionado
            string nombreEspacio = comboEspacios.SelectedItem.ToString();
            Espacio espacio = Repositorio.Espacios
                .FirstOrDefault(x => x.Nombre == nombreEspacio);

            if (espacio == null)
            {
                MessageBox.Show("Error: el espacio no existe.");
                return;
            }

            // Fecha selecionada
            DateTime fecha = dateTimePicker1.Value.Date;

            // Validar selección de horas
            if (comboHoraInicio.SelectedItem == null || comboHoraFin.SelectedItem == null)
            {
                MessageBox.Show("Seleccione la hora de inicio y de fin.");
                return;
            }

            string inicioStr = comboHoraInicio.SelectedItem.ToString();
            string finStr = comboHoraFin.SelectedItem.ToString();

            // Convertir cadenas a TimeSpan
            if (!TimeSpan.TryParse(inicioStr, out TimeSpan inicioTs) ||
                !TimeSpan.TryParse(finStr, out TimeSpan finTs))
            {
                MessageBox.Show("Formato de hora inválido.");
                return;
            }

            // Validar que inicio < fin
            if (inicioTs >= finTs)
            {
                MessageBox.Show("La hora de inicio debe ser menor que la hora fin.");
                return;
            }

            // Confirmacion para crear o no la reserva
            DialogResult confirmacion = MessageBox.Show(
                $"¿Desea confirmar la reserva?\n\nEspacio: {espacio.Nombre}\nFecha: {fecha.ToShortDateString()}\nDe {inicioTs:hh\\:mm} a {finTs:hh\\:mm}",
                "Confirmar reserva",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion == DialogResult.No)
            {
                return; // Si da "No", no se guarda nada
            }

            // Crear la reserva usando el nuevo constructor
            Reserva nueva = new Reserva(usuarioLogueado, espacio, fecha, inicioTs, finTs);

            // Guardarla en la lista de de la clase repositorio
            Repositorio.Reservas.Add(nueva);

            MessageBox.Show("Reserva creada correctamente.");
            this.Close();
        }

        // Boton de cancelar y se cierra automaticamente el usuario
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
