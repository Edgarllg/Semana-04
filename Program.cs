using System;
using Semana04.SistemaTurnosClinica.Models;
using Semana04.SistemaTurnosClinica.Services;

namespace Semana04.SistemaTurnosClinica
{
    class Program
    {
        static void Main(string[] args)
        {
            SistemaClinica clinica = new SistemaClinica();
            bool continuar = true;

            MostrarBanner();

            while (continuar)
            {
                MostrarMenuPrincipal();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        RegistrarNuevoPaciente(clinica);
                        break;
                    case "2":
                        AsignarTurno(clinica);
                        break;
                    case "3":
                        CambiarEstadoTurno(clinica);
                        break;
                    case "4":
                        ConsultarPaciente(clinica);
                        break;
                    case "5":
                        MostrarReportePorEspecialidad(clinica);
                        break;
                    case "6":
                        clinica.MostrarReporteGeneral();
                        break;
                    case "7":
                        clinica.ListarTodosPacientes();
                        break;
                    case "8":
                        clinica.MostrarEstadisticas();
                        break;
                    case "0":
                        continuar = false;
                        MostrarDespedida();
                        break;
                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }

                if (continuar && opcion != "0")
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void MostrarBanner()
        {
            Console.Clear();
            Console.WriteLine("==============================================================");
            Console.WriteLine("    SISTEMA DE GESTION DE TURNOS - CLINICA MEDICA");
            Console.WriteLine("    Estructuras de Datos - Unidad I - Semana 04");
            Console.WriteLine("    Arrays | Matrices | Structs | Records | POO");
            Console.WriteLine("==============================================================");
            Console.WriteLine();
        }

        static void MostrarMenuPrincipal()
        {
            Console.WriteLine("\n===============================================");
            Console.WriteLine("           MENU PRINCIPAL");
            Console.WriteLine("===============================================");
            Console.WriteLine("  1. Registrar nuevo paciente");
            Console.WriteLine("  2. Asignar turno a paciente");
            Console.WriteLine("  3. Cambiar estado de turno");
            Console.WriteLine("  4. Consultar paciente");
            Console.WriteLine("  5. Reporte por especialidad");
            Console.WriteLine("  6. Reporte general");
            Console.WriteLine("  7. Listar todos los pacientes");
            Console.WriteLine("  8. Estadisticas del sistema");
            Console.WriteLine("  0. Salir");
            Console.WriteLine("===============================================");
            Console.Write("\nSeleccione una opcion: ");
        }

        static void RegistrarNuevoPaciente(SistemaClinica clinica)
        {
            Console.Clear();
            Console.WriteLine("\n===========================================");
            Console.WriteLine("  REGISTRO DE NUEVO PACIENTE");
            Console.WriteLine("===========================================\n");

            try
            {
                Console.Write("Cedula de identidad: ");
                string cedula = Console.ReadLine().Trim();

                if (string.IsNullOrWhiteSpace(cedula))
                {
                    Console.WriteLine("Error: La cedula no puede estar vacia.");
                    return;
                }

                Console.Write("Nombre completo: ");
                string nombre = Console.ReadLine().Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.WriteLine("Error: El nombre no puede estar vacio.");
                    return;
                }

                Console.Write("Edad: ");
                if (!int.TryParse(Console.ReadLine(), out int edad) || edad < 0 || edad > 120)
                {
                    Console.WriteLine("Error: Edad invalida.");
                    return;
                }

                Console.Write("Telefono: ");
                string telefono = Console.ReadLine().Trim();

                Console.Write("Email: ");
                string email = Console.ReadLine().Trim();

                Console.Write("Direccion: ");
                string direccion = Console.ReadLine().Trim();

                Contacto contacto = new Contacto(telefono, email, direccion);
                Paciente nuevoPaciente = new Paciente(cedula, nombre, edad, contacto);

                clinica.MostrarMenuEspecialidades();
                Console.Write("\nSeleccione especialidad (0-3): ");
                
                if (!int.TryParse(Console.ReadLine(), out int especialidad))
                {
                    Console.WriteLine("Error: Especialidad invalida.");
                    return;
                }

                clinica.RegistrarPaciente(especialidad, nuevoPaciente);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inesperado: " + ex.Message);
            }
        }

        static void AsignarTurno(SistemaClinica clinica)
        {
            Console.Clear();
            Console.WriteLine("\n===========================================");
            Console.WriteLine("  ASIGNAR TURNO");
            Console.WriteLine("===========================================\n");

            Console.Write("Cedula del paciente: ");
            string cedula = Console.ReadLine().Trim();

            Paciente paciente = clinica.BuscarPaciente(cedula);
            
            if (paciente == null)
            {
                Console.WriteLine("Paciente con cedula " + cedula + " no encontrado.");
                return;
            }

            Console.WriteLine("\nPaciente encontrado: " + paciente.Nombre);
            Console.WriteLine("Turnos actuales: " + paciente.CantidadTurnos + "/10");

            Console.Write("\nFecha del turno (dd/mm/yyyy): ");
            string fecha = Console.ReadLine().Trim();

            Console.Write("Hora del turno (hh:mm): ");
            string hora = Console.ReadLine()?.Trim() ?? "";

            if (paciente.AgregarTurno(fecha, hora))
            {
                Console.WriteLine("\nTurno asignado exitosamente!");
            }
        }

        static void CambiarEstadoTurno(SistemaClinica clinica)
        {
            Console.Clear();
            Console.WriteLine("\n===========================================");
            Console.WriteLine("  CAMBIAR ESTADO DE TURNO");
            Console.WriteLine("===========================================\n");

            Console.Write("Cedula del paciente: ");
            string cedula = Console.ReadLine().Trim();

            Paciente paciente = clinica.BuscarPaciente(cedula);
            
            if (paciente == null)
            {
                Console.WriteLine("Paciente no encontrado.");
                return;
            }

            paciente.MostrarInformacion();

            if (paciente.CantidadTurnos == 0)
            {
                Console.WriteLine("Este paciente no tiene turnos.");
                return;
            }

            Console.Write("\nNumero de turno a modificar: ");
            if (!int.TryParse(Console.ReadLine(), out int numeroTurno))
            {
                Console.WriteLine("Numero invalido.");
                return;
            }

            Console.WriteLine("\nEstados disponibles:");
            Console.WriteLine("  1. Pendiente");
            Console.WriteLine("  2. Atendido");
            Console.WriteLine("  3. Cancelado");
            Console.Write("\nSeleccione (1-3): ");

            string opcion = Console.ReadLine() ?? "";
            string nuevoEstado = "";

            if (opcion == "1")
                nuevoEstado = "Pendiente";
            else if (opcion == "2")
                nuevoEstado = "Atendido";
            else if (opcion == "3")
                nuevoEstado = "Cancelado";

            if (string.IsNullOrEmpty(nuevoEstado))
            {
                Console.WriteLine("Opcion invalida.");
                return;
            }

            paciente.CambiarEstadoTurno(numeroTurno, nuevoEstado);
        }

        static void ConsultarPaciente(SistemaClinica clinica)
        {
            Console.Clear();
            Console.WriteLine("\n===========================================");
            Console.WriteLine("  CONSULTAR PACIENTE");
            Console.WriteLine("===========================================\n");

            Console.Write("Cedula del paciente: ");
            string cedula = Console.ReadLine().Trim();

            var resultado = clinica.BuscarPacienteConEspecialidad(cedula);
            
            if (resultado.paciente == null)
            {
                Console.WriteLine("\nPaciente no encontrado.");
                return;
            }

            Console.WriteLine("\nEspecialidad: " + clinica.ObtenerNombreEspecialidad(resultado.especialidad));
            resultado.paciente.MostrarInformacion();
            resultado.paciente.MostrarEstadisticas();
        }

        static void MostrarReportePorEspecialidad(SistemaClinica clinica)
        {
            Console.Clear();
            clinica.MostrarMenuEspecialidades();
            
            Console.Write("\nSeleccione especialidad (0-3): ");
            
            if (!int.TryParse(Console.ReadLine(), out int especialidad))
            {
                Console.WriteLine("Especialidad invalida.");
                return;
            }

            clinica.MostrarReportePorEspecialidad(especialidad);
        }

        static void MostrarDespedida()
        {
            Console.Clear();
            Console.WriteLine("\n==============================================================");
            Console.WriteLine("              Gracias por usar el sistema!");
            Console.WriteLine("         Sistema de Gestion de Turnos - Clinica");
            Console.WriteLine("              Semana 04 - Estructuras de Datos");
            Console.WriteLine("==============================================================\n");
        }
    }
}