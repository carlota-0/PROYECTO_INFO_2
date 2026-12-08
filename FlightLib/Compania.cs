using System;

namespace FlightLib
{
    public class Compania
    {
        private string nombre;
        private string telefono;
        private string email;

        public Compania(string nombre, string telefono, string email)
        {
            this.nombre = nombre;
            this.telefono = telefono;
            this.email = email;
        }

        public string GetNombre()
        { return nombre; }
        public string GetTelefono()
        { return telefono; }
        public string GetEmail()
        { return email; }
    }
}