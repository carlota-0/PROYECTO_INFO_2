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
                MessageBox.Show("Planes de vuelo guardados correctamente");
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
                    MessageBox.Show("¡Vuelos cargados correctamente!");
                }
                catch (FormatException ex)
                {
                    MessageBox.Show("Error de formato en el fichero: " + ex.Message);
                }
                catch (FileNotFoundException)
                {
                    MessageBox.Show("Error: No se ha encontrado el fichero.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar el fichero: " + ex.Message);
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
                MessageBox.Show("Parámetros guardados correctamente:\nDistancia de seguridad: " + distanciaSeguridad + "\nTiempo de ciclo: " + tiempoCiclo);
            }
        }

        //Comprueba que haya vuelos cargados y abre el formulario de simulación
        private void menuSimulacion_Click(object sender, EventArgs e)
        {
            if (listaVuelos.GetFlightPlan(0) == null)
            {
                MessageBox.Show(" Porfavor, introduce o carga primero los planes de vuelo");
                return;
            }
            if (distanciaSeguridad <= 0 || tiempoCiclo <= 0)
            {
                MessageBox.Show("Por favor, introduce primero los parámetros de la simulación.");
                return;
            }
            FormSimulacion formSim = new FormSimulacion(listaVuelos, this.distanciaSeguridad, this.tiempoCiclo);
            formSim.EspacioAereoInicial = espacioAereoSeleccionado;
            formSim.ShowDialog();
        }

        private void menuOpciones_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void menuCompanias_Click(object sender, EventArgs e)
        {
            FormCompanias f = new FormCompanias();
            f.ShowDialog();
        }

        private void espacioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            espacioAereoSeleccionado = 0;
            MessageBox.Show(
    "Espacio aéreo seleccionado correctamente.",
    "Espacio aéreo",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information
);
        }

        private void espacio2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            espacioAereoSeleccionado = 1;
            MessageBox.Show(
    "Espacio aéreo seleccionado correctamente.",
    "Espacio aéreo",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information
);
        }

        private void espacio3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            espacioAereoSeleccionado = 2;
            MessageBox.Show(
    "Espacio aéreo seleccionado correctamente.",
    "Espacio aéreo",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information
);
        }

        
    }
}
