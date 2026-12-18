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
    public partial class FormAdministrador : Form
    {
        private bool esPlaceholder = true;
        // Guarda al administrador que inició sesión
        private Usuario adminLogueado;
        public FormAdministrador(Usuario usuario)
        {
            InitializeComponent();
            adminLogueado = usuario;

            // Muestra la un mensaje de bienvenida en el label
            lblBienvenidoAdmin.Text = "Bienvenido Administrador";

            // Cargar combo con cabinas
            CargarCabinas();
            // Mostrar todas las reservas del sistema
            MostrarReservas();
        }

        private void CargarCabinas()
        {
            // Usamos SOLO objetos de tipo Espacio para evitar errores con DisplayMember.
            // Agregamos un espacio especial para todos los espacios.

            var lista = new List<Espacio>();

            // Espacio falso para representar la opción de filtro de todos los espacios
            lista.Add(new Espacio(
                id: "ALL",
                nombre: "Todas las cabinas",
                capacidad: 0,
                tipo: "Filtro",
                ubicacion: "Sistema",
                horaInicio: TimeSpan.Zero,
                horaFin: TimeSpan.Zero
            ));

            // Agregar espacios reales
            lista.AddRange(Repositorio.Espacios);

            // Asignar lista al ComboBox
            cmbCabina.DataSource = lista;

            // Mostrar el nombre del espacio
            cmbCabina.DisplayMember = "Nombre";

            // Para obtener luego el Id del espacio
            cmbCabina.ValueMember = "Id";
            // Selecciona todos los espacios
            cmbCabina.SelectedIndex = 0;
        }

        private void MostrarReservas()
        {
            // Copia las reservas a una lista temporal
            var reservas = Repositorio.Reservas.ToList();

            // 1) Filtro por espacio seleccionado en el ComboBox
            if (cmbCabina.SelectedItem is Espacio cabina &&
                cmbCabina.SelectedIndex > 0)
            {
                reservas = reservas.Where(r => r.Espacio.Id == cabina.Id).ToList();
            }

            // 2) Filtro por texto de búsqueda (multicampo)
            string texto = txtBuscar.Text.Trim().ToLower();
            // Si el TextBox tiene el placeholder, lo tratamos como vacío (sin filtro)
            if (texto == "buscar")
                texto = "";

            if (!string.IsNullOrEmpty(texto))
            {
                reservas = reservas.Where(r =>
                    (r.Id != null && r.Id.ToLower().Contains(texto)) ||
                    (r.Espacio?.Nombre != null && r.Espacio.Nombre.ToLower().Contains(texto)) ||
                    (r.Usuario?.Nombre != null && r.Usuario.Nombre.ToLower().Contains(texto)) ||
                    (r.Usuario != null && r.Usuario.ObtenerTipo().ToLower().Contains(texto)) ||
                    r.Fecha.ToString("dd/MM/yyyy").Contains(texto) ||
                    (r.Estado != null && r.Estado.ToLower().Contains(texto))
                ).ToList();
            }

            // Ordena las reservas por fecha y hora
            reservas = reservas
                .OrderBy(r => r.Fecha)
                .ThenBy(r => r.HoraInicio)
                .ToList();

            // Limpia la tabla antes de volver a llenarla
            dgvReservas.Rows.Clear();

            // Llena el DataGridView con las reservas
            foreach (var r in reservas)
            {
                int fila = dgvReservas.Rows.Add(
                    r.Id,
                    r.Espacio.Nombre,
                    r.Usuario?.Nombre ?? "N/A",
                    r.Usuario?.ObtenerTipo() ?? "N/A",   // muestra Docente/Estudiante/Invitado real
                    r.Fecha.ToString("dd/MM/yyyy"),
                    r.HoraInicio.ToString(@"hh\:mm"),
                    r.HoraFin.ToString(@"hh\:mm"),
                    r.Estado
                );

                // Colorear de color gris las reservas no activas 
                if (r.Estado != "Activa")
                {
                    dgvReservas.Rows[fila].DefaultCellStyle.ForeColor = Color.Gray;
                }
            }

            // Muestra la cantidad total de reservas encontradas
            lblTotalReservas.Text = $"Total de reservas: {reservas.Count}";
        }

        //Para cerrar la sesion de administrador
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            FormLogin login = new FormLogin();
            login.Show();
            this.Close();
        }

        // Evento cuando el admin cambia la cabina del ComboBox
        private void cmbCabina_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarReservas(); // Actualiza el DataGridView
        }

        // Botón para actualizar manualmente la tabla
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            MostrarReservas(); // Actualiza el DataGridView
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            // Si el placeholder está activo y el texto ya no es exactamente "Buscar",
            // significa que el usuario empezó a escribir: limpiamos el placeholder.
            if (esPlaceholder && txtBuscar.Text != "Buscar")
            {
                esPlaceholder = false;

                // Quitamos la palabra "Buscar" de lo que haya escrito
                string nuevo = txtBuscar.Text.Replace("Buscar", "");
                txtBuscar.Text = nuevo;

                txtBuscar.ForeColor = Color.Black;
                txtBuscar.SelectionStart = txtBuscar.Text.Length;
            }
        }

        private void txtBuscar_Leave(object sender, EventArgs e)
        {
            // Si queda vacío al salir, restaurar el placeholder
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                esPlaceholder = true;
                txtBuscar.Text = "Buscar";
                txtBuscar.ForeColor = Color.Gray;
            }
        }
    }
}
