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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            // Inicializa los espacios del sistema al iniciar
            Repositorio.Inicializar();
            // Carga los tipos de usuario disponibles
            CargarTiposUsuario();
        }

        // Carga en el ComboBox la lista de roles disponibles para el inicio de sesión
        private void CargarTiposUsuario()
        {
            comboTipoUsuario.Items.Add("Docente");
            comboTipoUsuario.Items.Add("Estudiante con Discapacidad");
            comboTipoUsuario.Items.Add("Estudiante");
            comboTipoUsuario.Items.Add("Invitado");
            
            // Selecciona el primer elemento por defecto.
            comboTipoUsuario.SelectedIndex = 0;
        }



        // Evento del botón "Iniciar Sesión"
        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            // Obtiene los datos ingresados por el usuario.
            string nombre = txtNomre.Text.Trim();
            string codigo = txtCodigo.Text.Trim();
            string contraseña = txtContraseña.Text;
            string tipo = comboTipoUsuario.SelectedItem?.ToString();
            // Validación de campos vacíos.
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(contraseña) ||
                string.IsNullOrWhiteSpace(tipo)) 
            {
                MessageBox.Show("Por favor complete todos los campos. ", "Campos incopletos",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            // *** Login automático del Administrador ***
            if (nombre == "admind" && contraseña == "admin123")
            {
                Usuario admin = new Administrador(); // usa el admin predeterminado

                MessageBox.Show("Bienvenido Administrador.", "Acceso concedido",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                FormAdministrador fa = new FormAdministrador(admin);
                fa.Show();
                this.Hide();
                return;
            }

            // * BUSCAR USUARIO EXISTENTE PRIMERO *
            Usuario usuario = Repositorio.Usuarios.FirstOrDefault(u => u.Nombre == nombre && u.Contraseña == contraseña);

            if (usuario == null)
            {
                usuario = CrearUsuarioSegunTipo(nombre, codigo, contraseña, tipo);

                if (usuario == null)
                {
                    MessageBox.Show("Por favor complete todos los campos.");
                    return;
                }

                Repositorio.Usuarios.Add(usuario);
            }

            // *** Confirmación de inicio de sesión ***
            DialogResult confirmar = MessageBox.Show("¿Está seguro que desea iniciar sesión?", "Confirmar inicio",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmar == DialogResult.No)
                return;

            // *** Creación del usuario ***
            Repositorio.Usuarios.Add(usuario);

            // *** Mensaje de sesión iniciada ***
            MessageBox.Show("Sesión iniciada correctamente.", "Bienvenido",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Abre el formulario correspondiente según el tipo de usuario.
            if (usuario is Administrador)
            {
                FormAdministrador fAdmin = new FormAdministrador(usuario);
                fAdmin.Show();
                this.Hide();
            }
            else
            {
                FormUsuario fUser = new FormUsuario(usuario);
                fUser.Show();
                this.Hide();
            }
        }

        // Crea y retorna un usuario según el tipo seleccionado en el ComboBox
        private Usuario CrearUsuarioSegunTipo(string nombre, string codigo, string contraseña, string tipo)
        {
            switch (tipo)
            {
                case "Docente":
                    // Docente(string codigo, string nombre, string contrasena)
                    return new Docente(codigo, nombre, contraseña);

                case "Estudiante con Discapacidad":
                    // Estudiante(string codigo, string nombre, string contrasena, bool discapacidad)
                    return new Estudiante(codigo, nombre, contraseña, true);

                case "Estudiante":
                    return new Estudiante(codigo, nombre, contraseña, false);

                case "Invitado":
                    // Invitado(string nombre, string contrasena)
                    return new Invitado(nombre, contraseña);
                default:
                    return null;

            }
        }

        //Evento del boton "Salir"
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void comboTipoUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtNomre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
