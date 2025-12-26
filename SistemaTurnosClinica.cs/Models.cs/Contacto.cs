namespace Semana04.SistemaTurnosClinica.Models
{
    /// <summary>
    /// Record inmutable que representa información de contacto
    /// Comparación por valor automática
    /// </summary>
    public record Contacto(string Telefono, string Email, string Direccion)
    {
        /// <summary>
        /// Método para mostrar información de contacto formateada
        /// </summary>
        public void MostrarContacto()
        {
            System.Console.WriteLine($"Teléfono: {Telefono}");
            System.Console.WriteLine($"Email: {Email}");
            System.Console.WriteLine($"Dirección: {Direccion}");
        }

        /// <summary>
        /// Valida que el teléfono tenga al menos 7 dígitos
        /// </summary>
        public bool TelefonoValido()
        {
            return !string.IsNullOrWhiteSpace(Telefono) && Telefono.Length >= 7;
        }
    }
}