namespace SmartManager.Presentation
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
            cmbCategorias = new ComboBox();
            lblCategorias = new Label();
            cmbProductos = new ComboBox();
            lblProductos = new Label();
            lblVendedores = new Label();
            cmbVendedores = new ComboBox();
            txtNombreCliente = new TextBox();
            label1 = new Label();
            txtCorreoCliente = new ComboBox();
            label2 = new Label();
            nudCantidad = new NumericUpDown();
            label3 = new Label();
            dataGridView1 = new DataGridView();
            label4 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // cmbCategorias
            // 
            cmbCategorias.BackColor = Color.DarkOrange;
            cmbCategorias.FormattingEnabled = true;
            cmbCategorias.Location = new Point(43, 43);
            cmbCategorias.Margin = new Padding(6, 4, 6, 4);
            cmbCategorias.Name = "cmbCategorias";
            cmbCategorias.Size = new Size(218, 27);
            cmbCategorias.TabIndex = 0;
            cmbCategorias.Move += comboBox1_Move;
            // 
            // lblCategorias
            // 
            lblCategorias.AutoSize = true;
            lblCategorias.Location = new Point(43, 20);
            lblCategorias.Margin = new Padding(6, 0, 6, 0);
            lblCategorias.Name = "lblCategorias";
            lblCategorias.Size = new Size(101, 19);
            lblCategorias.TabIndex = 1;
            lblCategorias.Text = "Categorias";
            lblCategorias.Click += label1_Click;
            // 
            // cmbProductos
            // 
            cmbProductos.BackColor = Color.DarkOrange;
            cmbProductos.FormattingEnabled = true;
            cmbProductos.Location = new Point(43, 115);
            cmbProductos.Margin = new Padding(6, 4, 6, 4);
            cmbProductos.Name = "cmbProductos";
            cmbProductos.Size = new Size(218, 27);
            cmbProductos.TabIndex = 2;
            // 
            // lblProductos
            // 
            lblProductos.AutoSize = true;
            lblProductos.Location = new Point(43, 92);
            lblProductos.Margin = new Padding(6, 0, 6, 0);
            lblProductos.Name = "lblProductos";
            lblProductos.Size = new Size(95, 19);
            lblProductos.TabIndex = 3;
            lblProductos.Text = "Productos";
            lblProductos.Click += label2_Click;
            // 
            // lblVendedores
            // 
            lblVendedores.AutoSize = true;
            lblVendedores.Location = new Point(43, 166);
            lblVendedores.Margin = new Padding(6, 0, 6, 0);
            lblVendedores.Name = "lblVendedores";
            lblVendedores.Size = new Size(91, 19);
            lblVendedores.TabIndex = 4;
            lblVendedores.Text = "Vendedor";
            lblVendedores.Click += label1_Click_1;
            // 
            // cmbVendedores
            // 
            cmbVendedores.BackColor = Color.DarkOrange;
            cmbVendedores.FormattingEnabled = true;
            cmbVendedores.Location = new Point(43, 189);
            cmbVendedores.Margin = new Padding(6, 4, 6, 4);
            cmbVendedores.Name = "cmbVendedores";
            cmbVendedores.Size = new Size(218, 27);
            cmbVendedores.TabIndex = 5;
            // 
            // txtNombreCliente
            // 
            txtNombreCliente.Location = new Point(44, 250);
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.Size = new Size(217, 26);
            txtNombreCliente.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(47, 228);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new Size(364, 19);
            label1.TabIndex = 7;
            label1.Text = "Primer nombre del cliente  (nuevo cliente)";
            label1.Click += label1_Click_2;
            // 
            // txtCorreoCliente
            // 
            txtCorreoCliente.BackColor = Color.DarkOrange;
            txtCorreoCliente.FormattingEnabled = true;
            txtCorreoCliente.Location = new Point(43, 309);
            txtCorreoCliente.Margin = new Padding(6, 4, 6, 4);
            txtCorreoCliente.Name = "txtCorreoCliente";
            txtCorreoCliente.Size = new Size(218, 27);
            txtCorreoCliente.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 286);
            label2.Margin = new Padding(6, 0, 6, 0);
            label2.Name = "label2";
            label2.Size = new Size(325, 19);
            label2.TabIndex = 9;
            label2.Text = "Seleccionar cliente (cliente existente)";
            label2.Click += label2_Click_1;
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(281, 115);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(120, 26);
            nudCantidad.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(281, 92);
            label3.Margin = new Padding(6, 0, 6, 0);
            label3.Name = "label3";
            label3.Size = new Size(177, 19);
            label3.TabIndex = 12;
            label3.Text = "Cantidad a comprar";
            label3.Click += label3_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(600, 43);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(745, 448);
            dataGridView1.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(600, 21);
            label4.Margin = new Padding(6, 0, 6, 0);
            label4.Name = "label4";
            label4.Size = new Size(58, 19);
            label4.TabIndex = 14;
            label4.Text = "Venta";
            label4.Click += label4_Click;
            // 
            // button1
            // 
            button1.Location = new Point(35, 381);
            button1.Name = "button1";
            button1.Size = new Size(94, 23);
            button1.TabIndex = 15;
            button1.Text = "Guardar";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(35, 410);
            button2.Name = "button2";
            button2.Size = new Size(99, 23);
            button2.TabIndex = 16;
            button2.Text = "Eliminar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(35, 439);
            button3.Name = "button3";
            button3.Size = new Size(103, 23);
            button3.TabIndex = 17;
            button3.Text = "Actualizar";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(35, 468);
            button4.Name = "button4";
            button4.Size = new Size(77, 23);
            button4.TabIndex = 18;
            button4.Text = "Buscar";
            button4.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            ClientSize = new Size(1480, 639);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(dataGridView1);
            Controls.Add(label3);
            Controls.Add(nudCantidad);
            Controls.Add(label2);
            Controls.Add(txtCorreoCliente);
            Controls.Add(label1);
            Controls.Add(txtNombreCliente);
            Controls.Add(cmbVendedores);
            Controls.Add(lblVendedores);
            Controls.Add(lblProductos);
            Controls.Add(cmbProductos);
            Controls.Add(lblCategorias);
            Controls.Add(cmbCategorias);
            Font = new Font("DejaVu Serif", 12F);
            Margin = new Padding(6, 4, 6, 4);
            Name = "Form1";
            Text = "SmartManager";
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCategorias;
        private Label lblCategorias;
        private ComboBox cmbProductos;
        private Label lblProductos;
        private Label lblVendedores;
        private ComboBox cmbVendedores;
        private TextBox txtNombreCliente;
        private Label label1;
        private ComboBox txtCorreoCliente;
        private Label label2;
        private NumericUpDown nudCantidad;
        private Label label3;
        private DataGridView dataGridView1;
        private Label label4;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
    }
}
