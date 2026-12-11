using System;
using System.Collections.Generic;
using System.IO;

namespace FlightLib
{
    public class FlightPlanList
    {
        private List<FlightPlan> lista = new List<FlightPlan>();

        // Añade un plan de vuelo a la lista y devuelve el índice asignado
        public int AddFlightPlan(FlightPlan p)
        {
            lista.Add(p);
            return lista.Count - 1;
        }

        // Devuelve el número total de vuelos almacenados en la lista
        public int GetCount()
        {
            return lista.Count;
        }

        //Devuelve el plan de vuelo ubicado en el índice indicado
        public FlightPlan GetFlightPlan(int i)
        {
            if (i < 0 || i >= lista.Count)
            {
                return null;
            }
            else
            {
                return lista[i];
            }
        }

        //GESTIÓN DE ARCHIVOS
        //-------------------

        // Lee los planes de vuelo desde un archivo de texto (parámetro: ruta del archivo)
        public void CargarDesdeArchivo(string rutaArchivo)
        {
            if (!File.Exists(rutaArchivo))
            {
                throw new FileNotFoundException("No se encuentra el archivo especificado.");
            }

            List<FlightPlan> nuevaLista = new List<FlightPlan>();
            StreamReader r = new StreamReader(rutaArchivo);
            string linea = r.ReadLine();

            try
            {
                while (linea != null)
                {
                    if (linea.StartsWith("//") || linea.Trim() == "")
                    {
                        linea = r.ReadLine();
                        continue;
                    }

                    string[] trozos = linea.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    if (trozos.Length != 7)
                    {
                        throw new FormatException("Cada línea debe contener 7 campos: ID Compañía X0 Y0 Xf Yf Velocidad.");
                    }

                    string id = trozos[0];
                    string company = trozos[1];
                    double ix = Convert.ToDouble(trozos[2]);
                    double iy = Convert.ToDouble(trozos[3]);
                    double fx = Convert.ToDouble(trozos[4]);
                    double fy = Convert.ToDouble(trozos[5]);
                    double vel = Convert.ToDouble(trozos[6]);

                    if (vel <= 0)
                    {
                        throw new FormatException("La velocidad de todos los vuelos debe ser mayor que 0.");
                    }

                    if (ix == fx && iy == fy)
                    {
                        throw new FormatException("La posición inicial y final de un vuelo no pueden ser iguales.");
                    }

                    FlightPlan avion = new FlightPlan(id, company, ix, iy, fx, fy, vel);
                    nuevaLista.Add(avion);
                    linea = r.ReadLine();
                }
            }
            finally
            {
                r.Close();
            }

            this.lista = nuevaLista;
        }

        // Guarda el estado actual de todos los vuelos en un archivo de texto
        public void GuardarEnArchivo(string rutaArchivo)
        {
            StreamWriter w = new StreamWriter(rutaArchivo);
            try
            {
                int i = 0;
                while (i < lista.Count)
                {
                    FlightPlan p = lista[i];
                    // Se guarda CurrentPosition como posición de partida para poder reanudar después
                    string linea = p.GetId() + " " +
                                   p.GetCompany() + " " +
                                   p.GetCurrentPosition().GetX() + " " +
                                   p.GetCurrentPosition().GetY() + " " +
                                   p.GetFinalPosition().GetX() + " " +
                                   p.GetFinalPosition().GetY() + " " +
                                   p.GetVelocidad();
                    w.WriteLine(linea);
                    i++;
                }
            }
            finally
            {
                w.Close();
            }
        }

        //CONTROL SIMULACIÓN
        //------------------

        public void Mover(double tiempo)
        {
            for (int i = 0; i < lista.Count; i++)
            {
                lista[i].Mover(tiempo);
            }
        }

        // Deshace el último paso de todos los vuelos de la lista; devuelve true si había pasos para deshacer
        public bool DeshacerPaso()
        {
            bool deshecho = false;
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].DeshacerPaso())
                {
                    deshecho = true;
                }
            }
            return deshecho;
        }

        // Reinicia todos los vuelos de la lista a su posición inicial
        public void Restart()
        {
            for (int i = 0; i < lista.Count; i++)
            {
                lista[i].Restart();
            }
        }

        //DETECCIÓN CONFLICTOS Y PROPUESTA
        //--------------------------------

        // Detecta todas las parejas de vuelos de la lista que tendrán conflicto (ahora o en el futuro).
        // Recorre cada pareja una sola vez y usa FlightPlan.HabraConflicto para decidir.
        // Parámetros: distanciaSeguridad (radio del círculo de seguridad de cada avión).
        // Devuelve: lista de textos con el formato "ID1 y ID2", uno por pareja en conflicto (vacía si no hay).
        public List<string> DetectarConflictos(double distanciaSeguridad)
        {
            List<string> conflictos = new List<string>();

            for (int i = 0; i < lista.Count; i++)
            {
                // j empieza en i + 1 para no repetir parejas (A-B y B-A) ni comparar un vuelo consigo mismo
                for (int j = i + 1; j < lista.Count; j++)
                {
                    // Si esta pareja tendrá conflicto, guardamos los identificadores de los dos vuelos
                    if (lista[i].HabraConflicto(lista[j], distanciaSeguridad))
                    {
                        conflictos.Add(lista[i].GetId() + " y " + lista[j].GetId());
                    }
                }
            }

            return conflictos;
        }

        // Devuelve el punto de conflicto de cada pareja de vuelos que tendrá conflicto.
        // En 'parejas' devuelve, en el mismo orden, el texto "ID1 y ID2" de cada pareja.
        public List<Position> PuntosConflicto(double distanciaSeguridad, out List<string> parejas)
        {
            List<Position> puntos = new List<Position>();
            parejas = new List<string>();

            for (int i = 0; i < lista.Count; i++)
            {
                for (int j = i + 1; j < lista.Count; j++)
                {
                    Position p = lista[i].PuntoConflicto(lista[j], distanciaSeguridad);
                    if (p != null)
                    {
                        puntos.Add(p);
                        parejas.Add(lista[i].GetId() + " y " + lista[j].GetId());
                    }
                }
            }

            return puntos;
        }
        // Comprueba si el vuelo situado en la posición indicada entra en conflicto futuro con algún otro vuelo de la lista.
        // Se compara con todos los demás vuelos (k distinto de indice) y se para en cuanto se encuentra uno.
        // Parámetros: indice (posición del vuelo en la lista), distanciaSeguridad. Devuelve: true si hay conflicto.
        private bool TieneConflictoConAlguno(int indice, double distanciaSeguridad)
        {
            FlightPlan vuelo = lista[indice];

            for (int k = 0; k < lista.Count; k++)
            {
                if (k != indice)
                {
                    if (vuelo.HabraConflicto(lista[k], distanciaSeguridad))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // Calcula una velocidad propuesta para cada vuelo con la que se resuelvan los conflictos.
        // Funcionamiento:
        //   1. Se guardan las velocidades originales de todos los vuelos.
        //   2. Se hacen hasta 3 pasadas por la lista. En cada pasada, a cada vuelo que tenga conflicto
        //      se le prueba a bajar su velocidad (95 % ... 10 %) y, si no sirve, a subirla (105 % ... 200 %).
        //      Si alguna velocidad evita el conflicto, el vuelo se queda con ella para que los siguientes
        //      vuelos ya tengan en cuenta ese cambio; si ninguna sirve, recupera su velocidad.
        //   3. Se comprueba si con las velocidades obtenidas todavía quedan conflictos (parámetro resuelto).
        //   4. Se guardan las velocidades propuestas y se devuelve cada vuelo a su velocidad original:
        //      este método solo PROPONE, no cambia las velocidades de los vuelos.
        // Parámetros: distanciaSeguridad; resuelto (salida): true si no queda ningún conflicto con las propuestas.
        // Devuelve: array con la velocidad propuesta de cada vuelo, en el mismo orden que la lista.
        public double[] ProponerVelocidades(double distanciaSeguridad, out bool resuelto)
        {
            int cantidad = lista.Count;

            // 1. Guardamos las velocidades originales para poder restaurarlas al final
            double[] velocidadesOriginales = new double[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                velocidadesOriginales[i] = lista[i].GetVelocidad();
            }

            // 2. Repetimos varias pasadas porque al cambiar la velocidad de un vuelo pueden aparecer
            // o desaparecer conflictos con otros vuelos
            for (int pasada = 0; pasada < 3; pasada++)
            {
                for (int i = 0; i < cantidad; i++)
                {
                    // Solo se modifica la velocidad de los vuelos que tienen conflicto
                    if (TieneConflictoConAlguno(i, distanciaSeguridad))
                    {
                        FlightPlan vuelo = lista[i];
                        double vActual = vuelo.GetVelocidad();
                        bool encontrado = false;

                        // Primero probamos a reducir la velocidad del 95 % al 10 % en pasos del 5 %
                        for (int porcentaje = 95; porcentaje >= 10; porcentaje = porcentaje - 5)
                        {
                            vuelo.SetVelocidad(vActual * porcentaje / 100.0);
                            if (!TieneConflictoConAlguno(i, distanciaSeguridad))
                            {
                                encontrado = true;
                                break;
                            }
                        }

                        // Si igualmente no se evita el conflicto, probamos a aumentarla del 105 % al 200 %
                        if (!encontrado)
                        {
                            for (int porcentaje = 105; porcentaje <= 200; porcentaje = porcentaje + 5)
                            {
                                vuelo.SetVelocidad(vActual * porcentaje / 100.0);
                                if (!TieneConflictoConAlguno(i, distanciaSeguridad))
                                {
                                    encontrado = true;
                                    break;
                                }
                            }
                        }


                        if (!encontrado)
                        {
                            vuelo.SetVelocidad(vActual);
                        }
                    }
                }
            }

            // 3. Comprobamos si con las velocidades propuestas todavía quedan conflictos
            List<string> conflictosRestantes = DetectarConflictos(distanciaSeguridad);

            if (conflictosRestantes.Count == 0)
            {
                resuelto = true;
            }
            else
            {
                resuelto = false;
            }

            // 4. Guardamos las velocidades propuestas y devolvemos cada vuelo a su velocidad original
            double[] velocidadesPropuestas = new double[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                velocidadesPropuestas[i] = lista[i].GetVelocidad();
                lista[i].SetVelocidad(velocidadesOriginales[i]);
            }

            return velocidadesPropuestas;
        }
        // GESTIÓN DE WAYPOINTS (PUNTOS PASIVOS)
        //--------------------------------------

        private List<Waypoint> waypoints = new List<Waypoint>();

        public void AddWaypoint(Waypoint wp)
        {
            if (wp != null)
            {
                waypoints.Add(wp);
            }
        }

        public void AddWaypoint(string nombre, double x, double y)
        {
            waypoints.Add(new Waypoint(nombre, x, y));
        }

        public int GetWaypointsCount()
        {
            return waypoints.Count;
        }

        public Waypoint GetWaypoint(int i)
        {
            if (i < 0 || i >= waypoints.Count)
            {
                return null;
            }
            return waypoints[i];
        }

        public List<Waypoint> GetWaypoints()
        {
            return waypoints;
        }

        public void LimpiarWaypoints()
        {
            waypoints.Clear();
        }
    }

}