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
            panelLogin = new Panel();
            btnRecuperar = new Button();
            panelLogin.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(215, 254);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(204, 31);
            label1.TabIndex = 0;
            label1.Text = "CONTRASEÑA";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(250, 134);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(139, 31);
            label2.TabIndex = 1;
            label2.Text = "USUARIO";
            // 
            // txtPassword
            // 
            txtPassword.AccessibleName = "txtpassword";
            txtPassword.Location = new Point(172, 307);
            txtPassword.Margin = new Padding(5, 6, 5, 6);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "   Introduce tu contraseña";
            txtPassword.Size = new Size(300, 39);
            txtPassword.TabIndex = 2;
            // 
            // txtUsuario
            // 
            txtUsuario.AccessibleName = "txtusuario";
            txtUsuario.BackColor = Color.White;
            txtUsuario.Location = new Point(172, 184);
            txtUsuario.Margin = new Padding(5, 6, 5, 6);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "      Introduce tu usuario";
            txtUsuario.Size = new Size(300, 39);
            txtUsuario.TabIndex = 3;
            // 
            // button1
            // 
            button1.AccessibleName = "btnLogin";
            button1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(192, 400);
            button1.Margin = new Padding(5, 6, 5, 6);
            button1.Name = "button1";
            button1.Size = new Size(256, 49);
            button1.TabIndex = 4;
            button1.Text = "Iniciar Sesión";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnLogin_Click;
            // 
            // button2
            // 
            button2.AccessibleName = "btnRegistro";
            button2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(420, 663);
            button2.Margin = new Padding(5, 6, 5, 6);
            button2.Name = "button2";
            button2.Size = new Size(186, 49);
            button2.TabIndex = 5;
            button2.Text = "Registrarse";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnRegistro_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(116, 75);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(439, 31);
            label3.TabIndex = 6;
            label3.Text = "Acceso al panel de control aéreo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(177, 673);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(217, 29);
            label4.TabIndex = 7;
            label4.Text = "¿No tienes cuenta?";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.LightBlue;
            label5.Location = new Point(294, 31);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(47, 32);
            label5.TabIndex = 8;
            label5.Text = "✈";
            // 
            // panelLogin
            // 
            panelLogin.BackColor = Color.FromArgb(16, 22, 32);
            panelLogin.Controls.Add(txtPassword);
            panelLogin.Controls.Add(label4);
            panelLogin.Controls.Add(btnRecuperar);
            panelLogin.Controls.Add(button2);
            panelLogin.Controls.Add(label1);
            panelLogin.Controls.Add(label2);
            panelLogin.Controls.Add(label5);
            panelLogin.Controls.Add(txtUsuario);
            panelLogin.Controls.Add(button1);
            panelLogin.Controls.Add(label3);
            panelLogin.ForeColor = SystemColors.ControlText;
            panelLogin.Location = new Point(41, 32);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(641, 734);
            panelLogin.TabIndex = 11;
            panelLogin.Paint += panelLogin_Paint;
            // 
            // btnRecuperar
            // 
            btnRecuperar.AccessibleName = "btnRegistro";
            btnRecuperar.BackColor = Color.FromArgb(16, 22, 32);
            btnRecuperar.FlatStyle = FlatStyle.Flat;
            btnRecuperar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRecuperar.ForeColor = Color.FromArgb(125, 211, 252);
            btnRecuperar.Location = new Point(94, 479);
            btnRecuperar.Margin = new Padding(5, 6, 5, 6);
            btnRecuperar.Name = "btnRecuperar";
            btnRecuperar.Size = new Size(439, 49);
            btnRecuperar.TabIndex = 10;
            btnRecuperar.Text = "¿Has olvidado tu contraseña?";
            btnRecuperar.UseVisualStyleBackColor = false;
            btnRecuperar.Click += btnRecuperar_Click;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(720, 812);
            Controls.Add(panelLogin);
            Margin = new Padding(5, 6, 5, 6);
            Name = "FormLogin";
            Text = "FormLogIn";
            Load += FormLogin_Load;
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            ResumeLayout(false);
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
        private Panel panelLogin;
        private Button btnRecuperar;
    }
}