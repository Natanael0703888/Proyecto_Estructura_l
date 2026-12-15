using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaReservaEspaciosEstudio.Clases
{
    // Clase que representa a un usuario docente.
    public class Docente : Usuario
    {
        // Constructor del docente. Recibe código, nombre y contraseña.
        // Envía prioridad 1 al constructor de Usuario.
        public Docente(string codigo, string nombre, string contraseña)
            : base(codigo, nombre, contraseña, 1)
        {
        }
        // Retorna el tipo de usuario para identificarlo.
        public override string ObtenerTipo()
        {
            return "Docente";
        }
    }
}
