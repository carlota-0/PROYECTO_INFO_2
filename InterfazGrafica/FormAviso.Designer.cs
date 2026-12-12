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
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("SimHei", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.ControlLightLight;
            lblTitulo.Location = new Point(39, 71);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(75, 24);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "AVISO";
            lblTitulo.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightBlue;
            panel1.Location = new Point(27, 41);
            panel1.Name = "panel1";
            panel1.Size = new Size(284, 10);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Font = new Font("SimHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMensaje.ForeColor = SystemColors.ControlLightLight;
            lblMensaje.Location = new Point(39, 113);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(109, 20);
            lblMensaje.TabIndex = 2;
            lblMensaje.Text = "lblMensaje";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(187, 338);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(112, 34);
            btnAceptar.TabIndex = 3;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(347, 338);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(112, 34);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FormAviso
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(653, 434);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(lblMensaje);
            Controls.Add(panel1);
            Controls.Add(lblTitulo);
            Name = "FormAviso";
            Text = "FormAviso";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Panel panel1;
        private Label lblMensaje;
        private Button btnAceptar;
        private Button btnCancelar;
    }
}