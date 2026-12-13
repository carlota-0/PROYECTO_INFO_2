namespace InterfazGrafica
{
    partial class FormAviso
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            panel1 = new Panel();
            lblMensaje = new Label();
            btnAceptar = new Button();
            btnCancelar = new Button();
            panel2 = new Panel();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("SimHei", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.ControlLightLight;
            lblTitulo.Location = new Point(11, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(75, 24);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "AVISO";
            lblTitulo.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightBlue;
            panel1.Location = new Point(35, 52);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(327, 10);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Font = new Font("SimHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMensaje.ForeColor = SystemColors.ControlLightLight;
            lblMensaje.Location = new Point(11, 55);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(109, 20);
            lblMensaje.TabIndex = 2;
            lblMensaje.Text = "lblMensaje";
            // 
            // btnAceptar
            // 
            btnAceptar.Font = new Font("SimHei", 9F);
            btnAceptar.Location = new Point(193, 500);
            btnAceptar.Margin = new Padding(4);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(146, 44);
            btnAceptar.TabIndex = 3;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("SimHei", 9F);
            btnCancelar.Location = new Point(393, 500);
            btnCancelar.Margin = new Padding(4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(146, 44);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // panel2
            // 
            panel2.AutoScroll = true;
            panel2.BackColor = Color.FromArgb(16, 22, 32);
            panel2.Controls.Add(lblTitulo);
            panel2.Controls.Add(lblMensaje);
            panel2.Font = new Font("SimHei", 9F);
            panel2.Location = new Point(27, 79);
            panel2.Margin = new Padding(2);
            panel2.Name = "panel2";
            panel2.Size = new Size(726, 363);
            panel2.TabIndex = 5;
            panel2.Paint += panel2_Paint;
            // 
            // FormAviso
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(827, 611);
            Controls.Add(panel2);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(panel1);
            Margin = new Padding(4);
            Name = "FormAviso";
            Text = "FormAviso";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private Panel panel1;
        private Label lblMensaje;
        private Button btnAceptar;
        private Button btnCancelar;
        private Panel panel2;
    }
}