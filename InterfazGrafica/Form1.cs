using FlightLib;
using System.Numerics;
using System.IO;

namespace InterfazGrafica
{
    public partial class Form1 : Form
    {
        private FlightPlanList listaVuelos = new FlightPlanList();
        private double distanciaSeguridad = 0;
        private double tiempoCiclo = 0;

        private int espacioAereoSeleccionado = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FormLoading splash = new FormLoading();
            splash.ShowDialog();

            ActualizarDashboard();
        }
        // Actualiza los textos de las tres tarjetas informativas de la pantalla principal
        private void ActualizarDashboard()
        {
            this.lblValorVuelos.Text = this.listaVuelos.GetCount().ToString();

            if (this.distanciaSeguridad > 0)
            {
                this.lblValorDistancia.Text = this.distanciaSeguridad.ToString("F1") + " u";
            }
            else
            {
                this.lblValorDistancia.Text = "Sin definir";
            }

            if (this.tiempoCiclo > 0)
            {
                this.lblValorCiclo.Text = this.tiempoCiclo.ToString("F1") + " s";
            }
            else
            {
                this.lblValorCiclo.Text = "Sin definir";
            }
        }

        private void menuCompanias_Click(object sender, EventArgs e)
        {
            FormCompanias f = new FormCompanias();
            f.ShowDialog();
        }

        //Abre el formulario para introducir dos planes de vuelo manualmente y los añade a la lista
        private void menuPlanesVuelo_Click(object sender, EventArgs e)
        {
            // Creamos el formulario de planes de vuelo
            FormPlanesVuelo f = new FormPlanesVuelo();

            // Lo abrimos y esperamos que se cierre
            DialogResult resultado = f.ShowDialog();

            // Si ha dado Aceptar, recogemos los dos planes
            if (resultado == DialogResult.OK)
            {
                FlightPlan p1 = f.GetPlan1();
                FlightPlan p2 = f.GetPlan2();
                if (p1 != null)
                {
                    listaVuelos.AddFlightPlan(p1);
                }
                if (p2 != null)
                {
                    listaVuelos.AddFlightPlan(p2);
                }

                ActualizarDashboard();
                new FormAviso("Planes de vuelo", "Planes de vuelo guardados correctamente.").ShowDialog();


            }

        }

        //
        private void cargarPlanesDeVueloDesdeArchivoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos de texto (*.txt)|*.txt";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    listaVuelos.CargarDesdeArchivo(ofd.FileName);
                    ActualizarDashboard();
                    new FormAviso("Carga de vuelos", "¡Vuelos cargados correctamente!").ShowDialog();
                }
                catch (FormatException ex)
                {
                    new FormAviso("Error de formato", "Error de formato en el fichero: " + ex.Message).ShowDialog();
                }
                catch (FileNotFoundException)
                {
                    new FormAviso("Fichero no encontrado", "Error: No se ha encontrado el fichero.").ShowDialog();
                }
                catch (Exception ex)
                {
                    new FormAviso("Error de carga", "Error al cargar el fichero: " + ex.Message).ShowDialog();
                }
            }
        }

        //Abre el form de parámetros
        private void menuParametros_Click(object sender, EventArgs e)
        {
            FormParametros p = new FormParametros();
            DialogResult resultado = p.ShowDialog();
            if (resultado == DialogResult.OK)
            {
                this.distanciaSeguridad = p.GetDistanciaSeguridad();
                this.tiempoCiclo = p.GetTiempoCiclo();
                ActualizarDashboard();
                new FormAviso("Parámetros", "Parámetros guardados correctamente:\nDistancia de seguridad: " + this.distanciaSeguridad + "\nTiempo de ciclo: " + this.tiempoCiclo).ShowDialog();
            }
        }

        //Comprueba que haya vuelos cargados y abre el formulario de simulación
        private void menuSimulacion_Click(object sender, EventArgs e)
        {
            if (this.listaVuelos.GetFlightPlan(0) == null)
            {
                new FormAviso("Faltan vuelos", "Por favor, introduce o carga primero los planes de vuelo.").ShowDialog();
                return;
            }
            if (this.distanciaSeguridad <= 0 || this.tiempoCiclo <= 0)
            {
                new FormAviso("Faltan parámetros", "Por favor, introduce primero los parámetros de la simulación.").ShowDialog();
                return;
            }
            FormSimulacion formSim = new FormSimulacion(listaVuelos, this.distanciaSeguridad, this.tiempoCiclo);
            formSim.EspacioAereoInicial = espacioAereoSeleccionado;
            formSim.ShowDialog();
            ActualizarDashboard();
        }

        private void menuOpciones_Click(object sender, EventArgs e)
        {
        }


        private void espacioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.espacioAereoSeleccionado = 0;
            new FormAviso("Espacio aéreo", "Espacio aéreo seleccionado correctamente.").ShowDialog();
        }

        private void espacio2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.espacioAereoSeleccionado = 1;
            new FormAviso("Espacio aéreo", "Espacio aéreo seleccionado correctamente.").ShowDialog();
        }

        private void espacio3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.espacioAereoSeleccionado = 2;
            new FormAviso("Espacio aéreo", "Espacio aéreo seleccionado correctamente.").ShowDialog();


        }


        private void btnAuditoria_Click(object sender, EventArgs e)
        {
            int total = this.listaVuelos.GetCount();
            if (total == 0)
            {
                new FormAviso("Faltan vuelos", "Por favor, introduce o carga primero los planes de vuelo.").ShowDialog();
                return;
            }

            if (this.distanciaSeguridad <= 0 || this.tiempoCiclo <= 0)
            {
                new FormAviso("Faltan parámetros", "Por favor, introduce primero los parámetros de la simulación.").ShowDialog();
                return;
            }

            double distTotalFlota = 0;
            int conflictosIniciales = 0;

            int i = 0;
            while (i < total)
            {
                FlightPlan p1 = this.listaVuelos.GetFlightPlan(i);
                double dx = p1.GetFinalPosition().GetX() - p1.GetCurrentPosition().GetX();
                double dy = p1.GetFinalPosition().GetY() - p1.GetCurrentPosition().GetY();
                distTotalFlota = distTotalFlota + Math.Sqrt(dx * dx + dy * dy);

                int j = i + 1;
                while (j < total)
                {
                    FlightPlan p2 = this.listaVuelos.GetFlightPlan(j);
                    if (!p1.EstaDestino() && !p2.EstaDestino() && p1.Conflicto(p2, this.distanciaSeguridad))
                    {
                        conflictosIniciales++;
                    }
                    j++;
                }
                i++;
            }

            string estado = "ÓPTIMO: Separación inicial segura en toda la flota.";
            if (conflictosIniciales > 0)
            {
                estado = "ALERTA: " + conflictosIniciales + " conflicto(s) inmediato(s) detectado(s).";
            }

            string informe = "Vuelos analizados: " + total + "\n" +
                             "Distancia total de rutas: " + distTotalFlota.ToString("F1") + " u\n" +
                             "Distancia mínima exigida: " + this.distanciaSeguridad.ToString("F1") + " u\n" +
                             "Tiempo de ciclo fijado: " + this.tiempoCiclo.ToString("F1") + " s\n\n" +
                             estado;

            new FormAviso("Informe Pre-Vuelo", informe).ShowDialog();
        }

        private void btnAnalisis_Click(object sender, EventArgs e)
        {
            int total = this.listaVuelos.GetCount();
            if (total == 0)
            {
                new FormAviso("Faltan vuelos", "Por favor, introduce o carga primero los planes de vuelo.").ShowDialog();
                return;
            }

            int sectorNW = 0;
            int sectorNE = 0;
            int sectorSW = 0;
            int sectorSE = 0;
            int activos = 0;

            double centroX = 250.0;
            double centroY = 200.0;

            int i = 0;
            while (i < total)
            {
                FlightPlan p = this.listaVuelos.GetFlightPlan(i);
                if (p != null && !p.EstaDestino())
                {
                    activos++;
                    double x = p.GetCurrentPosition().GetX();
                    double y = p.GetCurrentPosition().GetY();

                    if (x < centroX && y < centroY)
                    {
                        sectorNW++;
                    }
                    else if (x >= centroX && y < centroY)
                    {
                        sectorNE++;
                    }
                    else if (x < centroX && y >= centroY)
                    {
                        sectorSW++;
                    }
                    else
                    {
                        sectorSE++;
                    }
                }
                i++;
            }

            string sectorCritico = "Noroeste (NW)";
            int maxVuelos = sectorNW;

            if (sectorNE > maxVuelos)
            {
                maxVuelos = sectorNE;
                sectorCritico = "Noreste (NE)";
            }
            if (sectorSW > maxVuelos)
            {
                maxVuelos = sectorSW;
                sectorCritico = "Suroeste (SW)";
            }
            if (sectorSE > maxVuelos)
            {
                maxVuelos = sectorSE;
                sectorCritico = "Sureste (SE)";
            }

            string estadoCarga = "Carga equilibrada en todos los sectores.";
            if (maxVuelos >= 3)
            {
                estadoCarga = "AVISO: Alta congestión en " + sectorCritico + " (" + maxVuelos + " aeronaves).";
            }

            string informe = "Vuelos activos en radar: " + activos + "\n\n" +
                             "• Sector NW (Noroeste): " + sectorNW + " vuelos\n" +
                             "• Sector NE (Noreste): " + sectorNE + " vuelos\n" +
                             "• Sector SW (Suroeste): " + sectorSW + " vuelos\n" +
                             "• Sector SE (Sureste): " + sectorSE + " vuelos\n\n" +
                             "Sector más saturado: " + sectorCritico + "\n" +
                             estadoCarga;

            new FormAviso("Análisis de Sectores ATC", informe).ShowDialog();
        }

        // Cierra la sesión actual del controlador y regresa a la ventana de inicio de sesión
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            FormAviso aviso = new FormAviso(
        "Cerrar sesión",
        "¿Estás seguro de que quieres cerrar sesión?\n" +
        "Los datos no guardados se perderán.",
        true);

            DialogResult resultado = aviso.ShowDialog();

            if (resultado == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
