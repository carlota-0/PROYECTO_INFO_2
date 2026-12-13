namespace InterfazGrafica
{
    partial class FormListaVuelos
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
            dgvLista = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Compañía = new DataGridViewTextBoxColumn();
            Velocidad = new DataGridViewTextBoxColumn();
            actual = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvLista).BeginInit();
            SuspendLayout();
            // 
            // dgvLista
            // 
            dgvLista.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLista.Columns.AddRange(new DataGridViewColumn[] { ID, Compañía, Velocidad, actual, Column1, Column2 });
            dgvLista.Location = new Point(57, 55);
            dgvLista.Margin = new Padding(2, 1, 2, 1);
            dgvLista.Name = "dgvLista";
            dgvLista.RowHeadersWidth = 82;
            dgvLista.Size = new Size(1469, 400);
            dgvLista.TabIndex = 0;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.MinimumWidth = 10;
            ID.Name = "ID";
            ID.Width = 200;
            // 
            // Compañía
            // 
            Compañía.HeaderText = "Compañía";
            Compañía.MinimumWidth = 10;
            Compañía.Name = "Compañía";
            Compañía.Width = 200;
            // 
            // Velocidad
            // 
            Velocidad.HeaderText = "Velocidad";
            Velocidad.MinimumWidth = 10;
            Velocidad.Name = "Velocidad";
            Velocidad.Width = 200;
            // 
            // actual
            // 
            actual.HeaderText = "Posición Actual";
            actual.MinimumWidth = 10;
            actual.Name = "actual";
            actual.Width = 200;
            // 
            // Column1
            // 
            Column1.HeaderText = "Teléfono";
            Column1.MinimumWidth = 10;
            Column1.Name = "Column1";
            Column1.Width = 200;
            // 
            // Column2
            // 
            Column2.HeaderText = "Email";
            Column2.MinimumWidth = 10;
            Column2.Name = "Column2";
            Column2.Width = 200;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(498, 25);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(79, 29);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "label1";
            // 
            // FormListaVuelos
            // 
            AutoScaleDimensions = new SizeF(14F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(1622, 647);
            Controls.Add(lblTotal);
            Controls.Add(dgvLista);
            Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(2, 1, 2, 1);
            Name = "FormListaVuelos";
            Text = "Lista de vuelos";
            Load += FormListaVuelos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLista).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvLista;
        private Label lblTotal;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Compañía;
        private DataGridViewTextBoxColumn Velocidad;
        private DataGridViewTextBoxColumn actual;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
    }
}