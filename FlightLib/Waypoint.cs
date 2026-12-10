using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class Waypoint
    {
        private string nombre;
        private Position posicion;

        public Waypoint(string nombre, double x, double y)
        {
            this.nombre = nombre;
            this.posicion = new Position(x, y);
        }

        public string GetNombre()
        {
            return nombre;
        }

        public void SetNombre(string nombre)
        {
            this.nombre = nombre;
        }

        public Position GetPosicion()
        {
            return posicion;
        }

        public double GetX()
        {
            return posicion.GetX();
        }

        public double GetY()
        {
            return posicion.GetY();
        }

        public void SetPosicion(double x, double y)
        {
            this.posicion = new Position(x, y);
        }
    }
}
