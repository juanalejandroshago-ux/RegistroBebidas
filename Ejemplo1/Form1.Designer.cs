namespace App3A.Cafeteria
{
    public partial class frmCafeteria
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
            groupBox1 = new GroupBox();
            rdbAlcohol = new RadioButton();
            btnAgregar = new Button();
            txtExtra = new TextBox();
            lblExtra = new Label();
            cmbTamano = new ComboBox();
            label3 = new Label();
            txtPrecio = new TextBox();
            label2 = new Label();
            txtNombre = new TextBox();
            label1 = new Label();
            rdbFrio = new RadioButton();
            rdbCaliente = new RadioButton();
            groupBox2 = new GroupBox();
            lblContador = new Label();
            label4 = new Label();
            txtListado = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Azure;
            groupBox1.Controls.Add(rdbAlcohol);
            groupBox1.Controls.Add(btnAgregar);
            groupBox1.Controls.Add(txtExtra);
            groupBox1.Controls.Add(lblExtra);
            groupBox1.Controls.Add(cmbTamano);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtPrecio);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(rdbFrio);
            groupBox1.Controls.Add(rdbCaliente);
            groupBox1.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 15);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(393, 760);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "REGISTRO DE BEBIDAS";
            // 
            // rdbAlcohol
            // 
            rdbAlcohol.AutoSize = true;
            rdbAlcohol.Font = new Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbAlcohol.ForeColor = SystemColors.HotTrack;
            rdbAlcohol.Location = new Point(96, 100);
            rdbAlcohol.Name = "rdbAlcohol";
            rdbAlcohol.Size = new Size(178, 24);
            rdbAlcohol.TabIndex = 2;
            rdbAlcohol.TabStop = true;
            rdbAlcohol.Text = "Bebida alcoholica";
            rdbAlcohol.UseVisualStyleBackColor = true;
            rdbAlcohol.CheckedChanged += rdbAlcohol_CheckedChanged;
            // 
            // btnAgregar
            // 
            btnAgregar.ForeColor = SystemColors.HotTrack;
            btnAgregar.Location = new Point(118, 655);
            btnAgregar.Margin = new Padding(3, 4, 3, 4);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(131, 74);
            btnAgregar.TabIndex = 10;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtExtra
            // 
            txtExtra.Location = new Point(11, 567);
            txtExtra.Margin = new Padding(3, 4, 3, 4);
            txtExtra.Name = "txtExtra";
            txtExtra.Size = new Size(360, 34);
            txtExtra.TabIndex = 9;
            // 
            // lblExtra
            // 
            lblExtra.AutoSize = true;
            lblExtra.ForeColor = SystemColors.HotTrack;
            lblExtra.Location = new Point(11, 525);
            lblExtra.Name = "lblExtra";
            lblExtra.Size = new Size(158, 27);
            lblExtra.TabIndex = 8;
            lblExtra.Text = "Temperatura";
            // 
            // cmbTamano
            // 
            cmbTamano.FormattingEnabled = true;
            cmbTamano.Items.AddRange(new object[] { "Chico", "Mediano", "Grande" });
            cmbTamano.Location = new Point(11, 449);
            cmbTamano.Margin = new Padding(3, 4, 3, 4);
            cmbTamano.Name = "cmbTamano";
            cmbTamano.Size = new Size(360, 35);
            cmbTamano.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.HotTrack;
            label3.Location = new Point(11, 403);
            label3.Name = "label3";
            label3.Size = new Size(102, 27);
            label3.TabIndex = 6;
            label3.Text = "Tamaño";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(11, 334);
            txtPrecio.Margin = new Padding(3, 4, 3, 4);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(360, 34);
            txtPrecio.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.HotTrack;
            label2.Location = new Point(11, 290);
            label2.Name = "label2";
            label2.Size = new Size(85, 27);
            label2.TabIndex = 4;
            label2.Text = "Precio";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(15, 239);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(360, 34);
            txtNombre.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.HotTrack;
            label1.Location = new Point(15, 197);
            label1.Name = "label1";
            label1.Size = new Size(101, 27);
            label1.TabIndex = 2;
            label1.Text = "Nombre";
            // 
            // rdbFrio
            // 
            rdbFrio.AutoSize = true;
            rdbFrio.Font = new Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbFrio.ForeColor = SystemColors.HotTrack;
            rdbFrio.Location = new Point(224, 69);
            rdbFrio.Margin = new Padding(3, 4, 3, 4);
            rdbFrio.Name = "rdbFrio";
            rdbFrio.Size = new Size(143, 24);
            rdbFrio.TabIndex = 1;
            rdbFrio.TabStop = true;
            rdbFrio.Text = "Bebidas Frias";
            rdbFrio.UseVisualStyleBackColor = true;
            rdbFrio.CheckedChanged += rdbFrio_CheckedChanged;
            // 
            // rdbCaliente
            // 
            rdbCaliente.AutoSize = true;
            rdbCaliente.Font = new Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbCaliente.ForeColor = SystemColors.HotTrack;
            rdbCaliente.Location = new Point(6, 69);
            rdbCaliente.Margin = new Padding(3, 4, 3, 4);
            rdbCaliente.Name = "rdbCaliente";
            rdbCaliente.Size = new Size(180, 24);
            rdbCaliente.TabIndex = 0;
            rdbCaliente.TabStop = true;
            rdbCaliente.Text = "Bebidas Calientes";
            rdbCaliente.UseVisualStyleBackColor = true;
            rdbCaliente.CheckedChanged += rdbCaliente_CheckedChanged;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Azure;
            groupBox2.Controls.Add(lblContador);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(txtListado);
            groupBox2.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(428, 15);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(450, 761);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "BEBIDAS REGISTRADAS";
            // 
            // lblContador
            // 
            lblContador.AutoSize = true;
            lblContador.ForeColor = SystemColors.Highlight;
            lblContador.Location = new Point(30, 433);
            lblContador.Name = "lblContador";
            lblContador.Size = new Size(254, 27);
            lblContador.TabIndex = 2;
            lblContador.Text = "0 bebidas registradas";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.HotTrack;
            label4.Location = new Point(18, 385);
            label4.Name = "label4";
            label4.Size = new Size(154, 27);
            label4.TabIndex = 1;
            label4.Text = "Descripcion:";
            // 
            // txtListado
            // 
            txtListado.BackColor = Color.AliceBlue;
            txtListado.Location = new Point(6, 34);
            txtListado.Multiline = true;
            txtListado.Name = "txtListado";
            txtListado.ReadOnly = true;
            txtListado.ScrollBars = ScrollBars.Vertical;
            txtListado.Size = new Size(438, 319);
            txtListado.TabIndex = 0;
            // 
            // frmCafeteria
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(890, 790);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmCafeteria";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro de bebidas";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdbCaliente;
        private System.Windows.Forms.RadioButton rdbFrio;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbTamano;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.TextBox txtExtra;
        private System.Windows.Forms.Label lblExtra;
        private System.Windows.Forms.GroupBox groupBox2;
        private RadioButton rdbAlcohol;
        private Label label4;
        private TextBox txtListado;
        private Label lblContador;
    }
}