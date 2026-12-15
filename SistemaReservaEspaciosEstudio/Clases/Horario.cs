using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaReservaEspaciosEstudio.Clases
{
    // Representa un bloque de tiempo en una fecha específica
    // Es usado por los espacios para definir disponibilidad de reservas
    public class Horario
    {
        // Fecha del horario.
        public DateTime Fecha { get; set; }
        // Hora de inicio del bloque.
        public TimeSpan HoraInicio { get; set; }
        // Hora de fin del bloque.
        public TimeSpan HoraFin { get; set; }
        // Constructor vacío para usos generales o serialización
        public Horario() { }
        // Constructor que establece fecha, hora inicial y final.
        public Horario(DateTime fecha, TimeSpan inicio, TimeSpan fin)
        {
            Fecha = fecha;
            HoraInicio = inicio;
            HoraFin = fin;
        }
        // Representación en texto del horario,
        public override string ToString()
        {
            return $"{Fecha.ToShortDateString()} | {HoraInicio} - {HoraFin}";
        }
    }
}
