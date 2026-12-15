using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaReservaEspaciosEstudio.Clases
{
    
    public class Administrador : Usuario
    {
        // Constructor para administradores creados manualmente desde el login
        public Administrador(string codigo, string nombre, string contraseña)
            : base(codigo, nombre, contraseña, 0)
        {
        }

        // Constructor para el administrador predeterminado del sistema
        public Administrador()
            : base("000", "admind", "admin123", 0)
        {
        }

        public override string ObtenerTipo()
        {
            return "Administrador";
        }
    }
}
