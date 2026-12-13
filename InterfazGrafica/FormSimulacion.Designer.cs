using System.Drawing;
using System.Windows.Forms;

namespace InterfazGrafica
{
    partial class FormSimulacion
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelEspacioAereo = new Panel();
            btnMover = new Button();
            btnReiniciar = new Button();
            btnAuto = new Button();
            btnDetener = new Button();
            timerSimulador = new System.Windows.Forms.Timer(components);
            lblEstadoAlarma = new Label();
            btnAplicarVel = new Button();
            btnPredecir = new Button();
            btnDeshacer = new Button();
            btnGuardar = new Button();
            btnListaVuelos = new Button();
            groupBox1 = new GroupBox();
            cmbWaypoint = new ComboBox();
            txtGrados = new TextBox();
            btnAplicarRumbo = new Button();
            rbWaypoint = new RadioButton();
            rbGrados = new RadioButton();
            cmbAvionRumbo = new ComboBox();
            btnGuardarCambiosVuelo = new Button();
            btnCompanias = new Button();
            label1 = new Label();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            label2 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // panelEspacioAereo
            // 
            panelEspacioAereo.BackColor = Color.Black;
            panelEspacioAereo.BorderStyle = BorderStyle.Fixed3D;
            panelEspacioAereo.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold);
            panelEspacioAereo.Location = new Point(27, 98);
            panelEspacioAereo.Name = "panelEspacioAereo";
            panelEspacioAereo.Size = new Size(1009, 580);
            panelEspacioAereo.TabIndex = 1;
            panelEspacioAereo.Paint += panelEspacioAereo_Paint;
            // 
            // btnMover
            // 
            btnMover.BackColor = SystemColors.ControlLightLight;
            btnMover.ForeColor = Color.Black;
            btnMover.Location = new Point(435, 46);
            btnMover.Name = "btnMover";
            btnMover.Size = new Size(177, 93);
            btnMover.TabIndex = 0;
            btnMover.Text = "⏭\r\nAvanzar Ciclo";
            btnMover.UseVisualStyleBackColor = false;
            btnMover.Click += btnMover_Click;
            // 
            // btnReiniciar
            // 
            btnReiniciar.BackColor = SystemColors.ControlLightLight;
            btnReiniciar.ForeColor = Color.Black;
            btnReiniciar.Location = new Point(835, 44);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(171, 95);
            btnReiniciar.TabIndex = 0;
            btnReiniciar.Text = "↻\r\nReiniciar";
            btnReiniciar.UseVisualStyleBackColor = false;
            btnReiniciar.Click += btnReiniciar_Click;
            // 
            // btnAuto
            // 
            btnAuto.ForeColor = Color.Black;
            btnAuto.Location = new Point(26, 44);
            btnAuto.Name = "btnAuto";
            btnAuto.Size = new Size(171, 95);
            btnAuto.TabIndex = 2;
            btnAuto.Text = "▶\r\nAutomático\r\n";
            btnAuto.UseVisualStyleBackColor = true;
            btnAuto.Click += btnAuto_Click;
            // 
            // btnDetener
            // 
            btnDetener.Enabled = false;
            btnDetener.ForeColor = Color.Black;
            btnDetener.Location = new Point(231, 46);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(171, 93);
            btnDetener.TabIndex = 3;
            btnDetener.Text = "Ⅱ\r\nDetener";
            btnDetener.UseVisualStyleBackColor = true;
            btnDetener.Click += btnDetener_Click;
            // 
            // timerSimulador
            // 
            timerSimulador.Interval = 500;
            timerSimulador.Tick += timerSimulador_Tick;
            // 
            // lblEstadoAlarma
            // 
            lblEstadoAlarma.BackColor = Color.Green;
            lblEstadoAlarma.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold);
            lblEstadoAlarma.ForeColor = Color.White;
            lblEstadoAlarma.Location = new Point(27, 698);
            lblEstadoAlarma.Name = "lblEstadoAlarma";
            lblEstadoAlarma.Size = new Size(1009, 61);
            lblEstadoAlarma.TabIndex = 0;
            lblEstadoAlarma.Text = "ESTADO: SECTOR SEGURO";
            lblEstadoAlarma.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAplicarVel
            // 
            btnAplicarVel.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold);
            btnAplicarVel.ForeColor = SystemColors.ActiveCaptionText;
            btnAplicarVel.Location = new Point(31, 159);
            btnAplicarVel.Name = "btnAplicarVel";
            btnAplicarVel.Size = new Size(299, 41);
            btnAplicarVel.TabIndex = 4;
            btnAplicarVel.Text = "⇄ Cambiar velocidades";
            btnAplicarVel.UseVisualStyleBackColor = true;
            btnAplicarVel.Click += btnAplicarVel_Click;
            // 
            // btnPredecir
            // 
            btnPredecir.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold);
            btnPredecir.ForeColor = SystemColors.ActiveCaptionText;
            btnPredecir.Location = new Point(31, 221);
            btnPredecir.Name = "btnPredecir";
            btnPredecir.Size = new Size(299, 41);
            btnPredecir.TabIndex = 5;
            btnPredecir.Text = "⚠ Predecir Conflicto";
            btnPredecir.UseVisualStyleBackColor = true;
            btnPredecir.Click += btnPredecir_Click;
            // 
            // btnDeshacer
            // 
            btnDeshacer.ForeColor = Color.Black;
            btnDeshacer.Location = new Point(636, 46);
            btnDeshacer.Name = "btnDeshacer";
            btnDeshacer.Size = new Size(170, 93);
            btnDeshacer.TabIndex = 6;
            btnDeshacer.Text = "↶\r\nDeshacer";
            btnDeshacer.UseVisualStyleBackColor = true;
            btnDeshacer.Click += btn_Deshacer_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold);
            btnGuardar.ForeColor = SystemColors.ActiveCaptionText;
            btnGuardar.Location = new Point(31, 51);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(299, 58);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar Simulación Actual ";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnListaVuelos
            // 
            btnListaVuelos.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold);
            btnListaVuelos.ForeColor = SystemColors.ActiveCaptionText;
            btnListaVuelos.Location = new Point(31, 41);
            btnListaVuelos.Name = "btnListaVuelos";
            btnListaVuelos.Size = new Size(299, 41);
            btnListaVuelos.TabIndex = 8;
            btnListaVuelos.Text = "☰ Lista de Vuelos";
            btnListaVuelos.UseVisualStyleBackColor = true;
            btnListaVuelos.Click += btnListaVuelos_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(21, 31, 43);
            groupBox1.Controls.Add(cmbWaypoint);
            groupBox1.Controls.Add(txtGrados);
            groupBox1.Controls.Add(btnAplicarRumbo);
            groupBox1.Controls.Add(rbWaypoint);
            groupBox1.Controls.Add(rbGrados);
            groupBox1.Controls.Add(cmbAvionRumbo);
            groupBox1.Font = new Font("SimHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = SystemColors.ControlLightLight;
            groupBox1.Location = new Point(1073, 400);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(363, 328);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Rumbo en Pausa";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // cmbWaypoint
            // 
            cmbWaypoint.FormattingEnabled = true;
            cmbWaypoint.Location = new Point(188, 180);
            cmbWaypoint.Name = "cmbWaypoint";
            cmbWaypoint.Size = new Size(128, 28);
            cmbWaypoint.TabIndex = 5;
            // 
            // txtGrados
            // 
            txtGrados.Location = new Point(188, 130);
            txtGrados.Name = "txtGrados";
            txtGrados.Size = new Size(128, 30);
            txtGrados.TabIndex = 4;
            // 
            // btnAplicarRumbo
            // 
            btnAplicarRumbo.ForeColor = SystemColors.ActiveCaptionText;
            btnAplicarRumbo.Location = new Point(41, 252);
            btnAplicarRumbo.Name = "btnAplicarRumbo";
            btnAplicarRumbo.Size = new Size(262, 56);
            btnAplicarRumbo.TabIndex = 3;
            btnAplicarRumbo.Text = "Aplicar Rumbo";
            btnAplicarRumbo.UseVisualStyleBackColor = true;
            btnAplicarRumbo.Click += btnAplicarRumbo_Click;
            // 
            // rbWaypoint
            // 
            rbWaypoint.AutoSize = true;
            rbWaypoint.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbWaypoint.Location = new Point(28, 184);
            rbWaypoint.Name = "rbWaypoint";
            rbWaypoint.Size = new Size(117, 26);
            rbWaypoint.TabIndex = 2;
            rbWaypoint.TabStop = true;
            rbWaypoint.Text = "WayPoint:";
            rbWaypoint.UseVisualStyleBackColor = true;
            // 
            // rbGrados
            // 
            rbGrados.AutoSize = true;
            rbGrados.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbGrados.Location = new Point(28, 130);
            rbGrados.Name = "rbGrados";
            rbGrados.Size = new Size(99, 26);
            rbGrados.TabIndex = 1;
            rbGrados.TabStop = true;
            rbGrados.Text = "Grados:";
            rbGrados.UseVisualStyleBackColor = true;
            rbGrados.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // cmbAvionRumbo
            // 
            cmbAvionRumbo.FormattingEnabled = true;
            cmbAvionRumbo.Location = new Point(28, 54);
            cmbAvionRumbo.Name = "cmbAvionRumbo";
            cmbAvionRumbo.Size = new Size(288, 28);
            cmbAvionRumbo.TabIndex = 0;
            // 
            // btnGuardarCambiosVuelo
            // 
            btnGuardarCambiosVuelo.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold);
            btnGuardarCambiosVuelo.ForeColor = SystemColors.ActiveCaptionText;
            btnGuardarCambiosVuelo.Location = new Point(31, 130);
            btnGuardarCambiosVuelo.Name = "btnGuardarCambiosVuelo";
            btnGuardarCambiosVuelo.Size = new Size(299, 58);
            btnGuardarCambiosVuelo.TabIndex = 10;
            btnGuardarCambiosVuelo.Text = "Exportar cambios de vuelo";
            btnGuardarCambiosVuelo.UseVisualStyleBackColor = true;
            btnGuardarCambiosVuelo.Click += btnGuardarCambiosVuelo_Click;
            // 
            // btnCompanias
            // 
            btnCompanias.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold);
            btnCompanias.ForeColor = SystemColors.ActiveCaptionText;
            btnCompanias.Location = new Point(31, 99);
            btnCompanias.Name = "btnCompanias";
            btnCompanias.Size = new Size(299, 41);
            btnCompanias.TabIndex = 11;
            btnCompanias.Text = "✈ Compañias";
            btnCompanias.UseVisualStyleBackColor = true;
            btnCompanias.Click += btnCompanias_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaptionText;
            label1.Font = new Font("SimHei", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(224, 224, 224);
            label1.Location = new Point(388, 20);
            label1.Name = "label1";
            label1.Size = new Size(333, 22);
            label1.TabIndex = 12;
            label1.Text = "      🌍 DECONFLICTING TOOL";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(21, 31, 43);
            groupBox2.Controls.Add(btnAuto);
            groupBox2.Controls.Add(btnDetener);
            groupBox2.Controls.Add(btnMover);
            groupBox2.Controls.Add(btnDeshacer);
            groupBox2.Controls.Add(btnReiniciar);
            groupBox2.Font = new Font("SimHei", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.White;
            groupBox2.Location = new Point(18, 784);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1027, 170);
            groupBox2.TabIndex = 13;
            groupBox2.TabStop = false;
            groupBox2.Text = "Control de simulación";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.FromArgb(21, 31, 43);
            groupBox3.Controls.Add(btnListaVuelos);
            groupBox3.Controls.Add(btnCompanias);
            groupBox3.Controls.Add(btnAplicarVel);
            groupBox3.Controls.Add(btnPredecir);
            groupBox3.Font = new Font("SimHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.White;
            groupBox3.Location = new Point(1073, 82);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(363, 298);
            groupBox3.TabIndex = 14;
            groupBox3.TabStop = false;
            groupBox3.Text = "Gestión de vuelos";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // groupBox4
            // 
            groupBox4.BackColor = Color.FromArgb(21, 31, 43);
            groupBox4.Controls.Add(btnGuardar);
            groupBox4.Controls.Add(btnGuardarCambiosVuelo);
            groupBox4.Font = new Font("SimHei", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.ForeColor = Color.White;
            groupBox4.Location = new Point(1070, 743);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(366, 211);
            groupBox4.TabIndex = 15;
            groupBox4.TabStop = false;
            groupBox4.Text = "Archivos";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaptionText;
            label2.Font = new Font("SimHei", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(224, 224, 224);
            label2.Location = new Point(471, 59);
            label2.Name = "label2";
            label2.Size = new Size(268, 16);
            label2.TabIndex = 16;
            label2.Text = "Air Traffic Management System";
            // 
            // FormSimulacion
            // 
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(1541, 973);
            Controls.Add(label2);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Controls.Add(lblEstadoAlarma);
            Controls.Add(panelEspacioAereo);
            Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "FormSimulacion";
            Text = "Simulación del Espacio Aéreo";
            FormClosing += FormSimulacion_FormClosing;
            Load += FormSimulacion_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelEspacioAereo;
        private Button btnMover;
        private Button btnReiniciar;
        private Button btnAuto;
        private Button btnDetener;
        private System.Windows.Forms.Timer timerSimulador;
        private Label lblEstadoAlarma;
        private Button btnAplicarVel;
        private Button btnPredecir;
        private Button btnDeshacer;
        private Button btnGuardar;
        private Button btnListaVuelos;
        private GroupBox groupBox1;
        private Button btnAplicarRumbo;
        private RadioButton rbWaypoint;
        private RadioButton rbGrados;
        private ComboBox cmbAvionRumbo;
        private TextBox txtGrados;
        private ComboBox cmbWaypoint;
        private Button btnGuardarCambiosVuelo;
        private Button btnCompanias;
        private Label label1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Label label2;
    }
}
