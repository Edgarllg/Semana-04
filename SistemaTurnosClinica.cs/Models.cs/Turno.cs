using System;

namespace Semana04.SistemaTurnosClinica.Models
{
    /// <summary>
    /// Estructura que representa un turno médico
    /// Tipo de valor almacenado en stack para eficiencia
    /// </summary>
    public struct Turno
    {
        // Campos públicos (struct permite acceso directo)
        public int NumeroTurno;
        public string Fecha;
        public string Hora;
        public string Estado; // "Pendiente", "Atendido", "Cancelado"

        /// <summary>
        /// Constructor del struct Turno
        /// </summary>
        public Turno(int numeroTurno, string fecha, string hora)
        {
            NumeroTurno = numeroTurno;
            Fecha = fecha;
            Hora = hora;
            Estado = "Pendiente"; // Estado inicial por defecto
        }

        /// <summary>
        /// Muestra la información del turno en consola
        /// </summary>
        public void MostrarTurno()
        {
            Console.WriteLine($"  Turno #{NumeroTurno} | {Fecha} {Hora} | Estado: {Estado}");
        }

        /// <summary>
        /// Valida si la fecha tiene formato correcto (básico)
        /// </summary>
        public bool ValidarFecha()
        {
            return !string.IsNullOrWhiteSpace(Fecha) && Fecha.Length >= 8;
        }
    }
}