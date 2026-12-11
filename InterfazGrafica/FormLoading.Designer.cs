namespace InterfazGrafica
{
    partial class FormLoading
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
            components = new System.ComponentModel.Container();
            timerCarga = new System.Windows.Forms.Timer(components);
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            panelRuta = new Panel();
            panelProgreso = new Panel();
            lblAvion = new Label();
            SuspendLayout();
            // 
            // timerCarga
            // 
            timerCarga.Interval = 20;
            timerCarga.Tick += timerCarga_Tick;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("SimHei", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.Azure;
            lblTitulo.Location = new Point(188, 70);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(250, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "AIRSPACE CONTROL ";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("SimHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.Azure;
            lblSubtitulo.Location = new Point(135, 115);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(350, 18);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Inicializando entorno de simulación...";
            // 
            // panelRuta
            // 
            panelRuta.BackColor = Color.DarkBlue;
            panelRuta.Location = new Point(120, 193);
            panelRuta.Name = "panelRuta";
            panelRuta.Size = new Size(360, 3);
            panelRuta.TabIndex = 2;
            // 
            // panelProgreso
            // 
            panelProgreso.BackColor = Color.LightBlue;
            panelProgreso.Location = new Point(120, 193);
            panelProgreso.Name = "panelProgreso";
            panelProgreso.Size = new Size(0, 3);
            panelProgreso.TabIndex = 3;
            // 
            // lblAvion
            // 
            lblAvion.AutoSize = true;
            lblAvion.BackColor = Color.Black;
            lblAvion.Font = new Font("Segoe UI", 16F);
            lblAvion.ForeColor = SystemColors.ButtonHighlight;
            lblAvion.Location = new Point(103, 168);
            lblAvion.Name = "lblAvion";
            lblAvion.Size = new Size(64, 45);
            lblAvion.TabIndex = 4;
            lblAvion.Text = "✈";
            // 
            // FormLoading
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(619, 311);
            Controls.Add(lblAvion);
            Controls.Add(panelProgreso);
            Controls.Add(panelRuta);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormLoading";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormLoading";
            Load += FormLoading_Load;
            Paint += FormLoading_Paint;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer timerCarga;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Panel panelRuta;
        private Panel panelProgreso;
        private Label lblAvion;
    }
}