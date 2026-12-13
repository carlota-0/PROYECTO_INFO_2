using System;
using System.Collections.Generic;
using System.IO;

namespace FlightLib
{
    public class CambiosVelocidad
    {
        private  List<FlightPlan> vuelos = new List<FlightPlan>();

        public static CambiosVelocidad CrearDesdeVuelos(FlightPlanList lista)
        {
            CambiosVelocidad cambios = new CambiosVelocidad();

            for (int i = 0; i < lista.GetCount(); i++)
            {
                FlightPlan vuelo = lista.GetFlightPlan(i);

                if (vuelo.GetVelocidadInicial() != vuelo.GetVelocidad() ||
                    vuelo.GetCambioTrayectoria() != "")
                {
                    cambios.vuelos.Add(vuelo);
                }
            }

            return cambios;
        }

        public int GetCount()
        {
            return vuelos.Count;
        }

        public void GuardarEnArchivo(string rutaArchivo)
        {
            GestionCompanias gestion = new GestionCompanias();
            bool bdAbierta = false;

            try
            {
                try
                {
                    bdAbierta = gestion.Iniciar();
                }
                catch
                {
                    bdAbierta = false;
                }

                using (StringWriter informe = new StringWriter())
                {
                    informe.WriteLine("CAMBIOS DE VUELO - " +
                                      DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                    informe.WriteLine("========================================");

                    foreach (FlightPlan vuelo in vuelos)
                    {
                        string nombreCompania = vuelo.GetCompany();
                        string telefono = "No disponible";
                        string email = "No disponible";

                        if (bdAbierta)
                        {
                            Compania compania = gestion.Buscar(nombreCompania);

                            if (compania != null)
                            {
                                telefono = compania.GetTelefono();
                                email = compania.GetEmail();
                            }
                        }

                        informe.WriteLine("Vuelo: " + vuelo.GetId());
                        informe.WriteLine("Compañía: " + nombreCompania);
                        informe.WriteLine("Teléfono: " + telefono);
                        informe.WriteLine("Email: " + email);

                        double inicial = vuelo.GetVelocidadInicial();
                        double definitiva = vuelo.GetVelocidad();

                        if (inicial != definitiva)
                        {
                            informe.WriteLine("Velocidad inicial: " +
                                              inicial.ToString("R"));
                            informe.WriteLine("Velocidad definitiva: " +
                                              definitiva.ToString("R"));
                        }

                        string trayectoria = vuelo.GetCambioTrayectoria();

                        if (trayectoria != "")
                        {
                            informe.WriteLine("Trayectoria definitiva: " + trayectoria);
                        }

                        informe.WriteLine("----------------------------------------");
                    }

                    File.WriteAllText(rutaArchivo, informe.ToString());
                }
            }
            finally
            {
                gestion.Cerrar();
            }
        }
    }
}