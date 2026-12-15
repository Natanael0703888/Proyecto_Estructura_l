using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaReservaEspaciosEstudio.Clases
{
    // Clase estática que funciona como almacenamiento en memoria
    // para usuarios, espacios y reservas del sistema.
    public static class Repositorio
    {
        // Lista de todos los usuarios registrados.
        public static List<Usuario> Usuarios = new List<Usuario>();
        // Lista de todos los espacios disponibles para reservar
        public static List<Espacio> Espacios = new List<Espacio>();
        // Lista de todas las reservas realizadas
        public static List<Reserva> Reservas = new List<Reserva>();
        // Hora de apertura del sistema 
        private static readonly TimeSpan HoraApertura = new TimeSpan(7, 0, 0); //7 am
        // Hora de cierre del sistema 
        private static readonly TimeSpan HoraCierre = new TimeSpan(6, 0, 0);   //6 pm

        // Este método carga los espacios predeterminados.
        public static void Inicializar()
        {
            // Limpia la lista en caso de reiniciar el sistema.
            Espacios.Clear();

            Usuarios.Add(new Administrador());

            // Agrega cuatro cabinas para 4 personas
            Espacios.Add(new Espacio("C1", "Cabina 1", 4, "Cabina", "Biblioteca"));
            Espacios.Add(new Espacio("C2", "Cabina 2", 4, "Cabina", "Biblioteca"));
            Espacios.Add(new Espacio("C3", "Cabina 3", 4, "Cabina", "Biblioteca"));
            Espacios.Add(new Espacio("C4", "Cabina 4", 4, "Cabina", "Biblioteca"));

            // Cubículos individuales
            Espacios.Add(new Espacio("I1", "Cubículo 1", 1, "Individual", "Biblioteca"));
            Espacios.Add(new Espacio("I2", "Cubículo 2", 1, "Individual", "Biblioteca"));
            Espacios.Add(new Espacio("I3", "Cubículo 3", 1, "Individual", "Biblioteca"));
            Espacios.Add(new Espacio("I4", "Cubículo 4", 1, "Individual", "Biblioteca"));

            // Aulas (para 20 personas)
            Espacios.Add(new Espacio("A1", "Aula 1", 20, "Aula", "Edificio Minerva"));
            Espacios.Add(new Espacio("A2", "Aula 2", 20, "Aula", "Edificio Minerva"));
        }
    }
}
