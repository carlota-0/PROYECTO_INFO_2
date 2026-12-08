using System;
using System.Collections.Generic;
using System.IO;

namespace FlightLib
{
    // Guarda los cambios de velocidad de los vuelos y los escribe en un fichero de texto
    public class CambiosVelocidad
    {
        private List<string> ids = new List<string>();
        private List<string> companias = new List<string>();
        private List<double> antiguas = new List<double>();
        private List<double> nuevas = new List<double>();

        // Apunta el cambio de velocidad de un vuelo
        public void Anadir(string id, string compania, double antigua, double nueva)
        {
            ids.Add(id);
            companias.Add(compania);
            antiguas.Add(antigua);
            nuevas.Add(nueva);
        }

        // Devuelve cuántos cambios hay apuntados
        public int GetCount()
        {
            return ids.Count;
        }

        // Añade al final del fichero cada cambio con el teléfono y email de la compañía del vuelo
        // (si el fichero no existe, lo crea; si existe, conserva lo que ya tenía)
        public void GuardarEnArchivo(string rutaArchivo)
        {
            GestionCompanias gc = new GestionCompanias();
            bool bdAbierta = false;
            try
            {
                bdAbierta = gc.Iniciar();
            }
            catch
            {
                bdAbierta = false;
            }

            StreamWriter w = new StreamWriter(rutaArchivo, true); // true = añade al final sin borrar lo anterior
            try
            {
                w.WriteLine("CAMBIOS DE VELOCIDAD - " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                w.WriteLine("========================================");

                for (int i = 0; i < ids.Count; i++)
                {
                    string telefono = "Compañía no registrada";
                    string email = "Compañía no registrada";

                    if (bdAbierta)
                    {
                        Compania c = gc.Buscar(companias[i]);
                        if (c != null)
                        {
                            telefono = c.GetTelefono();
                            email = c.GetEmail();
                        }
                    }

                    w.WriteLine("Vuelo: " + ids[i]);
                    w.WriteLine("Compañía: " + companias[i]);
                    w.WriteLine("Teléfono: " + telefono);
                    w.WriteLine("Email: " + email);
                    w.WriteLine("Velocidad anterior: " + antiguas[i].ToString("F2"));
                    w.WriteLine("Velocidad nueva: " + nuevas[i].ToString("F2"));
                    w.WriteLine("----------------------------------------");
                }
                w.WriteLine("");
            }
            finally
            {
                w.Close();
                gc.Cerrar();
            }
        }
    }
}