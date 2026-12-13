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
    public partial class FormRecuperarContrasena : Form
    {
        private GestionUsuarios gestion = new GestionUsuarios();
        public FormRecuperarContrasena()
        {
            InitializeComponent();
        }


        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCambiar_Click(object sender, EventArgs e)
        {
            string user = txtUsuario.Text.Trim();
            string nueva = txtNueva.Text.Trim();

            // Comprobamos que los campos no estén vacíos
            if (user == "" || nueva == "")
            {
                new FormAviso("Aviso", "Rellena todos los campos.").ShowDialog();
                return;
            }

            try
            {
                // Abrimos la base de datos
                if (!gestion.Iniciar())
                {
                    new FormAviso("Aviso", "No se encuentra la base de datos.").ShowDialog();
                    return;
                }

                // Cambiamos la contraseña
                int resultado = gestion.CambiarContrasena(user, nueva);

                if (resultado == 1)
                {
                    new FormAviso("Aviso", "Contraseña modificada correctamente.").ShowDialog();
                    this.Close();
                }
                else
                {
                    new FormAviso("Aviso", "El usuario no existe.").ShowDialog();
                }
            }
            catch (Exception ex)
            {
                new FormAviso("Error", ex.Message).ShowDialog();
            }
            finally
            {
                gestion.Cerrar();
            }
        }
    }
}
