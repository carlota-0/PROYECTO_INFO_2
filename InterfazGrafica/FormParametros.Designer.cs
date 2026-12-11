namespace InterfazGrafica
{
    partial class FormParametros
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
            distanciaSeglbl = new Label();
            tiempoCiclolbl = new Label();
            distSeguridad = new TextBox();
            tiempoC = new TextBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            btnDefecto = new Button();
            SuspendLayout();
            // 
            // distanciaSeglbl
            // 
            distanciaSeglbl.AutoSize = true;
            distanciaSeglbl.ForeColor = SystemColors.ControlLightLight;
            distanciaSeglbl.Location = new Point(44, 49);
            distanciaSeglbl.Name = "distanciaSeglbl";
            distanciaSeglbl.Size = new Size(206, 18);
            distanciaSeglbl.TabIndex = 0;
            distanciaSeglbl.Text = "DISTANCIA DE SEGURIDAD";
            // 
            // tiempoCiclolbl
            // 
            tiempoCiclolbl.AutoSize = true;
            tiempoCiclolbl.ForeColor = SystemColors.ControlLightLight;
            tiempoCiclolbl.Location = new Point(44, 105);
            tiempoCiclolbl.Name = "tiempoCiclolbl";
            tiempoCiclolbl.Size = new Size(143, 18);
            tiempoCiclolbl.TabIndex = 1;
            tiempoCiclolbl.Text = "TIEMPO DE CICLO";
            // 
            // distSeguridad
            // 
            distSeguridad.Location = new Point(273, 45);
            distSeguridad.Margin = new Padding(3, 2, 3, 2);
            distSeguridad.Name = "distSeguridad";
            distSeguridad.Size = new Size(135, 28);
            distSeguridad.TabIndex = 2;
            // 
            // tiempoC
            // 
            tiempoC.Location = new Point(273, 102);
            tiempoC.Margin = new Padding(3, 2, 3, 2);
            tiempoC.Name = "tiempoC";
            tiempoC.Size = new Size(135, 28);
            tiempoC.TabIndex = 3;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(260, 188);
            btnAceptar.Margin = new Padding(3, 2, 3, 2);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(120, 47);
            btnAceptar.TabIndex = 4;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(449, 188);
            btnCancelar.Margin = new Padding(3, 2, 3, 2);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(124, 47);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnDefecto
            // 
            btnDefecto.BackColor = SystemColors.ControlLightLight;
            btnDefecto.Location = new Point(60, 188);
            btnDefecto.Margin = new Padding(3, 2, 3, 2);
            btnDefecto.Name = "btnDefecto";
            btnDefecto.Size = new Size(127, 47);
            btnDefecto.TabIndex = 0;
            btnDefecto.Text = "Por defecto";
            btnDefecto.UseVisualStyleBackColor = false;
            btnDefecto.Click += btnDefecto_Click;
            // 
            // FormParametros
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(624, 308);
            Controls.Add(btnDefecto);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(tiempoC);
            Controls.Add(distSeguridad);
            Controls.Add(tiempoCiclolbl);
            Controls.Add(distanciaSeglbl);
            Font = new Font("SimHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormParametros";
            Text = "FormParametros";
            Load += FormParametros_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label distanciaSeglbl;
        private Label tiempoCiclolbl;
        private TextBox distSeguridad;
        private TextBox tiempoC;
        private Button btnAceptar;
        private Button btnCancelar;
        private Button btnDefecto;
    }
}