namespace InterfazGrafica
{
    partial class FormPlanesVuelo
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
            Vuelo1 = new Label();
            Vuelo2 = new Label();
            label3 = new Label();
            XYinicial = new Label();
            XYfinal = new Label();
            label6 = new Label();
            textID1 = new TextBox();
            textID2 = new TextBox();
            textVelocidad2 = new TextBox();
            textVelocidad1 = new TextBox();
            Fin2 = new TextBox();
            Fin1 = new TextBox();
            Ini2 = new TextBox();
            Ini1 = new TextBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            btnDefecto = new Button();
            label1 = new Label();
            textCompania1 = new TextBox();
            textCompania2 = new TextBox();
            SuspendLayout();
            // 
            // Vuelo1
            // 
            Vuelo1.AutoSize = true;
            Vuelo1.ForeColor = SystemColors.ControlLightLight;
            Vuelo1.Location = new Point(51, 78);
            Vuelo1.Name = "Vuelo1";
            Vuelo1.Size = new Size(71, 18);
            Vuelo1.TabIndex = 0;
            Vuelo1.Text = "Vuelo 1";
            // 
            // Vuelo2
            // 
            Vuelo2.AutoSize = true;
            Vuelo2.ForeColor = SystemColors.ControlLightLight;
            Vuelo2.Location = new Point(51, 118);
            Vuelo2.Name = "Vuelo2";
            Vuelo2.Size = new Size(71, 18);
            Vuelo2.TabIndex = 1;
            Vuelo2.Text = "Vuelo 2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(174, 41);
            label3.Name = "label3";
            label3.Size = new Size(26, 18);
            label3.TabIndex = 2;
            label3.Text = "ID";
            // 
            // XYinicial
            // 
            XYinicial.AutoSize = true;
            XYinicial.ForeColor = SystemColors.ControlLightLight;
            XYinicial.Location = new Point(392, 41);
            XYinicial.Name = "XYinicial";
            XYinicial.Size = new Size(125, 18);
            XYinicial.TabIndex = 3;
            XYinicial.Text = "(x,y) INICIAL";
            // 
            // XYfinal
            // 
            XYfinal.AutoSize = true;
            XYfinal.ForeColor = SystemColors.ControlLightLight;
            XYfinal.Location = new Point(529, 41);
            XYfinal.Name = "XYfinal";
            XYfinal.Size = new Size(107, 18);
            XYfinal.TabIndex = 4;
            XYfinal.Text = "(x,y) FINAL";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(662, 41);
            label6.Name = "label6";
            label6.Size = new Size(89, 18);
            label6.TabIndex = 5;
            label6.Text = "VELOCIDAD";
            // 
            // textID1
            // 
            textID1.Location = new Point(140, 74);
            textID1.Margin = new Padding(3, 2, 3, 2);
            textID1.Name = "textID1";
            textID1.Size = new Size(94, 28);
            textID1.TabIndex = 6;
            // 
            // textID2
            // 
            textID2.Location = new Point(140, 114);
            textID2.Margin = new Padding(3, 2, 3, 2);
            textID2.Name = "textID2";
            textID2.Size = new Size(94, 28);
            textID2.TabIndex = 7;
            // 
            // textVelocidad2
            // 
            textVelocidad2.Location = new Point(657, 114);
            textVelocidad2.Margin = new Padding(3, 2, 3, 2);
            textVelocidad2.Name = "textVelocidad2";
            textVelocidad2.Size = new Size(94, 28);
            textVelocidad2.TabIndex = 8;
            // 
            // textVelocidad1
            // 
            textVelocidad1.Location = new Point(657, 74);
            textVelocidad1.Margin = new Padding(3, 2, 3, 2);
            textVelocidad1.Name = "textVelocidad1";
            textVelocidad1.Size = new Size(94, 28);
            textVelocidad1.TabIndex = 9;
            // 
            // Fin2
            // 
            Fin2.Location = new Point(534, 116);
            Fin2.Margin = new Padding(3, 2, 3, 2);
            Fin2.Name = "Fin2";
            Fin2.Size = new Size(102, 28);
            Fin2.TabIndex = 10;
            // 
            // Fin1
            // 
            Fin1.Location = new Point(534, 74);
            Fin1.Margin = new Padding(3, 2, 3, 2);
            Fin1.Name = "Fin1";
            Fin1.Size = new Size(102, 28);
            Fin1.TabIndex = 11;
            // 
            // Ini2
            // 
            Ini2.Location = new Point(392, 115);
            Ini2.Margin = new Padding(3, 2, 3, 2);
            Ini2.Name = "Ini2";
            Ini2.Size = new Size(125, 28);
            Ini2.TabIndex = 12;
            // 
            // Ini1
            // 
            Ini1.Location = new Point(392, 75);
            Ini1.Margin = new Padding(3, 2, 3, 2);
            Ini1.Name = "Ini1";
            Ini1.Size = new Size(125, 28);
            Ini1.TabIndex = 13;
            Ini1.TextChanged += Ini1_TextChanged;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(375, 191);
            btnAceptar.Margin = new Padding(3, 2, 3, 2);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(136, 52);
            btnAceptar.TabIndex = 14;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(552, 191);
            btnCancelar.Margin = new Padding(3, 2, 3, 2);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(125, 52);
            btnCancelar.TabIndex = 15;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnDefecto
            // 
            btnDefecto.BackColor = SystemColors.ControlLightLight;
            btnDefecto.Location = new Point(181, 191);
            btnDefecto.Margin = new Padding(3, 2, 3, 2);
            btnDefecto.Name = "btnDefecto";
            btnDefecto.Size = new Size(146, 52);
            btnDefecto.TabIndex = 0;
            btnDefecto.Text = "Por defecto";
            btnDefecto.UseVisualStyleBackColor = false;
            btnDefecto.Click += btnDefecto_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(281, 41);
            label1.Name = "label1";
            label1.Size = new Size(75, 18);
            label1.TabIndex = 16;
            label1.Text = "COMPAÑÍA";
            // 
            // textCompania1
            // 
            textCompania1.Location = new Point(254, 74);
            textCompania1.Margin = new Padding(3, 2, 3, 2);
            textCompania1.Name = "textCompania1";
            textCompania1.Size = new Size(124, 28);
            textCompania1.TabIndex = 17;
            // 
            // textCompania2
            // 
            textCompania2.Location = new Point(254, 116);
            textCompania2.Margin = new Padding(3, 2, 3, 2);
            textCompania2.Name = "textCompania2";
            textCompania2.Size = new Size(124, 28);
            textCompania2.TabIndex = 18;
            // 
            // FormPlanesVuelo
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(875, 297);
            Controls.Add(textCompania2);
            Controls.Add(textCompania1);
            Controls.Add(label1);
            Controls.Add(btnDefecto);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(Ini1);
            Controls.Add(Ini2);
            Controls.Add(Fin1);
            Controls.Add(Fin2);
            Controls.Add(textVelocidad1);
            Controls.Add(textVelocidad2);
            Controls.Add(textID2);
            Controls.Add(textID1);
            Controls.Add(label6);
            Controls.Add(XYfinal);
            Controls.Add(XYinicial);
            Controls.Add(label3);
            Controls.Add(Vuelo2);
            Controls.Add(Vuelo1);
            Font = new Font("SimHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormPlanesVuelo";
            Text = "FormPlanesVuelo";
            Load += FormPlanesVuelo_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Vuelo1;
        private Label Vuelo2;
        private Label label3;
        private Label XYinicial;
        private Label XYfinal;
        private Label label6;
        private TextBox textID1;
        private TextBox textID2;
        private TextBox textVelocidad2;
        private TextBox textVelocidad1;
        private TextBox Fin2;
        private TextBox Fin1;
        private TextBox Ini2;
        private TextBox Ini1;
        private Button btnAceptar;
        private Button btnCancelar;
        private Button btnDefecto;
        private Label label1;
        private TextBox textCompania1;
        private TextBox textCompania2;
    }
}