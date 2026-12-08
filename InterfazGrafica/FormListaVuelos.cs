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
    public partial class FormListaVuelos : Form
    {
        private FlightPlanList listaVuelos;

        // Recibe la lista de vuelos desde FormSimulacion
        public FormListaVuelos(FlightPlanList lista)
        {
            InitializeComponent();
            this.listaVuelos = lista;
            CargarTabla();
        }

        // Añade una fila por cada vuelo del espacio aéreo y actualiza el contador
        // Añade una fila por cada vuelo con los datos de su compañía y actualiza el contador
        private void CargarTabla()
        {
            if (listaVuelos == null)
            {
                return;
            }

            // Cargamos las compañías una sola vez (clave: nombre sin distinguir mayúsculas)
            Dictionary<string, Compania> companias = new Dictionary<string, Compania>(StringComparer.OrdinalIgnoreCase);
            GestionCompanias gc = new GestionCompanias();
            try
            {
                if (gc.Iniciar())
                {
                    List<Compania> todas = gc.ObtenerTodas();
                    for (int i = 0; i < todas.Count; i++)
                    {
                        companias[todas[i].GetNombre()] = todas[i];
                    }
                }
            }
            catch
            {
                // Si falla la BD, los vuelos se muestran igualmente sin datos de contacto
            }
            finally
            {
                gc.Cerrar();
            }

            for (int i = 0; i < listaVuelos.GetCount(); i++)
            {
                FlightPlan plan = listaVuelos.GetFlightPlan(i);

                string actual = "(" + plan.GetCurrentPosition().GetX().ToString("F2") + ", " +
                                      plan.GetCurrentPosition().GetY().ToString("F2") + ")";

                string telefono = "No registrada";
                string email = "No registrada";
                if (companias.ContainsKey(plan.GetCompany()))
                {
                    telefono = companias[plan.GetCompany()].GetTelefono();
                    email = companias[plan.GetCompany()].GetEmail();
                }

                dgvLista.Rows.Add(plan.GetId(), plan.GetCompany(),
                                  plan.GetVelocidad().ToString("F2"), actual, telefono, email);
            }

            dgvLista.ClearSelection();
            lblTotal.Text = "Total de vuelos: " + listaVuelos.GetCount();
        }

        private void FormListaVuelos_Load(object sender, EventArgs e)
        {

        }
    }
}
