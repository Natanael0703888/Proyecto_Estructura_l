using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaReservaEspaciosEstudio.Clases
{
    // Clase que representa a un usuario estudiante del sistema
    // Puede tener o no discapacidad, lo que afecta su prioridad
    public class Estudiante : Usuario
    {
        // Indica si el estudiante tiene alguna discapacidad.
        public bool TieneDiscapacidad { get; set; }
        // Constructor, si tiene discapacidad, su prioridad es 2; si no, es 3
        public Estudiante(string codigo, string nombre, string contraseña, bool discapacidad)
            : base(codigo, nombre, contraseña, discapacidad ? 2 : 3)
        {
            TieneDiscapacidad = discapacidad;
        }
        // Retorna una cadena que identifica el tipo de estudiante.
        public override string ObtenerTipo()
        {
            return TieneDiscapacidad ? "Estudiante con discapacidad" : "Estudiante";
        }
    }
}
