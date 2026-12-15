using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaReservaEspaciosEstudio.Clases
{
    // Clase que representa a un usuario invitado
    // Es el usuario con la prioridad más baja
    public class Invitado : Usuario
    {
        // Constructor del invitado.
        // Se usa "N/A" como código porque los invitados no tienen un código institucional.
        public Invitado(string nombre, string contraseña)
            : base("N/A", nombre, contraseña, 4)
        {
        }
        // Retorna una cadena que identifica el tipo de usuario
        public override string ObtenerTipo()
        {
            return "Invitado";
        }
    }
}
