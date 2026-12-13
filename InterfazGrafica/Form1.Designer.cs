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
            lblValorVuelos = new Label();
            lblVuelosCargados = new Label();
            panel3 = new Panel();
            lblValorDistancia = new Label();
            label1 = new Label();
            panel4 = new Panel();
            lblValorCiclo = new Label();
            lblTiempoCiclo = new Label();
            btnAnalisis = new Button();
            btnAuditoria = new Button();
            btnCerrarSesion = new Button();
            panel5 = new Panel();
            menuStrip1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuOpciones });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(4, 1, 0, 1);
            menuStrip1.Size = new Size(996, 31);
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
            lblTituloPrincipal.Font = new Font("SimHei", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloPrincipal.ForeColor = Color.Azure;
            lblTituloPrincipal.Location = new Point(28, 45);
            lblTituloPrincipal.Name = "lblTituloPrincipal";
            lblTituloPrincipal.Size = new Size(303, 36);
            lblTituloPrincipal.TabIndex = 1;
            lblTituloPrincipal.Text = "AIRSPACE CONTROL";
            // 
            // lblSubstitulo
            // 
            lblSubstitulo.AutoSize = true;
            lblSubstitulo.Font = new Font("SimHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubstitulo.ForeColor = Color.Azure;
            lblSubstitulo.Location = new Point(28, 102);
            lblSubstitulo.Name = "lblSubstitulo";
            lblSubstitulo.Size = new Size(634, 24);
            lblSubstitulo.TabIndex = 2;
            lblSubstitulo.Text = "Panel de gestión de vuelos y detección de conflictos";
            // 
            // lblAvionDecorativo
            // 
            lblAvionDecorativo.AutoSize = true;
            lblAvionDecorativo.Font = new Font("SimHei", 10F);
            lblAvionDecorativo.ForeColor = Color.LightBlue;
            lblAvionDecorativo.Location = new Point(764, 74);
            lblAvionDecorativo.Name = "lblAvionDecorativo";
            lblAvionDecorativo.Size = new Size(30, 20);
            lblAvionDecorativo.TabIndex = 3;
            lblAvionDecorativo.Text = "✈";
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightBlue;
            panel1.Font = new Font("SimHei", 10F);
            panel1.ForeColor = Color.LightBlue;
            panel1.Location = new Point(699, 112);
            panel1.Name = "panel1";
            panel1.Size = new Size(144, 14);
            panel1.TabIndex = 4;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ButtonHighlight;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblValorVuelos);
            panel2.Controls.Add(lblVuelosCargados);
            panel2.Font = new Font("SimHei", 10F);
            panel2.ForeColor = Color.Black;
            panel2.Location = new Point(59, 180);
            panel2.Name = "panel2";
            panel2.Size = new Size(240, 83);
            panel2.TabIndex = 5;
            // 
            // lblValorVuelos
            // 
            lblValorVuelos.AutoSize = true;
            lblValorVuelos.Font = new Font("SimHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblValorVuelos.Location = new Point(106, 46);
            lblValorVuelos.Name = "lblValorVuelos";
            lblValorVuelos.Size = new Size(17, 18);
            lblValorVuelos.TabIndex = 1;
            lblValorVuelos.Text = "0";
            // 
            // lblVuelosCargados
            // 
            lblVuelosCargados.AutoSize = true;
            lblVuelosCargados.Font = new Font("SimHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVuelosCargados.Location = new Point(43, 12);
            lblVuelosCargados.Name = "lblVuelosCargados";
            lblVuelosCargados.Size = new Size(159, 20);
            lblVuelosCargados.TabIndex = 0;
            lblVuelosCargados.Text = "VUELOS CARGADOS";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ControlLightLight;
            panel3.Controls.Add(lblValorDistancia);
            panel3.Controls.Add(label1);
            panel3.Font = new Font("SimHei", 10F);
            panel3.Location = new Point(316, 181);
            panel3.Name = "panel3";
            panel3.Size = new Size(262, 82);
            panel3.TabIndex = 6;
            // 
            // lblValorDistancia
            // 
            lblValorDistancia.AutoSize = true;
            lblValorDistancia.Font = new Font("SimHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblValorDistancia.Location = new Point(77, 46);
            lblValorDistancia.Name = "lblValorDistancia";
            lblValorDistancia.Size = new Size(107, 18);
            lblValorDistancia.TabIndex = 1;
            lblValorDistancia.Text = "Sin definir";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("SimHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 12);
            label1.Name = "label1";
            label1.Size = new Size(229, 20);
            label1.TabIndex = 0;
            label1.Text = "DISTANCIA DE SEGURIDAD";
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ControlLightLight;
            panel4.Controls.Add(lblValorCiclo);
            panel4.Controls.Add(lblTiempoCiclo);
            panel4.Font = new Font("SimHei", 10F);
            panel4.Location = new Point(598, 181);
            panel4.Name = "panel4";
            panel4.Size = new Size(227, 82);
            panel4.TabIndex = 7;
            // 
            // lblValorCiclo
            // 
            lblValorCiclo.AutoSize = true;
            lblValorCiclo.Font = new Font("SimHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblValorCiclo.Location = new Point(58, 46);
            lblValorCiclo.Name = "lblValorCiclo";
            lblValorCiclo.Size = new Size(107, 18);
            lblValorCiclo.TabIndex = 1;
            lblValorCiclo.Text = "Sin definir";
            // 
            // lblTiempoCiclo
            // 
            lblTiempoCiclo.AutoSize = true;
            lblTiempoCiclo.Font = new Font("SimHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTiempoCiclo.Location = new Point(38, 12);
            lblTiempoCiclo.Name = "lblTiempoCiclo";
            lblTiempoCiclo.Size = new Size(159, 20);
            lblTiempoCiclo.TabIndex = 0;
            lblTiempoCiclo.Text = "TIEMPO DE CICLO";
            // 
            // btnAnalisis
            // 
            btnAnalisis.Font = new Font("SimHei", 10F);
            btnAnalisis.Location = new Point(59, 376);
            btnAnalisis.Name = "btnAnalisis";
            btnAnalisis.Size = new Size(240, 51);
            btnAnalisis.TabIndex = 8;
            btnAnalisis.Text = "Análisis de sectores ATC";
            btnAnalisis.UseVisualStyleBackColor = true;
            btnAnalisis.Click += btnAnalisis_Click;
            // 
            // btnAuditoria
            // 
            btnAuditoria.Font = new Font("SimHei", 10F);
            btnAuditoria.Location = new Point(59, 309);
            btnAuditoria.Name = "btnAuditoria";
            btnAuditoria.Size = new Size(240, 38);
            btnAuditoria.TabIndex = 9;
            btnAuditoria.Text = "Informe Pre-Vuelo";
            btnAuditoria.UseVisualStyleBackColor = true;
            btnAuditoria.Click += btnAuditoria_Click;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.BackColor = SystemColors.ActiveCaptionText;
            btnCerrarSesion.Font = new Font("SimHei", 10F);
            btnCerrarSesion.ForeColor = SystemColors.ControlLightLight;
            btnCerrarSesion.Location = new Point(667, 458);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(181, 34);
            btnCerrarSesion.TabIndex = 10;
            btnCerrarSesion.Text = "CERRAR SESIÓN";
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(16, 22, 32);
            panel5.Controls.Add(panel2);
            panel5.Controls.Add(btnCerrarSesion);
            panel5.Controls.Add(lblTituloPrincipal);
            panel5.Controls.Add(btnAuditoria);
            panel5.Controls.Add(lblSubstitulo);
            panel5.Controls.Add(btnAnalisis);
            panel5.Controls.Add(lblAvionDecorativo);
            panel5.Controls.Add(panel4);
            panel5.Controls.Add(panel1);
            panel5.Controls.Add(panel3);
            panel5.Font = new Font("SimHei", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel5.Location = new Point(43, 59);
            panel5.Margin = new Padding(2, 2, 2, 2);
            panel5.Name = "panel5";
            panel5.Size = new Size(887, 516);
            panel5.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(996, 632);
            Controls.Add(panel5);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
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
        private Button btnAnalisis;
        private Button btnAuditoria;
        private Label lblValorVuelos;
        private Label lblVuelosCargados;
        private Label lblValorDistancia;
        private Label label1;
        private Label lblValorCiclo;
        private Label lblTiempoCiclo;
        private Button btnCerrarSesion;
        private Panel panel5;
    }
}
