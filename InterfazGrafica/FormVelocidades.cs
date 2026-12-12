using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InterfazGrafica
{
    public partial class FormVelocidades : Form
    {
        private FlightPlanList lista;
        private bool aplicado = false;

        // Constructor sin parámetros 
        public FormVelocidades()
        {
            InitializeComponent();
        }

        //Recibe la lista de vuelos desde el formulario de simulación y carga la tabla
        public FormVelocidades(FlightPlanList lista)
        {
            InitializeComponent();
            this.lista = lista;
            CargarDatos();
        }

        //Devuelve true si el usuario ha aplicado cambios de velocidad
        public bool HaAplicado()
        {
            return aplicado;
        }

        //Rellena la tabla con los identificadores y velocidades actuales de los vuelos
        private void CargarDatos()
        {
            if (lista == null) return;

            dgvVelocidades.Rows.Clear();
            for (int i = 0; i < lista.GetCount(); i++)
            {
                FlightPlan p = lista.GetFlightPlan(i);
                dgvVelocidades.Rows.Add(p.GetId(), p.GetVelocidad().ToString("F2"));
            }
        }

        //Valida las nuevas velocidades introducidas en la tabla y las aplica a los vuelos
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (lista == null)
            {
                return;
            }

            dgvVelocidades.EndEdit();
            double[] nuevas = new double[lista.GetCount()];

            for (int i = 0; i < lista.GetCount(); i++)
            {
                string texto = Convert.ToString(dgvVelocidades.Rows[i].Cells["colVelocidad"].Value);

                if (!double.TryParse(texto, out nuevas[i]))
                {
                    new FormAviso("Aviso", "Vuelo " + lista.GetFlightPlan(i).GetId() + ": escribe un número").ShowDialog();
                    return;
                }

                if (nuevas[i] <= 0)
                {
                    new FormAviso("Aviso", "Vuelo " + lista.GetFlightPlan(i).GetId() + ": la velocidad debe ser mayor que 0").ShowDialog();
                    return;
                }
            }

            // Aplicamos las velocidades y apuntamos los vuelos cuya velocidad cambia
            CambiosVelocidad cambios = new CambiosVelocidad();
            for (int i = 0; i < lista.GetCount(); i++)
            {
                FlightPlan plan = lista.GetFlightPlan(i);

                // Se apunta ANTES de cambiarla, para guardar la velocidad anterior
                if (Math.Abs(nuevas[i] - plan.GetVelocidad()) > 0.001)
                {
                    cambios.Anadir(plan.GetId(), plan.GetCompany(), plan.GetVelocidad(), nuevas[i]);
                }

                plan.SetVelocidad(nuevas[i]);
            }

            lista.Restart();
            aplicado = true;
            new FormAviso("Aviso", "Velocidades aplicadas.").ShowDialog();

            // Preguntamos si quiere generar el fichero de cambios
            OfrecerFichero(cambios);
        }

        // Pregunta si se quiere guardar los cambios y, si la respuesta es sí, los añade al fichero de cambios
        private void OfrecerFichero(CambiosVelocidad cambios)
        {
            if (cambios.GetCount() == 0)
            {
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "Se ha cambiado la velocidad de " + cambios.GetCount() + " vuelo(s).\n" +
                "¿Quieres añadir los cambios al fichero de cambios de velocidad?",
                "Fichero de cambios", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.No)
            {
                return;
            }

            // El fichero está siempre en la carpeta donde se ejecuta el programa
            string ruta = Application.StartupPath + "\\Cambios_Velocidad.txt";

            try
            {
                cambios.GuardarEnArchivo(ruta);
                new FormAviso("Aviso", "Cambios añadidos al fichero:\n" + ruta).ShowDialog();
            }
            catch (Exception ex)
            {
                new FormAviso("Aviso", "Error al guardar el fichero: " + ex.Message).ShowDialog();
            }
        }

        // Cierra el formulario de modificación de velocidades
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FormVelocidades_Load(object sender, EventArgs e)
        {

        }
    }
}