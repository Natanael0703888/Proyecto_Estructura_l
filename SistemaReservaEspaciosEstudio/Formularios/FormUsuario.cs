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
    public partial class FormUsuario : Form
    {
        // Guarda el usuario que inició sesión
        private Usuario usuarioLogueado;

        // Constructor que recibe el usuario autenticado
        public FormUsuario(Usuario usuario)
        {
            InitializeComponent();
            usuarioLogueado = usuario;

            // Cargar los datos del usuario en los labels
            CargarDatosUsuario();

            // Ocultar tabla hasta que el usuario pida ver sus reservas
            dataReservas.Visible = false;

            // Configuración de tabla de reservas
            dataReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataReservas.MultiSelect = false;
            dataReservas.ReadOnly = true;
        }

        // Carga los datos del usuario según su tipo y prioridad
        private void CargarDatosUsuario()
        {
            // Mostrar nombre
            lblBienvenida.Text = $"Bienvenido, {usuarioLogueado.Nombre}";

            // Mostrar tipo de usuario según la clase
            lblTipoUsuario.Text = $"Tipo de usuario: {usuarioLogueado.GetType().Name}";

            // Mostrar prioridad si es estudiante o docente
            if (usuarioLogueado is Estudiante est)
                lblPrioridad.Text = $"Prioridad: {est.Prioridad}";
            else if (usuarioLogueado is Docente)
                lblPrioridad.Text = "Prioridad: 1 (Docente)";
            else if (usuarioLogueado is Administrador)
                lblPrioridad.Text = "Administrador (sin prioridad)";
            else if (usuarioLogueado is Invitado)
                lblPrioridad.Text = "Prioridad: 4 (Invitado)";
            else
                lblPrioridad.Text = "Prioridad: desconocida";
        }

        // Carga todas las reservas realizadas por el usuario
        private void CargarMisReservas()
        {
            var MisReservas = Repositorio.Reservas
         .Where(r => r.Usuario == usuarioLogueado)
         .Select(r => new
         {
             Reserva = r, // Guardamos la referencia REAL para cancelarla luego
             Espacio = r.Espacio.Nombre,
             Fecha = r.Fecha.ToShortDateString(),
             HoraInicio = r.HoraInicio,
             HoraFin = r.HoraFin,
             Estado = r.Estado
         })
         .ToList();

            dataReservas.DataSource = MisReservas;

            // Ocultar la columna "Reserva" pero siempre funcional para cancelar una reserva
            if (dataReservas.Columns["Reserva"] != null)
                dataReservas.Columns["Reserva"].Visible = false;

            // Si no tiene reservas, mostrar mensaje
            if (MisReservas.Count == 0)
            {
                MessageBox.Show("Aún no has realizado reservas.");
            }

            // Colorear reservas canceladas
            foreach (DataGridViewRow row in dataReservas.Rows)
            {
                if (row.Cells["Estado"].Value.ToString() == "Cancelada")
                {
                    row.DefaultCellStyle.ForeColor = Color.Red;
                }
            }
        }

        // Abre el formulario para crear una nueva reserva
        private void btnCrearReserva_Click(object sender, EventArgs e)
        {
            FormReservas f = new FormReservas(usuarioLogueado);
            f.Show();
        }

        // Abre el formulario que muestra todos los espacios disponibles
        private void btnVerEspacios_Click(object sender, EventArgs e)
        {
            FormEspacios f = new FormEspacios();
            f.Show();
        }

        // Muestra las reservas propias del usuario
        private void btnMisReservas_Click(object sender, EventArgs e)
        {
            CargarMisReservas();
            dataReservas.Visible = true;
        }

        // Cancelar una reserva seleccionada
        private void btnCancelarReserva_Click(object sender, EventArgs e)
        {
            if (dataReservas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una reserva para cancelarla.");
                return;
            }

            // Obtener la reserva seleccionada
            var fila = dataReservas.SelectedRows[0].DataBoundItem;
            var propReserva = fila.GetType().GetProperty("Reserva");
            var reservaSeleccionada = (Reserva)propReserva.GetValue(fila);

            // EVITAR cancelar reservas ya canceladas
            if (reservaSeleccionada.Estado == "Cancelada")
            {
                MessageBox.Show("Esta reserva ya está cancelada.");
                return;
            }

            // Confirmar con el usuario
            var confirmar = MessageBox.Show("¿Está seguro que desea cancelar esta reserva?", "Confirmar cancelación", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmar == DialogResult.No)
                return;

            // Cambiar estado
            reservaSeleccionada.Estado = "Cancelada";

            MessageBox.Show("La reserva ha sido cancelada.");

            // Recargar la tabla
            CargarMisReservas();
        }

        // Cerrar sesión y volver al login
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            FormLogin login = new FormLogin();
            login.Show();
            this.Close();
        }
    }
}
