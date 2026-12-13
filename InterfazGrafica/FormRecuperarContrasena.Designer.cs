namespace InterfazGrafica
{
    partial class FormRecuperarContrasena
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
            panel1 = new Panel();
            btnVolver = new Button();
            txtNueva = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtUsuario = new TextBox();
            btnCambiar = new Button();
            label3 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(16, 22, 32);
            panel1.Controls.Add(btnVolver);
            panel1.Controls.Add(txtNueva);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtUsuario);
            panel1.Controls.Add(btnCambiar);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(57, 50);
            panel1.Name = "panel1";
            panel1.Size = new Size(486, 495);
            panel1.TabIndex = 0;
            // 
            // btnVolver
            // 
            btnVolver.AccessibleName = "btnVolver";
            btnVolver.BackColor = Color.FromArgb(16, 22, 32);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.FromArgb(125, 211, 252);
            btnVolver.Location = new Point(59, 428);
            btnVolver.Margin = new Padding(5, 6, 5, 6);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(372, 49);
            btnVolver.TabIndex = 13;
            btnVolver.Text = "Volver al inicio de sesión";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // txtNueva
            // 
            txtNueva.AccessibleName = "txtNueva";
            txtNueva.Location = new Point(71, 264);
            txtNueva.Margin = new Padding(5, 6, 5, 6);
            txtNueva.Name = "txtNueva";
            txtNueva.PasswordChar = '*';
            txtNueva.PlaceholderText = "  Introduce tu contraseña nueva";
            txtNueva.Size = new Size(360, 39);
            txtNueva.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(135, 207);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(204, 31);
            label1.TabIndex = 7;
            label1.Text = "CONTRASEÑA";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(170, 87);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(139, 31);
            label2.TabIndex = 8;
            label2.Text = "USUARIO";
            // 
            // txtUsuario
            // 
            txtUsuario.AccessibleName = "txtUsuario";
            txtUsuario.BackColor = Color.White;
            txtUsuario.Location = new Point(92, 137);
            txtUsuario.Margin = new Padding(5, 6, 5, 6);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "      Introduce tu usuario";
            txtUsuario.Size = new Size(300, 39);
            txtUsuario.TabIndex = 10;
            // 
            // btnCambiar
            // 
            btnCambiar.AccessibleName = "btnCambiar";
            btnCambiar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCambiar.Location = new Point(112, 353);
            btnCambiar.Margin = new Padding(5, 6, 5, 6);
            btnCambiar.Name = "btnCambiar";
            btnCambiar.Size = new Size(256, 49);
            btnCambiar.TabIndex = 11;
            btnCambiar.Text = "Cambiar Contraseña";
            btnCambiar.UseVisualStyleBackColor = true;
            btnCambiar.Click += btnCambiar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(92, 32);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(303, 31);
            label3.TabIndex = 12;
            label3.Text = "Recuperar contraseña";
            // 
            // FormRecuperarContrasena
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(613, 630);
            Controls.Add(panel1);
            Name = "FormRecuperarContrasena";
            Text = "FormRecuperarContrasena";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtNueva;
        private Label label1;
        private Label label2;
        private TextBox txtUsuario;
        private Button btnCambiar;
        private Label label3;
        private Button btnVolver;
    }
}