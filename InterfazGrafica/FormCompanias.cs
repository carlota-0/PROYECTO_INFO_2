using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using FlightLib;

namespace InterfazGrafica
{
    public partial class FormCompanias : Form
    {
        private GestionCompanias gestion = new GestionCompanias();

        // Inicializa los componentes del formulario de gestión de compañías
        public FormCompanias()
        {
            InitializeComponent();
        }

        // Abre la base de datos y carga la tabla con las compañías existentes
        private void FormCompanias_Load(object sender, EventArgs e)
        {
            try
            {
                if (!gestion.Iniciar())
                {
                    new FormAviso("Aviso", "Error: No se encuentra el fichero de la base de datos (usuarios.db).").ShowDialog();
                    Close();
                    return;
                }
                CargarTabla();
            }
            catch (Exception ex)
            {
                new FormAviso("Aviso", "Error al abrir la base de datos: " + ex.Message).ShowDialog();
                Close();
            }
        }

        // Cierra la conexión con la base de datos al cerrar el formulario
        private void FormCompanias_FormClosing(object sender, FormClosingEventArgs e)
        {
            gestion.Cerrar();
        }

        // Vuelve a rellenar la tabla con todas las compañías de la base de datos
        private void CargarTabla()
        {
            dgvCompanias.Rows.Clear();
            List<Compania> lista = gestion.ObtenerTodas();

            for (int i = 0; i < lista.Count; i++)
            {
                dgvCompanias.Rows.Add(lista[i].GetNombre(), lista[i].GetTelefono(), lista[i].GetEmail());
            }
            dgvCompanias.ClearSelection();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (nombre == "")
            {
                new FormAviso("Aviso", "Escribe el nombre de la compañía.").ShowDialog();
                return;
            }
            if (telefono == "")
            {
                new FormAviso("Aviso", "Escribe el teléfono de la compañía.").ShowDialog();
                return;
            }
            if (!email.Contains("@") || !email.Contains("."))
            {
                new FormAviso("Aviso", "El email no es válido, escribe algo como nombre@dominio.com").ShowDialog();
                return;
            }

            try
            {
                int resultado = gestion.Insertar(nombre, telefono, email);

                if (resultado == 0)
                {
                    new FormAviso("Aviso", "Compañía añadida correctamente.").ShowDialog();
                    txtNombre.Clear();
                    txtTelefono.Clear();
                    txtEmail.Clear();
                    CargarTabla();
                }
                else if (resultado == -1)
                {
                    new FormAviso("Aviso", "Error: Ya existe una compañía con ese nombre.").ShowDialog();
                }
                else
                {
                    new FormAviso("Aviso", "Error desconocido al añadir la compañía.").ShowDialog();
                }
            }
            catch (Exception ex)
            {
                new FormAviso("Aviso", "Error al guardar en la base de datos: " + ex.Message).ShowDialog();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCompanias.SelectedRows.Count == 0)
            {
                new FormAviso("Aviso", "Selecciona primero una compañía de la tabla.").ShowDialog();
                return;
            }

            string nombre = Convert.ToString(dgvCompanias.SelectedRows[0].Cells[0].Value);

            DialogResult r = MessageBox.Show("¿Seguro que quieres eliminar la compañía " + nombre + "?",
                                             "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.No)
            {
                return;
            }

            try
            {
                if (gestion.Eliminar(nombre))
                {
                    CargarTabla();
                }
                else
                {
                    new FormAviso("Aviso", "No se ha podido eliminar la compañía.").ShowDialog();
                }
            }
            catch (Exception ex)
            {
                new FormAviso("Aviso", "Error al eliminar de la base de datos: " + ex.Message).ShowDialog();
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
