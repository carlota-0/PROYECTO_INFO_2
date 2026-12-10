namespace InterfazGrafica
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            menuOpciones = new ToolStripMenuItem();
            menuPlanesVuelo = new ToolStripMenuItem();
            menuParametros = new ToolStripMenuItem();
            menuSimulacion = new ToolStripMenuItem();
            cargarPlanesDeVueloDesdeArchivoToolStripMenuItem = new ToolStripMenuItem();
            menuCompanias = new ToolStripMenuItem();
            espacioAéreoToolStripMenuItem = new ToolStripMenuItem();
            espacioToolStripMenuItem = new ToolStripMenuItem();
            espacio2ToolStripMenuItem = new ToolStripMenuItem();
            espacio3ToolStripMenuItem = new ToolStripMenuItem();
            lblTituloPrincipal = new Label();
            lblSubstitulo = new Label();
            lblAvionDecorativo = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            panel4 = new Panel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuOpciones });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(798, 33);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuOpciones
            // 
            menuOpciones.DropDownItems.AddRange(new ToolStripItem[] { menuPlanesVuelo, menuParametros, menuSimulacion, cargarPlanesDeVueloDesdeArchivoToolStripMenuItem, menuCompanias, espacioAéreoToolStripMenuItem });
            menuOpciones.Name = "menuOpciones";
            menuOpciones.Size = new Size(103, 29);
            menuOpciones.Text = "Opciones";
            menuOpciones.Click += menuOpciones_Click;
            // 
            // menuPlanesVuelo
            // 
            menuPlanesVuelo.Name = "menuPlanesVuelo";
            menuPlanesVuelo.Size = new Size(410, 34);
            menuPlanesVuelo.Text = "Introducir planes de vuelo";
            menuPlanesVuelo.Click += menuPlanesVuelo_Click;
            // 
            // menuParametros
            // 
            menuParametros.Name = "menuParametros";
            menuParametros.Size = new Size(410, 34);
            menuParametros.Text = "Parámetros de vuelo";
            menuParametros.Click += menuParametros_Click;
            // 
            // menuSimulacion
            // 
            menuSimulacion.Name = "menuSimulacion";
            menuSimulacion.Size = new Size(410, 34);
            menuSimulacion.Text = "Iniciar simulación";
            menuSimulacion.Click += menuSimulacion_Click;
            // 
            // cargarPlanesDeVueloDesdeArchivoToolStripMenuItem
            // 
            cargarPlanesDeVueloDesdeArchivoToolStripMenuItem.Name = "cargarPlanesDeVueloDesdeArchivoToolStripMenuItem";
            cargarPlanesDeVueloDesdeArchivoToolStripMenuItem.Size = new Size(410, 34);
            cargarPlanesDeVueloDesdeArchivoToolStripMenuItem.Text = "Cargar planes de vuelo desde archivo";
            cargarPlanesDeVueloDesdeArchivoToolStripMenuItem.Click += cargarPlanesDeVueloDesdeArchivoToolStripMenuItem_Click;
            // 
            // menuCompanias
            // 
            menuCompanias.Name = "menuCompanias";
            menuCompanias.Size = new Size(410, 34);
            menuCompanias.Text = "Compañías";
            menuCompanias.Click += menuCompanias_Click;
            // 
            // espacioAéreoToolStripMenuItem
            // 
            espacioAéreoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { espacioToolStripMenuItem, espacio2ToolStripMenuItem, espacio3ToolStripMenuItem });
            espacioAéreoToolStripMenuItem.Name = "espacioAéreoToolStripMenuItem";
            espacioAéreoToolStripMenuItem.Size = new Size(410, 34);
            espacioAéreoToolStripMenuItem.Text = "Espacio Aéreo";
            // 
            // espacioToolStripMenuItem
            // 
            espacioToolStripMenuItem.Name = "espacioToolStripMenuItem";
            espacioToolStripMenuItem.Size = new Size(191, 34);
            espacioToolStripMenuItem.Text = "Espacio_1";
            espacioToolStripMenuItem.Click += espacioToolStripMenuItem_Click;
            // 
            // espacio2ToolStripMenuItem
            // 
            espacio2ToolStripMenuItem.Name = "espacio2ToolStripMenuItem";
            espacio2ToolStripMenuItem.Size = new Size(191, 34);
            espacio2ToolStripMenuItem.Text = "Espacio_2";
            espacio2ToolStripMenuItem.Click += espacio2ToolStripMenuItem_Click;
            // 
            // espacio3ToolStripMenuItem
            // 
            espacio3ToolStripMenuItem.Name = "espacio3ToolStripMenuItem";
            espacio3ToolStripMenuItem.Size = new Size(191, 34);
            espacio3ToolStripMenuItem.Text = "Espacio_3";
            espacio3ToolStripMenuItem.Click += espacio3ToolStripMenuItem_Click;
            // 
            // lblTituloPrincipal
            // 
            lblTituloPrincipal.AutoSize = true;
            lblTituloPrincipal.Font = new Font("SimHei", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloPrincipal.ForeColor = Color.Azure;
            lblTituloPrincipal.Location = new Point(44, 58);
            lblTituloPrincipal.Name = "lblTituloPrincipal";
            lblTituloPrincipal.Size = new Size(353, 40);
            lblTituloPrincipal.TabIndex = 1;
            lblTituloPrincipal.Text = "AIRSPACE CONTROL";
            // 
            // lblSubstitulo
            // 
            lblSubstitulo.AutoSize = true;
            lblSubstitulo.Font = new Font("SimHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubstitulo.ForeColor = Color.Azure;
            lblSubstitulo.Location = new Point(44, 116);
            lblSubstitulo.Name = "lblSubstitulo";
            lblSubstitulo.Size = new Size(529, 20);
            lblSubstitulo.TabIndex = 2;
            lblSubstitulo.Text = "Panel de gestión de vuelos y detección de conflictos";
            // 
            // lblAvionDecorativo
            // 
            lblAvionDecorativo.AutoSize = true;
            lblAvionDecorativo.Font = new Font("Segoe UI Symbol", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAvionDecorativo.ForeColor = Color.LightBlue;
            lblAvionDecorativo.Location = new Point(656, 61);
            lblAvionDecorativo.Name = "lblAvionDecorativo";
            lblAvionDecorativo.Size = new Size(45, 38);
            lblAvionDecorativo.TabIndex = 3;
            lblAvionDecorativo.Text = "✈";
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightBlue;
            panel1.ForeColor = Color.LightBlue;
            panel1.Location = new Point(591, 126);
            panel1.Name = "panel1";
            panel1.Size = new Size(180, 10);
            panel1.TabIndex = 4;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ButtonHighlight;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.ForeColor = Color.Black;
            panel2.Location = new Point(44, 188);
            panel2.Name = "panel2";
            panel2.Size = new Size(193, 66);
            panel2.TabIndex = 5;
            // 
            // panel3
            // 
            panel3.Location = new Point(287, 188);
            panel3.Name = "panel3";
            panel3.Size = new Size(213, 66);
            panel3.TabIndex = 6;
            // 
            // panel4
            // 
            panel4.Location = new Point(553, 188);
            panel4.Name = "panel4";
            panel4.Size = new Size(218, 66);
            panel4.TabIndex = 7;
            // 
            // button1
            // 
            button1.Location = new Point(58, 365);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 8;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(254, 369);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 9;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(449, 367);
            button3.Name = "button3";
            button3.Size = new Size(112, 34);
            button3.TabIndex = 10;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(645, 388);
            button4.Name = "button4";
            button4.Size = new Size(112, 34);
            button4.TabIndex = 11;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(798, 464);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(lblAvionDecorativo);
            Controls.Add(lblSubstitulo);
            Controls.Add(lblTituloPrincipal);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuOpciones;
        private ToolStripMenuItem menuPlanesVuelo;
        private ToolStripMenuItem menuParametros;
        private ToolStripMenuItem menuSimulacion;
        private ToolStripMenuItem cargarPlanesDeVueloDesdeArchivoToolStripMenuItem;
        private ToolStripMenuItem menuCompanias;
        private ToolStripMenuItem espacioAéreoToolStripMenuItem;
        private ToolStripMenuItem espacioToolStripMenuItem;
        private ToolStripMenuItem espacio2ToolStripMenuItem;
        private ToolStripMenuItem espacio3ToolStripMenuItem;
        private Label lblTituloPrincipal;
        private Label lblSubstitulo;
        private Label lblAvionDecorativo;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
    }
}
