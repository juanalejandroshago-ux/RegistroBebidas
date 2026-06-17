namespace Ejemplo1
{
    partial class MaquinaExpendedora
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
            cmbProductos = new ComboBox();
            lblProductos = new Label();
            lblNombre = new Label();
            lblPrecio = new Label();
            lblStock = new Label();
            nudCantidad = new NumericUpDown();
            label1 = new Label();
            btnComprar = new Button();
            txtHistorial = new TextBox();
            label5 = new Label();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // cmbProductos
            // 
            cmbProductos.FormattingEnabled = true;
            cmbProductos.Items.AddRange(new object[] { "" });
            cmbProductos.Location = new Point(239, 44);
            cmbProductos.Name = "cmbProductos";
            cmbProductos.Size = new Size(225, 28);
            cmbProductos.TabIndex = 0;
            cmbProductos.SelectedIndexChanged += cmbProductos_SelectedIndexChanged;
            // 
            // lblProductos
            // 
            lblProductos.AutoSize = true;
            lblProductos.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProductos.Location = new Point(67, 44);
            lblProductos.Name = "lblProductos";
            lblProductos.Size = new Size(134, 27);
            lblProductos.TabIndex = 1;
            lblProductos.Text = "Productos:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(67, 99);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(10, 23);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "\r\n";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrecio.Location = new Point(77, 156);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(0, 23);
            lblPrecio.TabIndex = 3;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStock.Location = new Point(77, 209);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(0, 23);
            lblStock.TabIndex = 4;
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(239, 250);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(65, 27);
            nudCantidad.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(96, 250);
            label1.Name = "label1";
            label1.Size = new Size(105, 23);
            label1.TabIndex = 6;
            label1.Text = "Cantidad:";
            // 
            // btnComprar
            // 
            btnComprar.BackColor = SystemColors.Window;
            btnComprar.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnComprar.ForeColor = Color.Black;
            btnComprar.Location = new Point(455, 156);
            btnComprar.Name = "btnComprar";
            btnComprar.Size = new Size(125, 43);
            btnComprar.TabIndex = 10;
            btnComprar.Text = "Comprar";
            btnComprar.UseVisualStyleBackColor = false;
            btnComprar.Click += btnComprar_Click;
            // 
            // txtHistorial
            // 
            txtHistorial.Location = new Point(77, 324);
            txtHistorial.Multiline = true;
            txtHistorial.Name = "txtHistorial";
            txtHistorial.ScrollBars = ScrollBars.Vertical;
            txtHistorial.Size = new Size(372, 114);
            txtHistorial.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(96, 295);
            label5.Name = "label5";
            label5.Size = new Size(91, 23);
            label5.TabIndex = 12;
            label5.Text = "Historial";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(437, 324);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 23);
            lblTotal.TabIndex = 14;
            // 
            // MaquinaExpendedora
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTotal);
            Controls.Add(label5);
            Controls.Add(txtHistorial);
            Controls.Add(btnComprar);
            Controls.Add(label1);
            Controls.Add(nudCantidad);
            Controls.Add(lblStock);
            Controls.Add(lblPrecio);
            Controls.Add(lblNombre);
            Controls.Add(lblProductos);
            Controls.Add(cmbProductos);
            Name = "MaquinaExpendedora";
            Text = "MaquinaExpendedora";
            Load += MaquinaExpendedora_Load;
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbProductos;
        private Label lblProductos;
        private Label lblNombre;
        private Label lblPrecio;
        private Label lblStock;
        private NumericUpDown nudCantidad;
        private Label label1;
        private Button btnComprar;
        private TextBox txtHistorial;
        private Label label5;
        private Label lblTotal;
    }
}