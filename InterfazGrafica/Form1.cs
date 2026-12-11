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

        
    }
}
