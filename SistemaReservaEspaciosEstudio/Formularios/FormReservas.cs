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
                MessageBox.Show("Seleccione un espacio.", "Falta espacio",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener el espacio seleccionado
            string nombreEspacio = comboEspacios.SelectedItem.ToString();
            Espacio espacio = Repositorio.Espacios
                .FirstOrDefault(x => x.Nombre == nombreEspacio);

            if (espacio == null)
            {
                MessageBox.Show("Error: el espacio no existe.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Fecha seleccionada
            DateTime fecha = dateTimePicker1.Value.Date;

            // --- VALIDACIÓN 1: fecha no pasada ---
            if (fecha < DateTime.Today)
            {
                MessageBox.Show("No se puede reservar en una fecha pasada.",
                    "Fecha inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- VALIDACIÓN 2: solo lunes a viernes ---
            if (fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday)
            {
                MessageBox.Show("Solo se puede reservar de lunes a viernes.",
                    "Fecha inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar selección de horas
            if (comboHoraInicio.SelectedItem == null || comboHoraFin.SelectedItem == null)
            {
                MessageBox.Show("Seleccione la hora de inicio y de fin.", "Falta horario",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string inicioStr = comboHoraInicio.SelectedItem.ToString();
            string finStr = comboHoraFin.SelectedItem.ToString();

            // Convertir cadenas a TimeSpan
            if (!TimeSpan.TryParse(inicioStr, out TimeSpan inicioTs) ||
                !TimeSpan.TryParse(finStr, out TimeSpan finTs))
            {
                MessageBox.Show("Formato de hora inválido.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // --- VALIDACIÓN 3: inicio < fin ---
            if (inicioTs >= finTs)
            {
                MessageBox.Show("La hora de inicio debe ser menor que la hora fin.",
                    "Horario inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- VALIDACIÓN 4: horario dentro del rango del espacio ---
            if (inicioTs < espacio.HoraInicio || finTs > espacio.HoraFin)
            {
                MessageBox.Show(
                    $"El horario debe estar entre {espacio.HoraInicio:hh\\:mm} y {espacio.HoraFin:hh\\:mm}.",
                    "Horario fuera de rango", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- VALIDACIÓN 5: conflicto con reserva existente del espacio ---
            if (Repositorio.HayConflicto(espacio, fecha, inicioTs, finTs))
            {
                MessageBox.Show(
                    "Ya existe una reserva activa para ese espacio en ese horario.\n" +
                    "Elegí otro horario u otro espacio.",
                    "Conflicto de reserva", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- VALIDACIÓN 6 (opcional): el usuario ya tiene reserva en ese bloque ---
            if (Repositorio.UsuarioTieneReservaEnBloque(usuarioLogueado, fecha, inicioTs, finTs))
            {
                MessageBox.Show(
                    "Ya tenés una reserva activa en ese mismo horario.\n" +
                    "No podés reservar dos espacios a la vez.",
                    "Reserva duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirmación para crear o no la reserva
            DialogResult confirmacion = MessageBox.Show(
                $"¿Desea confirmar la reserva?\n\nEspacio: {espacio.Nombre}\nFecha: {fecha.ToShortDateString()}\nDe {inicioTs:hh\\:mm} a {finTs:hh\\:mm}",
                "Confirmar reserva",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion == DialogResult.No)
                return;

            // Crear la reserva usando el nuevo constructor
            Reserva nueva = new Reserva(usuarioLogueado, espacio, fecha, inicioTs, finTs);

            // Guardarla en la lista de la clase repositorio
            Repositorio.Reservas.Add(nueva);

            MessageBox.Show("Reserva creada correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        // Boton de cancelar y se cierra automaticamente el usuario
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
