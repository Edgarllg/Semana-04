using System;

namespace Semana04.SistemaTurnosClinica.Models
{
    /// <summary>
    /// Clase que representa un paciente con encapsulamiento de datos
    /// Implementa principios de POO: encapsulamiento, abstracción
    /// </summary>
    public class Paciente
    {
        // Atributos privados (encapsulamiento)
        private string cedula;
        private string nombre;
        private int edad;
        private Contacto contacto;
        private Turno[] turnos; // Array de turnos
        private int cantidadTurnos;
        private const int MAX_TURNOS = 10;

        /// <summary>
        /// Constructor que inicializa un paciente
        /// </summary>
        public Paciente(string cedula, string nombre, int edad, Contacto contacto)
        {
            this.cedula = cedula;
            this.nombre = nombre;
            this.edad = edad;
            this.contacto = contacto;
            this.turnos = new Turno[MAX_TURNOS];
            this.cantidadTurnos = 0;
        }

        // Propiedades de solo lectura (getters)
        public string Cedula 
        { 
            get { return cedula; } 
        }

        public string Nombre 
        { 
            get { return nombre; } 
        }

        public int Edad 
        { 
            get { return edad; } 
        }

        public Contacto DatosContacto 
        { 
            get { return contacto; } 
        }

        public int CantidadTurnos
        {
            get { return cantidadTurnos; }
        }

        /// <summary>
        /// Agrega un nuevo turno al paciente
        /// Retorna true si se agregó exitosamente
        /// </summary>
        public bool AgregarTurno(string fecha, string hora)
        {
            if (cantidadTurnos >= MAX_TURNOS)
            {
                Console.WriteLine($"⚠ Error: El paciente {nombre} ha alcanzado el máximo de {MAX_TURNOS} turnos.");
                return false;
            }

            // Validación básica de fecha y hora
            if (string.IsNullOrWhiteSpace(fecha) || string.IsNullOrWhiteSpace(hora))
            {
                Console.WriteLine("⚠ Error: Fecha u hora inválida.");
                return false;
            }

            int numeroTurno = cantidadTurnos + 1;
            turnos[cantidadTurnos] = new Turno(numeroTurno, fecha, hora);
            cantidadTurnos++;
            
            Console.WriteLine($"✓ Turno #{numeroTurno} asignado para {fecha} a las {hora}");
            return true;
        }

        /// <summary>
        /// Cambia el estado de un turno específico
        /// Estados válidos: Pendiente, Atendido, Cancelado
        /// </summary>
        public bool CambiarEstadoTurno(int numeroTurno, string nuevoEstado)
        {
            // Validación del número de turno
            if (numeroTurno < 1 || numeroTurno > cantidadTurnos)
            {
                Console.WriteLine("⚠ Error: Número de turno inválido.");
                return false;
            }

            // Validación del estado
            if (nuevoEstado != "Pendiente" && nuevoEstado != "Atendido" && nuevoEstado != "Cancelado")
            {
                Console.WriteLine("⚠ Error: Estado inválido. Use: Pendiente, Atendido o Cancelado");
                return false;
            }

            // Búsqueda y modificación del turno
            for (int i = 0; i < cantidadTurnos; i++)
            {
                if (turnos[i].NumeroTurno == numeroTurno)
                {
                    // Structs requieren reasignación completa para modificar
                    Turno turnoModificado = turnos[i];
                    turnoModificado.Estado = nuevoEstado;
                    turnos[i] = turnoModificado;
                    
                    Console.WriteLine($"✓ Estado del turno #{numeroTurno} cambiado a: {nuevoEstado}");
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Obtiene un turno específico por su número
        /// </summary>
        public Turno? ObtenerTurno(int numeroTurno)
        {
            for (int i = 0; i < cantidadTurnos; i++)
            {
                if (turnos[i].NumeroTurno == numeroTurno)
                {
                    return turnos[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Filtra y retorna turnos por estado específico
        /// Ejemplo: obtener solo turnos "Pendientes"
        /// </summary>
        public Turno[] ObtenerTurnosPorEstado(string estado)
        {
            // Primer paso: contar cuántos turnos coinciden
            int contador = 0;
            for (int i = 0; i < cantidadTurnos; i++)
            {
                if (turnos[i].Estado == estado)
                    contador++;
            }

            // Segundo paso: crear array del tamaño exacto
            Turno[] turnosFiltrados = new Turno[contador];
            int index = 0;
            
            // Tercer paso: copiar los turnos que coinciden
            for (int i = 0; i < cantidadTurnos; i++)
            {
                if (turnos[i].Estado == estado)
                {
                    turnosFiltrados[index] = turnos[i];
                    index++;
                }
            }

            return turnosFiltrados;
        }

        /// <summary>
        /// Muestra toda la información del paciente de forma estructurada
        /// </summary>
        public void MostrarInformacion()
        {
            Console.WriteLine("\n" + new string('═', 60));
            Console.WriteLine($"║  PACIENTE: {nombre.ToUpper()}");
            Console.WriteLine(new string('═', 60));
            Console.WriteLine($"║  Cédula: {cedula}");
            Console.WriteLine($"║  Edad: {edad} años");
            Console.WriteLine($"║  Teléfono: {contacto.Telefono}");
            Console.WriteLine($"║  Email: {contacto.Email}");
            Console.WriteLine($"║  Dirección: {contacto.Direccion}");
            Console.WriteLine(new string('─', 60));
            Console.WriteLine($"║  TURNOS REGISTRADOS: {cantidadTurnos}/{MAX_TURNOS}");
            Console.WriteLine(new string('─', 60));
            
            if (cantidadTurnos == 0)
            {
                Console.WriteLine("║  (No hay turnos registrados)");
            }
            else
            {
                for (int i = 0; i < cantidadTurnos; i++)
                {
                    Console.Write("║  ");
                    turnos[i].MostrarTurno();
                }
            }
            
            Console.WriteLine(new string('═', 60) + "\n");
        }

        /// <summary>
        /// Genera un resumen corto del paciente
        /// </summary>
        public string ObtenerResumen()
        {
            return $"{nombre} (CI: {cedula}) - {cantidadTurnos} turno(s)";
        }

        /// <summary>
        /// Cuenta turnos por estado
        /// </summary>
        public void MostrarEstadisticas()
        {
            int pendientes = 0, atendidos = 0, cancelados = 0;

            for (int i = 0; i < cantidadTurnos; i++)
            {
                switch (turnos[i].Estado)
                {
                    case "Pendiente":
                        pendientes++;
                        break;
                    case "Atendido":
                        atendidos++;
                        break;
                    case "Cancelado":
                        cancelados++;
                        break;
                }
            }

            Console.WriteLine($"\nEstadísticas de {nombre}:");
            Console.WriteLine($"  - Pendientes: {pendientes}");
            Console.WriteLine($"  - Atendidos: {atendidos}");
            Console.WriteLine($"  - Cancelados: {cancelados}");
            Console.WriteLine($"  - Total: {cantidadTurnos}");
        }
    }
}