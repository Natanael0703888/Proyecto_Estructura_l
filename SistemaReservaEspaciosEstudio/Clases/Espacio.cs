using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaReservaEspaciosEstudio.Clases
{
    // Clase que representa un espacio físico que se puede reservar
    // Puede ser un aula, cubiculo o cabina
    public class Espacio
    {
        // Identificador único del espacio
        public string Id { get; set; }
        // Nombre del espacio.
        public string Nombre { get; set; }
        // Cantidad máxima de personas que permite el espacio
        public int Capacidad { get; set; }
        // Ubicación del espacio
        public string Ubicacion { get; set; }
        // Tipo de espacio
        public string Tipo { get; set; }
        // Hora desde la cual el espacio está disponible.
        public TimeSpan HoraInicio { get; set; }
        // Hora hasta la cual el espacio está disponible.
        public TimeSpan HoraFin { get; set; }
        // Lista de horarios disponibles para reservar
        public List<Horario> HorariosDisponibles { get; set; }
        // Constructor que crea un espacio con horarios automáticos
        // desde las 7:00 hasta las 18:00, de lunes a viernes.
        public Espacio(string id, string nombre, int capacidad, string tipo, string ubicaion)
        {
            Id = id;
            Nombre = nombre;
            Capacidad = capacidad;
            Tipo = tipo;
            Ubicacion = ubicaion;

            HoraInicio = new TimeSpan(7, 0, 0);
            HoraFin = new TimeSpan(18, 0, 0);

            HorariosDisponibles = new List<Horario>();

            GenerarHorariosAutomaticos();
        }
        // Constructor que permite especificar el rango de horario manualmente
        public Espacio(string id, string nombre, int capacidad, string tipo, string ubicacion, TimeSpan horaInicio, TimeSpan horaFin)
        {
            Id = id;
            Nombre = nombre;
            Capacidad = capacidad;
            Tipo = tipo;
            Ubicacion = ubicacion;

            HoraInicio = horaInicio;
            HoraFin = horaFin;

            HorariosDisponibles = new List<Horario>();
        }
        // Agrega un horario a la lista de horarios disponibles
        public void AgregarHorario(Horario h)
        {
            HorariosDisponibles.Add(h);
        }

        // Dentro de la clase Espacio
        public void GenerarHorariosAutomaticos()
        {
            HorariosDisponibles = new List<Horario>();

            TimeSpan horaInicio = new TimeSpan(7, 0, 0);  // 7:00 AM
            TimeSpan horaFin = new TimeSpan(18, 0, 0);    // 6:00 PM

            // Lunes actual o el próximo
            int diff = (7 + (int)DayOfWeek.Monday - (int)DateTime.Today.DayOfWeek) % 7;
            DateTime lunes = DateTime.Today.AddDays(diff);

            for (int diaOffset = 0; diaOffset < 5; diaOffset++)
            {
                DateTime dia = lunes.AddDays(diaOffset);

                for (TimeSpan hora = horaInicio; hora < horaFin; hora = hora.Add(TimeSpan.FromHours(1)))
                {
                    TimeSpan fin = hora.Add(TimeSpan.FromHours(1));
                    HorariosDisponibles.Add(new Horario(dia, hora, fin));
                }
            }
        }
        // Retorna el nombre del espacio, útil al mostrarlo en listas o interfaces.
        public override string ToString()
        {
            return Nombre;
        }
    }
}
