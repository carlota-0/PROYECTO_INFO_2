namespace InterfazGrafica
{
    partial class FormLogin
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
            label1 = new Label();
            label2 = new Label();
            txtPassword = new TextBox();
            txtUsuario = new TextBox();
            button1 = new Button();
            button2 = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("SimHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(46, 220);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(110, 20);
            label1.TabIndex = 0;
            label1.Text = "CONTRASEÑA";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("SimHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(46, 120);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 1;
            label2.Text = "USUARIO";
            // 
            // txtPassword
            // 
            txtPassword.AccessibleName = "txtpassword";
            txtPassword.Location = new Point(46, 252);
            txtPassword.Margin = new Padding(4, 5, 4, 5);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(232, 31);
            txtPassword.TabIndex = 2;
            // 
            // txtUsuario
            // 
            txtUsuario.AccessibleName = "txtusuario";
            txtUsuario.Location = new Point(46, 158);
            txtUsuario.Margin = new Padding(4, 5, 4, 5);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(232, 31);
            txtUsuario.TabIndex = 3;
            // 
            // button1
            // 
            button1.AccessibleName = "btnLogin";
            button1.Font = new Font("SimHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(147, 330);
            button1.Margin = new Padding(4, 5, 4, 5);
            button1.Name = "button1";
            button1.Size = new Size(197, 38);
            button1.TabIndex = 4;
            button1.Text = "Iniciar Sesión";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnLogin_Click;
            // 
            // button2
            // 
            button2.AccessibleName = "btnRegistro";
            button2.Font = new Font("SimHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(307, 417);
            button2.Margin = new Padding(4, 5, 4, 5);
            button2.Name = "button2";
            button2.Size = new Size(143, 38);
            button2.TabIndex = 5;
            button2.Text = "Registrarse";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnRegistro_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("SimHei", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(75, 67);
            label3.Name = "label3";
            label3.Size = new Size(361, 20);
            label3.TabIndex = 6;
            label3.Text = "Acceso al panel de control aéreo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("SimHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(110, 427);
            label4.Name = "label4";
            label4.Size = new Size(168, 18);
            label4.TabIndex = 7;
            label4.Text = "¿No tienes cuenta?";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.LightBlue;
            label5.Location = new Point(241, 27);
            label5.Name = "label5";
            label5.Size = new Size(37, 25);
            label5.TabIndex = 8;
            label5.Text = "✈";
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(504, 496);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtUsuario);
            Controls.Add(txtPassword);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "FormLogin";
            Text = "FormLogIn";
            Load += FormLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtPassword;
        private TextBox txtUsuario;
        private Button button1;
        private Button button2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}