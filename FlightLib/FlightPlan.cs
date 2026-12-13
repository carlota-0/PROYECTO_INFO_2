using System;
using System.Collections.Generic;

namespace FlightLib
{
    public class FlightPlan
    {
        //ATRIBUTOS
        private string id;
        private string company;
        private Position initialPosition;
        private Position currentPosition;
        private Position finalPosition;
        private double velocidad;
        private double velocidadInicial;
        private string cambioTrayectoria = "";
        private Stack<string> historialTrayectorias = new Stack<string>();
        private Stack<Position> historialPosiciones;
        private Stack<Position> historialDestinos;
        private bool sectorPreparado = false;
        private Position destinoOriginal;

        //CONSTRUCTORES
        public FlightPlan(string id, string company, double cpx, double cpy, double fpx, double fpy, double velocidad)
        {
            this.id = id;
            this.company = company;
            this.initialPosition = new Position(cpx, cpy);
            this.currentPosition = new Position(cpx, cpy);
            this.finalPosition = new Position(fpx, fpy);
            this.destinoOriginal = new Position(fpx, fpy);
            this.velocidad = velocidad;
            this.historialPosiciones = new Stack<Position>();
            this.historialDestinos = new Stack<Position>();
            this.velocidadInicial = velocidad;
        }

        //GETTERS Y SETTERS
        public string GetId()
        { return id; }
        public void SetId(string id)
        { this.id = id; }
        public string GetCompany()
        { return company; }
        public void SetCompany(string company)
        { this.company = company; }
        public Position GetCurrentPosition()
        { return currentPosition; }
        public Position GetFinalPosition()
        { return finalPosition; }
        public Position GetInitialPosition()
        { return initialPosition; }
        public double GetVelocidad()
        { return velocidad; }
        public void SetVelocidad(double velocidad)
        { this.velocidad = velocidad; }

        public double GetVelocidadInicial()
        {
            return velocidadInicial;
        }

        public string GetCambioTrayectoria()
        {
            return cambioTrayectoria;
        }

        private void GuardarEstadoAnterior()
        {
            historialPosiciones.Push(
                new Position(currentPosition.GetX(), currentPosition.GetY()));
            historialDestinos.Push(
                new Position(finalPosition.GetX(), finalPosition.GetY()));
            historialTrayectorias.Push(cambioTrayectoria);
        }

        // Devuelve las posiciones anteriores del avión
        public Position[] GetHistorialPosiciones()
        {
            return historialPosiciones.ToArray();
        }


        //Prolonga la trayectoria del avión hasta el borde del sector
        // Coloca el avión en el borde de entrada del espacio aéreo
        public void PrepararSector(double anchoSector, double altoSector)
        {
            if (sectorPreparado == true)
                return;

            double x0 = initialPosition.GetX();
            double y0 = initialPosition.GetY();

            // Calculamos el vector en sentido contrario al vuelo
            double dx = x0 - finalPosition.GetX();
            double dy = y0 - finalPosition.GetY();

            double t = double.MaxValue;

            if (dx > 0)
            {
                t = Math.Min(t, (anchoSector - x0) / dx);
            }
            else if (dx < 0)
            {
                t = Math.Min(t, (0 - x0) / dx);
            }

            if (dy > 0)
            {
                t = Math.Min(t, (altoSector - y0) / dy);
            }
            else if (dy < 0)
            {
                t = Math.Min(t, (0 - y0) / dy);
            }

            if (t == double.MaxValue || t < 0)
                return;

            // Calculamos la nueva posición inicial
            initialPosition = new Position(x0 + t * dx, y0 + t * dy);

            currentPosition = new Position(
                initialPosition.GetX(),
                initialPosition.GetY());

            // Prolongamos la trayectoria hasta el borde de salida
            ExtenderHastaBordeSector(anchoSector, altoSector);

            destinoOriginal = finalPosition;
            sectorPreparado = true;
        }
        public void ExtenderHastaBordeSector(double anchoSector, double altoSector)
        {
            double x0 = currentPosition.GetX();
            double y0 = currentPosition.GetY();
            double dx = finalPosition.GetX() - x0;
            double dy = finalPosition.GetY() - y0;

            // t = cuántas veces hay que repetir el vector (dx, dy) para llegar al borde
            double t = double.MaxValue;

            if (dx > 0)
            {
                t = Math.Min(t, (anchoSector - x0) / dx);
            }
            else if (dx < 0)
            {
                t = Math.Min(t, (0 - x0) / dx);
            }

            if (dy > 0)
            {
                t = Math.Min(t, (altoSector - y0) / dy);
            }
            else if (dy < 0)
            {
                t = Math.Min(t, (0 - y0) / dy);
            }

            // Si no hay dirección o el vuelo ya está fuera del sector, no cambiamos nada
            if (t == double.MaxValue || t < 0)
                return;

            finalPosition = new Position(x0 + t * dx, y0 + t * dy);
        }

        //MOVIMIENTO 
        //----------

        // Mueve el avión según el tiempo introducido (tiempo de ciclo)
        public void Mover(double tiempo)
        {
            //Calculamos las razones trigonométricas
            double hipotenusa = Math.Sqrt((finalPosition.GetX() - currentPosition.GetX()) * (finalPosition.GetX() - currentPosition.GetX()) + (finalPosition.GetY() - currentPosition.GetY()) * (finalPosition.GetY() - currentPosition.GetY()));
            GuardarEstadoAnterior();


            if (hipotenusa == 0)
                return;

            //Calculamos la distancia recorrida en el tiempo dado
            double distancia = tiempo * this.velocidad / 60;

            double coseno = (finalPosition.GetX() - currentPosition.GetX()) / hipotenusa;
            double seno = (finalPosition.GetY() - currentPosition.GetY()) / hipotenusa;

            //Caculamos la nueva posición del vuelo
            double x = currentPosition.GetX() + distancia * coseno;
            double y = currentPosition.GetY() + distancia * seno;

            //Modificar Mover para que no se pase del destino
            Position nextPosition = new Position(x, y);
            if (currentPosition.Distancia(nextPosition) < hipotenusa)
                currentPosition = nextPosition;
            else
                currentPosition = finalPosition;
        }

        //Recupera la posición anterior del avión
        public bool DeshacerPaso()
        {
            if (historialPosiciones.Count > 0)
            {
                currentPosition = historialPosiciones.Pop();
                if (historialDestinos.Count > 0)
                {
                    finalPosition = historialDestinos.Pop();
                }
                cambioTrayectoria = historialTrayectorias.Pop();
                return true;
            }
            return false;
        }

        // Comprueba que el avión ha llegado a su destino; si ha legado devuelve true
        public bool EstaDestino()
        {
            return (currentPosition.GetX() == finalPosition.GetX() &&
                    currentPosition.GetY() == finalPosition.GetY());
        }

        //Reinicia el vuelo a su posición inicial y vacia el historial de posiciones
        public void Restart()
        {
            this.currentPosition = new Position(initialPosition.GetX(), initialPosition.GetY());
            this.finalPosition = destinoOriginal; // Recupera el destino original

            this.historialPosiciones.Clear(); //vacia su historial de movimientos
            this.historialDestinos.Clear();
            cambioTrayectoria = "";
            historialTrayectorias.Clear();
        }


        // CAMBIO DE RUMBO Y WAYPOINTS
        //-----------------------------

        // Cambia la dirección del avión hacia un rumbo absoluto en grados
        // (0° = derecha/este, 90° = abajo/sur en coordenadas del panel).
        // Proyecta un nuevo punto objetivo lejano para que Mover(...) avance en esa dirección.
        public void CambiarRumboGrados(double rumboGrados, double longitudTrayecto = 2000.0)
        {
            double rad = rumboGrados * Math.PI / 180.0;
            double nuevoX = currentPosition.GetX() + longitudTrayecto * Math.Cos(rad);
            double nuevoY = currentPosition.GetY() + longitudTrayecto * Math.Sin(rad);
            GuardarEstadoAnterior();
            this.finalPosition = new Position(nuevoX, nuevoY);
            cambioTrayectoria = "Rumbo absoluto de " + rumboGrados + "°";
        }

        // Gira el rumbo actual del avión un número de grados relativos
        // (positivo o negativo) respecto a su trayectoria actual hacia finalPosition.
        public void GirarGradosRelativos(double deltaGrados, double longitudTrayecto = 2000.0)
        {
            double dx = finalPosition.GetX() - currentPosition.GetX();
            double dy = finalPosition.GetY() - currentPosition.GetY();
            double anguloActualRad = Math.Atan2(dy, dx);
            double nuevoAnguloRad = anguloActualRad + (deltaGrados * Math.PI / 180.0);

            double nuevoX = currentPosition.GetX() + longitudTrayecto * Math.Cos(nuevoAnguloRad);
            double nuevoY = currentPosition.GetY() + longitudTrayecto * Math.Sin(nuevoAnguloRad);
            GuardarEstadoAnterior();
            this.finalPosition = new Position(nuevoX, nuevoY);
            cambioTrayectoria = "Giro relativo de " + deltaGrados + "°";
        }

        // Fija las coordenadas de un Waypoint como nuevo punto objetivo hacia el que avanzará el avión.
        public void DirigirAWaypoint(Waypoint wp)
        {
            if (wp == null || this.currentPosition == null)
                return;

            double curX = this.currentPosition.GetX();
            double curY = this.currentPosition.GetY();

            double dx = wp.GetX() - curX;
            double dy = wp.GetY() - curY;
            double longitud = Math.Sqrt(dx * dx + dy * dy);

            if (longitud <= 0.0001)
                return;

            // Vector unitario hacia el waypoint
            double dirX = dx / longitud;
            double dirY = dy / longitud;

            // Proyectamos lejos en esa dirección para que no se pare en el waypoint y siga hasta el borde
            double distanciaBorde = 2000.0;
            double finX = curX + dirX * distanciaBorde;
            double finY = curY + dirY * distanciaBorde;
            GuardarEstadoAnterior();
            this.finalPosition = new Position(finX, finY);
            cambioTrayectoria = "Hacia waypoint " + wp.GetNombre() +
                    " (" + wp.GetX() + ", " + wp.GetY() + ")";
        }

        //CÁLCULO DISTANCIA Y DETECCIÓN CONFLICTOS
        //-----------------------------------------

        // Devuelve la distancia con otro plan de vuelo pasado por parámetro
        public double Distancia(FlightPlan b)
        {
            return this.currentPosition.Distancia(b.GetCurrentPosition());
        }

        // Comprueba si AHORA MISMO hay pérdida de separación entre este vuelo y el vuelo b
        // (usa las posiciones actuales; no predice el futuro, de eso se encarga HabraConflicto).
        // Cada avión tiene a su alrededor un círculo de radio distanciaSeguridad. Hay conflicto cuando
        // los dos círculos se tocan o se solapan, es decir, cuando la distancia entre los dos aviones
        // es menor que 2 * distanciaSeguridad.
        // Parámetros: b (el otro vuelo), distanciaSeguridad (radio del círculo de cada avión).
        // Devuelve: true si hay conflicto ahora mismo, false si no.
        public bool Conflicto(FlightPlan b, double distanciaSeguridad)
        {
            return (this.Distancia(b) < distanciaSeguridad * 2);
        }


        // Predice si en algún momento futuro habrá conflicto entre este vuelo y el vuelo b,
        // suponiendo que los dos mantienen su velocidad y su dirección hacia su destino.
        // Método: se calcula la posición y la velocidad de b RELATIVAS a este vuelo. Con ellas, la distancia
        // entre los dos aviones es una función del tiempo; se iguala su derivada a cero para obtener el
        // instante t_min de máximo acercamiento, y se comprueba si en ese instante la distancia es
        // menor que la separación requerida (2 * distanciaSeguridad).
        // Parámetros: b (el otro vuelo), distanciaSeguridad (radio del círculo de cada avión).
        // Devuelve: true si hay conflicto ahora o lo habrá en el futuro, false si no.
        public bool HabraConflicto(FlightPlan b, double distanciaSeguridad)
        {
            // Si uno de los aviones ha salido del sector, no hay conflicto
            if (this.EstaDestino() || b.EstaDestino())
            {
                return false;
            }
            // Si ya hay pérdida de separación ahora mismo, no hace falta predecir nada
            if (this.Conflicto(b, distanciaSeguridad))
                return true;

            // Velocidad de este vuelo (A) separada en sus componentes X e Y:
            // vector unitario hacia su destino (dxA/hipA, dyA/hipA) multiplicado por su velocidad.
            // Se divide entre 60 igual que en el método Mover, para usar la misma unidad de tiempo.
            double dxA = finalPosition.GetX() - currentPosition.GetX();
            double dyA = finalPosition.GetY() - currentPosition.GetY();
            double hipA = Math.Sqrt(dxA * dxA + dyA * dyA);

            // Si el vuelo ya está en su destino (hipA = 0) no se mueve, así que su velocidad es 0
            double vxA = 0;
            double vyA = 0;
            if (hipA > 0)
            {
                vxA = (dxA / hipA) * (velocidad / 60.0);
                vyA = (dyA / hipA) * (velocidad / 60.0);
            }

            // Lo mismo para el otro vuelo (B)
            double dxB = b.GetFinalPosition().GetX() - b.GetCurrentPosition().GetX();
            double dyB = b.GetFinalPosition().GetY() - b.GetCurrentPosition().GetY();
            double hipB = Math.Sqrt(dxB * dxB + dyB * dyB);

            double vxB = 0;
            double vyB = 0;
            if (hipB > 0)
            {
                vxB = (dxB / hipB) * (b.GetVelocidad() / 60.0);
                vyB = (dyB / hipB) * (b.GetVelocidad() / 60.0);
            }

            // Posición relativa de A respecto a B (dX0, dY0) y velocidad relativa de A respecto a B (dVx, dVy).
            // Si los dos mantienen su velocidad, la posición relativa en el instante t es (dX0 + dVx*t, dY0 + dVy*t)
            double dX0 = currentPosition.GetX() - b.GetCurrentPosition().GetX();
            double dY0 = currentPosition.GetY() - b.GetCurrentPosition().GetY();
            double dVx = vxA - vxB;
            double dVy = vyA - vyB;

            // La distancia entre los dos vuelos depende del tiempo t. Su valor mínimo (el momento de máximo
            // acercamiento) se obtiene igualando la derivada de la distancia a cero:
            // Derivada de la distancia igualada a cero (para buscar el tiempo mínimo)
            // Fórmula: t_min = -(dX0*dVx + dY0*dVy) / (dVx^2 + dVy^2)
            double denom = (dVx * dVx) + (dVy * dVy);

            // Si el denominador es 0, van a la misma velocidad y dirección (nunca se cruzan)
            if (denom == 0) return false;

            double t_min = -(dX0 * dVx + dY0 * dVy) / denom;

            // Si el tiempo es negativo, el punto de máximo acercamiento ocurrió en el pasado
            if (t_min < 0) return false;

            //Calculamos la distancia mínima que habrá en ese instante t_min
            double distX_min = dX0 + dVx * t_min;
            double distY_min = dY0 + dVy * t_min;

            // Calculamos la distancia al cuadrado para ahorrar un Math.Sqrt()
            double distanciaMinimaAlCuadrado = (distX_min * distX_min) + (distY_min * distY_min);

            //Separación total requerida:
            double separacionRequerida = distanciaSeguridad * 2;
            return distanciaMinimaAlCuadrado < (separacionRequerida * separacionRequerida);
        }


        // Devuelve el punto donde se producirá el conflicto entre este vuelo y el vuelo b:
        // el punto medio entre los dos aviones en el instante de máximo acercamiento.
        // Devuelve null si no habrá conflicto.
        public Position PuntoConflicto(FlightPlan b, double distanciaSeguridad)
        {
            // Si uno de los aviones ha salido del sector, no hay punto de conflicto
            if (this.EstaDestino() || b.EstaDestino())
            {
                return null;
            }
            // Velocidad de A (igual que en HabraConflicto)
            double dxA = finalPosition.GetX() - currentPosition.GetX();
            double dyA = finalPosition.GetY() - currentPosition.GetY();
            double hipA = Math.Sqrt(dxA * dxA + dyA * dyA);
            double vxA = 0;
            double vyA = 0;
            if (hipA > 0)
            {
                vxA = (dxA / hipA) * (velocidad / 60.0);
                vyA = (dyA / hipA) * (velocidad / 60.0);
            }

            // Velocidad de B
            double dxB = b.GetFinalPosition().GetX() - b.GetCurrentPosition().GetX();
            double dyB = b.GetFinalPosition().GetY() - b.GetCurrentPosition().GetY();
            double hipB = Math.Sqrt(dxB * dxB + dyB * dyB);
            double vxB = 0;
            double vyB = 0;
            if (hipB > 0)
            {
                vxB = (dxB / hipB) * (b.GetVelocidad() / 60.0);
                vyB = (dyB / hipB) * (b.GetVelocidad() / 60.0);
            }

            // Posición y velocidad relativas de A respecto a B
            double dX0 = currentPosition.GetX() - b.GetCurrentPosition().GetX();
            double dY0 = currentPosition.GetY() - b.GetCurrentPosition().GetY();
            double dVx = vxA - vxB;
            double dVy = vyA - vyB;
            double denom = (dVx * dVx) + (dVy * dVy);

            // Instante de máximo acercamiento (si ya pasó, o no se acercan, nos quedamos con "ahora", t = 0)
            double t = 0;
            if (denom > 0)
            {
                t = -(dX0 * dVx + dY0 * dVy) / denom;
                if (t < 0)
                {
                    t = 0;
                }
            }

            // Posición de cada avión en ese instante
            double ax = currentPosition.GetX() + vxA * t;
            double ay = currentPosition.GetY() + vyA * t;
            double bx = b.GetCurrentPosition().GetX() + vxB * t;
            double by = b.GetCurrentPosition().GetY() + vyB * t;

            // Si en ese instante están a menos de 2 * distanciaSeguridad, hay conflicto
            double distancia = Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
            if (distancia >= distanciaSeguridad * 2)
            {
                return null;
            }

            // La cruz se pone en el punto medio entre los dos aviones
            return new Position((ax + bx) / 2, (ay + by) / 2);
        }


        //RESOLUCIÓN DE CONFLICTOS
        //------------------------

        // Busca una velocidad nueva para el vuelo b con la que ya no haya conflicto con este vuelo.
        // Primero prueba a BAJAR la velocidad (95 %, 90 %, ... hasta el 10 % de la original) y, si ninguna
        // sirve, prueba a SUBIRLA (105 %, 110 %, ... hasta el 200 %). Se devuelve la primera que funciona,
        // de modo que se cambia la velocidad lo mínimo posible.
        // Este método solo PROPONE: al terminar, b siempre vuelve a tener su velocidad original.
        // Parámetros: b (vuelo cuya velocidad se quiere cambiar), distanciaSeguridad.
        // Devuelve: la velocidad propuesta, o -1 si ninguna de las probadas evita el conflicto.
        public double ObtenerVelocidadPropuesta(FlightPlan b, double distanciaSeguridad)
        {
            // Guardamos la velocidad original de b, porque la vamos a modificar temporalmente para probar
            double velocidadOriginal = b.GetVelocidad();
            int porcentaje = 95;

            // Probar a bajar velocidad: para cada porcentaje se cambia la velocidad de b y se comprueba
            // si con ella ya no habría conflicto (en ese caso se restaura la original y se devuelve la propuesta)
            while (porcentaje >= 10)
            {
                b.SetVelocidad(velocidadOriginal * porcentaje / 100.0);
                if (this.HabraConflicto(b, distanciaSeguridad) == false)
                {
                    b.SetVelocidad(velocidadOriginal);
                    return velocidadOriginal * porcentaje / 100.0;
                }
                porcentaje = porcentaje - 5;
            }

            // Probar a subir velocidad (solo si bajarla no ha servido), con el mismo procedimiento
            porcentaje = 105;
            while (porcentaje <= 200)
            {
                b.SetVelocidad(velocidadOriginal * porcentaje / 100.0);
                if (this.HabraConflicto(b, distanciaSeguridad) == false)
                {
                    b.SetVelocidad(velocidadOriginal);
                    return velocidadOriginal * porcentaje / 100.0;
                }
                porcentaje = porcentaje + 5;
            }

            b.SetVelocidad(velocidadOriginal);
            return -1;
        }
        // Modifica la velocidad del vuelo b para resolver un futuro conflicto con este vuelo.
        // Usa ObtenerVelocidadPropuesta para buscar la velocidad y, si existe, la APLICA de verdad a b.
        // Parámetros: b (vuelo cuya velocidad se cambia), distanciaSeguridad.
        // Devuelve: true si se ha cambiado la velocidad de b, false si no había solución (b no cambia).
        public bool ResolverConflicto(FlightPlan b, double distanciaSeguridad)
        {
            double vPropuesta = ObtenerVelocidadPropuesta(b, distanciaSeguridad);
            // ObtenerVelocidadPropuesta devuelve -1 si no hay solución; si es mayor que 0, la aplicamos
            if (vPropuesta > 0)
            {
                b.SetVelocidad(vPropuesta);
                return true;
            }
            return false;
        }
    }
}