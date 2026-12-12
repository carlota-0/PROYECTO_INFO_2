using System;
using System.Windows.Forms;

namespace InterfazGrafica
{
    public partial class FormParametros : Form
    {
        private double distanciaSeguridad;
        private double tiempoCiclo;

        //Inicializa el formulario y configura el botón cancelar
        public FormParametros()
        {
            InitializeComponent();
            btnCancelar.DialogResult = DialogResult.Cancel;

        }

        // Devuelve la distancia de seguridad introducida por el usuario (válida solo si se ha pulsado Aceptar)
        public double GetDistanciaSeguridad()
        {
            return distanciaSeguridad;
        }

        // Devuelve el tiempo de ciclo introducido por el usuario (válido solo si se ha pulsado Aceptar)
        public double GetTiempoCiclo()
        {
            return tiempoCiclo;
        }

        //Rellena los campos de parámetros con valores por defecto
        private void btnDefecto_Click(object sender, EventArgs e)
        {
            distSeguridad.Text = "25";
            tiempoC.Text = "10";
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            double distancia = 0;
            double tiempo = 0;

            try
            {
                distancia = Convert.ToDouble(distSeguridad.Text);
            }
            catch
            {
                new FormAviso("Aviso", "Distancia de seguridad incorrecta, escribe un número").ShowDialog();
                return;
            }
            if (distancia <= 0)
            {
                new FormAviso("Aviso", "Distancia de seguridad incorrecta, escribe un número mayor que 0").ShowDialog();
                return;
            }

            try
            {
                tiempo = Convert.ToDouble(tiempoC.Text);
            }
            catch
            {
                new FormAviso("Aviso", "Tiempo de ciclo incorrecto, escribe un número").ShowDialog();
                return;
            }
            if (tiempo <= 0)
            {
                new FormAviso("Aviso", "Tiempo de ciclo incorrecto, escribe un número mayor que 0").ShowDialog();
                return;
            }

            // Todo correcto: guardamos los valores y cerramos
            distanciaSeguridad = distancia;
            tiempoCiclo = tiempo;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void FormParametros_Load(object sender, EventArgs e)
        {

        }
    }
}