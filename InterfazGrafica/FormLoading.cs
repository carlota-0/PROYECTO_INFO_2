using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InterfazGrafica
{
    public partial class FormLoading : Form
    {
        private int progreso = 0;
        private bool cerrando = false;
        public FormLoading()
        {
            InitializeComponent();
        }

        private void FormLoading_Load(object sender, EventArgs e)
        {
            this.timerCarga.Start();
            this.DoubleBuffered = true;

        }

        private void timerCarga_Tick(object sender, EventArgs e)
        {
            if (!this.cerrando)
            {
                this.progreso = this.progreso + 2;
                int anchoActual = (360 * this.progreso) / 100;

                this.panelProgreso.Width = anchoActual;
                this.lblAvion.Left = 40 + anchoActual;

                if (this.progreso >= 100)
                {
                    this.cerrando = true;
                }
            }
            else
            {
                if (this.Opacity > 0.08)
                {
                    this.Opacity = this.Opacity - 0.08;
                }
                else
                {
                    this.timerCarga.Stop();
                    this.Close();
                }
            
            }

        }

        private void FormLoading_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
