using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaReservaEspaciosEstudio.Clases
{
    // Clase base abstracta para todos los tipos de usuario del sistema
    // Esta clase se hereda por Administrador, Docente, Estudiante e Invitado
    public abstract class Usuario
    {
        // Código único del usuario 
        public string Codigo { get; set; }
        // Nombre del usuario
        public string Nombre { get; set; }
        // Contraseña del usuario
        public string Contraseña { get; set; }
        // Prioridad del usuaro
        public int Prioridad { get; set; }
        // Constructor que inicializa los datos del usuario
        public Usuario(string codigo, string nombre, string contraseña, int prioridad)
        {
            Codigo = codigo;
            Nombre = nombre;
            Contraseña = contraseña;
            Prioridad = prioridad;
        }
        // Método abstracto que se implementa en cada clase hija
        public abstract string ObtenerTipo();
    }
}
