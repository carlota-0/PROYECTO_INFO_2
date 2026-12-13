using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InterfazGrafica
{
    public partial class FormAviso : Form
    {
        private bool esConfirmacion;
        public FormAviso()
        {
            InitializeComponent();
        }

        // Constructor para avisos informativos simples con un único botón de Aceptar
        public FormAviso(string titulo, string mensaje)
        {
            InitializeComponent();
            this.lblTitulo.Text = titulo;
            this.lblMensaje.Text = mensaje;
            this.esConfirmacion = false;
            this.btnCancelar.Visible = false;
        }

        // Constructor para avisos de confirmación con botones Aceptar y Cancelar
        public FormAviso(string titulo, string mensaje, bool esConfirmacion)
        {
            InitializeComponent();
            this.lblTitulo.Text = titulo;
            this.lblMensaje.Text = mensaje;
            this.esConfirmacion = esConfirmacion;

            if (!this.esConfirmacion)
            {
                this.btnCancelar.Visible = false;
            }
        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (this.esConfirmacion)
            {
                this.DialogResult = DialogResult.Yes;
            }
            else
            {
                this.DialogResult = DialogResult.OK;
            }
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
