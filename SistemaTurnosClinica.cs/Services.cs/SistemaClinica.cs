using System;
using Semana04.SistemaTurnosClinica.Models;

namespace Semana04.SistemaTurnosClinica.Services
{
    public class SistemaClinica
    {
        private const int MAX_PACIENTES_POR_ESPECIALIDAD = 20;
        private const int TOTAL_ESPECIALIDADES = 4;

        private Paciente[,] matrizPacientes;
        private int[] pacientesPorEspecialidad;
        private string[] nombreEspecialidades;

        public SistemaClinica()
        {
            matrizPacientes = new Paciente[TOTAL_ESPECIALIDADES, MAX_PACIENTES_POR_ESPECIALIDAD];
            pacientesPorEspecialidad = new int[TOTAL_ESPECIALIDADES];
            
            nombreEspecialidades = new string[TOTAL_ESPECIALIDADES];
            nombreEspecialidades[0] = "Medicina General";
            nombreEspecialidades[1] = "Odontologia";
            nombreEspecialidades[2] = "Pediatria";
            nombreEspecialidades[3] = "Cardiologia";

            for (int i = 0; i < TOTAL_ESPECIALIDADES; i++)
            {
                pacientesPorEspecialidad[i] = 0;
            }

            Console.WriteLine("Sistema de clinica inicializado correctamente");
        }

        public bool RegistrarPaciente(int especialidad, Paciente paciente)
        {
            if (especialidad < 0 || especialidad >= TOTAL_ESPECIALIDADES)
            {
                Console.WriteLine("Error: Especialidad invalida.");
                return false;
            }

            if (BuscarPaciente(paciente.Cedula) != null)
            {
                Console.WriteLine("Error: Ya existe un paciente con cedula " + paciente.Cedula);
                return false;
            }

            if (pacientesPorEspecialidad[especialidad] >= MAX_PACIENTES_POR_ESPECIALIDAD)
            {
                Console.WriteLine("Error: No hay cupos disponibles en " + nombreEspecialidades[especialidad]);
                Console.WriteLine("   Capacidad maxima: " + MAX_PACIENTES_POR_ESPECIALIDAD + " pacientes");
                return false;
            }

            int posicion = pacientesPorEspecialidad[especialidad];
            matrizPacientes[especialidad, posicion] = paciente;
            pacientesPorEspecialidad[especialidad]++;

            Console.WriteLine("\nPaciente " + paciente.Nombre + " registrado exitosamente");
            Console.WriteLine("  Especialidad: " + nombreEspecialidades[especialidad]);
            Console.WriteLine("  Posicion: " + (posicion + 1) + "/" + MAX_PACIENTES_POR_ESPECIALIDAD);
            
            return true;
        }

        public Paciente? BuscarPaciente(string cedula)
        {
            for (int i = 0; i < TOTAL_ESPECIALIDADES; i++)
            {
                for (int j = 0; j < pacientesPorEspecialidad[i]; j++)
                {
                    if (matrizPacientes[i, j].Cedula == cedula)
                    {
                        return matrizPacientes[i, j];
                    }
                }
            }

            return null;
        }

        public (Paciente? paciente, int especialidad) BuscarPacienteConEspecialidad(string cedula)
        {
            for (int i = 0; i < TOTAL_ESPECIALIDADES; i++)
            {
                for (int j = 0; j < pacientesPorEspecialidad[i]; j++)
                {
                    if (matrizPacientes[i, j].Cedula == cedula)
                    {
                        return (matrizPacientes[i, j], i);
                    }
                }
            }

            return (null, -1);
        }

        public void MostrarReportePorEspecialidad(int especialidad)
        {
            if (especialidad < 0 || especialidad >= TOTAL_ESPECIALIDADES)
            {
                Console.WriteLine("Error: Especialidad invalida.");
                return;
            }

            string nombreEsp = nombreEspecialidades[especialidad];
            int totalPacientes = pacientesPorEspecialidad[especialidad];

            Console.WriteLine("\n======================================================================");
            Console.WriteLine("  REPORTE: " + nombreEsp.ToUpper());
            Console.WriteLine("======================================================================");
            Console.WriteLine("  Total de pacientes: " + totalPacientes + "/" + MAX_PACIENTES_POR_ESPECIALIDAD);
            Console.WriteLine("  Cupos disponibles: " + (MAX_PACIENTES_POR_ESPECIALIDAD - totalPacientes));
            Console.WriteLine("======================================================================");

            if (totalPacientes == 0)
            {
                Console.WriteLine("\n  No hay pacientes registrados en esta especialidad.\n");
                return;
            }

            for (int i = 0; i < totalPacientes; i++)
            {
                Console.WriteLine("\n  [" + (i + 1) + "] " + matrizPacientes[especialidad, i].ObtenerResumen());
                matrizPacientes[especialidad, i].MostrarInformacion();
            }
        }

        public void MostrarReporteGeneral()
        {
            Console.WriteLine("\n======================================================================");
            Console.WriteLine("  REPORTE GENERAL DE LA CLINICA");
            Console.WriteLine("======================================================================");

            int totalPacientes = 0;
            int totalTurnos = 0;

            for (int i = 0; i < TOTAL_ESPECIALIDADES; i++)
            {
                int pacientesEsp = pacientesPorEspecialidad[i];
                totalPacientes += pacientesEsp;

                int turnosEsp = 0;
                for (int j = 0; j < pacientesEsp; j++)
                {
                    turnosEsp += matrizPacientes[i, j].CantidadTurnos;
                }
                totalTurnos += turnosEsp;

                Console.WriteLine("\n  " + nombreEspecialidades[i] + ":");
                Console.WriteLine("    - Pacientes: " + pacientesEsp + "/" + MAX_PACIENTES_POR_ESPECIALIDAD);
                Console.WriteLine("    - Turnos totales: " + turnosEsp);
                
                double ocupacion = (pacientesEsp * 100.0 / MAX_PACIENTES_POR_ESPECIALIDAD);
                Console.WriteLine("    - Ocupacion: " + ocupacion.ToString("F1") + "%");
            }

            Console.WriteLine("\n----------------------------------------------------------------------");
            Console.WriteLine("  TOTALES:");
            Console.WriteLine("    - Pacientes registrados: " + totalPacientes);
            Console.WriteLine("    - Turnos asignados: " + totalTurnos);
            Console.WriteLine("    - Capacidad total: " + (TOTAL_ESPECIALIDADES * MAX_PACIENTES_POR_ESPECIALIDAD) + " pacientes");
            
            double ocupacionGeneral = (totalPacientes * 100.0 / (TOTAL_ESPECIALIDADES * MAX_PACIENTES_POR_ESPECIALIDAD));
            Console.WriteLine("    - Ocupacion general: " + ocupacionGeneral.ToString("F1") + "%");
            Console.WriteLine("======================================================================\n");
        }

        public void MostrarMenuEspecialidades()
        {
            Console.WriteLine("\n-----------------------------------------");
            Console.WriteLine("  ESPECIALIDADES DISPONIBLES");
            Console.WriteLine("-----------------------------------------");
            
            for (int i = 0; i < TOTAL_ESPECIALIDADES; i++)
            {
                int disponibles = MAX_PACIENTES_POR_ESPECIALIDAD - pacientesPorEspecialidad[i];
                Console.WriteLine(" " + i + ". " + nombreEspecialidades[i] + " (" + disponibles + " cupos)");
            }
            
            Console.WriteLine("-----------------------------------------");
        }

        public string ObtenerNombreEspecialidad(int especialidad)
        {
            if (especialidad >= 0 && especialidad < TOTAL_ESPECIALIDADES)
            {
                return nombreEspecialidades[especialidad];
            }
            return "Desconocida";
        }

        public void ListarTodosPacientes()
        {
            Console.WriteLine("\n-------------------------------------------------------------");
            Console.WriteLine("  LISTA COMPLETA DE PACIENTES");
            Console.WriteLine("-------------------------------------------------------------\n");

            int contador = 1;
            bool hayPacientes = false;

            for (int i = 0; i < TOTAL_ESPECIALIDADES; i++)
            {
                if (pacientesPorEspecialidad[i] > 0)
                {
                    hayPacientes = true;
                    Console.WriteLine("\n  " + nombreEspecialidades[i] + ":");
                    
                    for (int j = 0; j < pacientesPorEspecialidad[i]; j++)
                    {
                        Console.WriteLine("    " + contador + ". " + matrizPacientes[i, j].ObtenerResumen());
                        contador++;
                    }
                }
            }

            if (!hayPacientes)
            {
                Console.WriteLine("  No hay pacientes registrados en el sistema.\n");
            }
        }

        public void MostrarEstadisticas()
        {
            int totalPacientes = 0;
            int especialidadMasPacientes = 0;
            int maxPacientes = 0;

            for (int i = 0; i < TOTAL_ESPECIALIDADES; i++)
            {
                totalPacientes += pacientesPorEspecialidad[i];
                
                if (pacientesPorEspecialidad[i] > maxPacientes)
                {
                    maxPacientes = pacientesPorEspecialidad[i];
                    especialidadMasPacientes = i;
                }
            }

            Console.WriteLine("\n============================================");
            Console.WriteLine("  ESTADISTICAS DEL SISTEMA");
            Console.WriteLine("============================================");
            Console.WriteLine("  Total pacientes: " + totalPacientes);
            Console.WriteLine("  Especialidad mas demandada:");
            Console.WriteLine("    " + nombreEspecialidades[especialidadMasPacientes]);
            Console.WriteLine("    (" + maxPacientes + " pacientes)");
            Console.WriteLine("============================================\n");
        }
    }
}