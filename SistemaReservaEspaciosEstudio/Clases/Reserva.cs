using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaReservaEspaciosEstudio.Clases
{
    // Representa una reserva de un espacio en una fecha y hora específicas.
    public class Reserva
    {
        // Identificador único de la reserva
        public string Id { get; set; }
        // Usuario que realiza la reserva
        public Usuario Usuario { get; set; }
        // Usuario que realiza la reserva.
        public Espacio Espacio { get; set; }
        // Fecha de la reserva.
        public DateTime Fecha { get; set; }
        // Hora de inicio del periodo reservado.
        public TimeSpan HoraInicio { get; set; }
        // Hora de fin del periodo reservado.
        public TimeSpan HoraFin { get; set; }
        // Estado de la reserva 
        public string Estado { get; set; }
        // Constructor que crea una nueva reserva
        public Reserva(Usuario usuario, Espacio espacio, DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin)
        {
            Id = Guid.NewGuid().ToString();
            Usuario = usuario;
            Espacio = espacio;
            // Se guarda solo la fecha
            Fecha = fecha.Date;
            HoraInicio = horaInicio;
            HoraFin = horaFin;
            // Estado inicial.
            Estado = "Activa";
        }
        // Representación en texto de la reserva
        public override string ToString()
        {
            return $"{Id} - {Espacio?.Nombre} - {Fecha.ToShortDateString()} {HoraInicio:hh\\:mm}-{HoraFin:hh\\:mm} ({Estado})";
        }
    }
}
