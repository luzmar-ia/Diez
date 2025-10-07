namespace Diez.QUINTO
{
    partial class Form1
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
            btnAgregarProducto = new Button();
            btnVerInventario = new Button();
            button1 = new Button();
            listHerramientas = new ListBox();
            listPintura = new ListBox();
            listElectricos = new ListBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            lblTotal = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.LightGreen;
            label1.Location = new Point(411, 67);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Showcard Gothic", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(321, 59);
            label2.TabIndex = 1;
            label2.Text = "CATEGORIAS:";
            // 
            // btnAgregarProducto
            // 
            btnAgregarProducto.BackColor = Color.LightGreen;
            btnAgregarProducto.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregarProducto.Location = new Point(276, 387);
            btnAgregarProducto.Name = "btnAgregarProducto";
            btnAgregarProducto.Size = new Size(135, 37);
            btnAgregarProducto.TabIndex = 15;
            btnAgregarProducto.Text = "AGREGAR";
            btnAgregarProducto.UseVisualStyleBackColor = false;
            btnAgregarProducto.Click += btnAgregarProducto_Click;
            // 
            // btnVerInventario
            // 
            btnVerInventario.BackColor = Color.LightGreen;
            btnVerInventario.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerInventario.Location = new Point(32, 387);
            btnVerInventario.Name = "btnVerInventario";
            btnVerInventario.Size = new Size(135, 37);
            btnVerInventario.TabIndex = 16;
            btnVerInventario.Text = "INVENTARIO";
            btnVerInventario.UseVisualStyleBackColor = false;
            btnVerInventario.Click += btnVerInventario_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.LightGreen;
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(514, 387);
            button1.Name = "button1";
            button1.Size = new Size(135, 37);
            button1.TabIndex = 17;
            button1.Text = "SALIR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // listHerramientas
            // 
            listHerramientas.BackColor = Color.LightGreen;
            listHerramientas.Font = new Font("Segoe UI", 12F);
            listHerramientas.FormattingEnabled = true;
            listHerramientas.ItemHeight = 28;
            listHerramientas.Location = new Point(33, 141);
            listHerramientas.Name = "listHerramientas";
            listHerramientas.Size = new Size(173, 200);
            listHerramientas.TabIndex = 18;
            // 
            // listPintura
            // 
            listPintura.BackColor = Color.LightGreen;
            listPintura.Font = new Font("Segoe UI", 12F);
            listPintura.FormattingEnabled = true;
            listPintura.ItemHeight = 28;
            listPintura.Location = new Point(252, 141);
            listPintura.Name = "listPintura";
            listPintura.Size = new Size(173, 200);
            listPintura.TabIndex = 19;
            // 
            // listElectricos
            // 
            listElectricos.BackColor = Color.LightGreen;
            listElectricos.Font = new Font("Segoe UI", 12F);
            listElectricos.FormattingEnabled = true;
            listElectricos.ItemHeight = 28;
            listElectricos.Location = new Point(477, 141);
            listElectricos.Name = "listElectricos";
            listElectricos.Size = new Size(173, 200);
            listElectricos.TabIndex = 20;
            listElectricos.SelectedIndexChanged += listBox3_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(32, 113);
            label3.Name = "label3";
            label3.Size = new Size(204, 25);
            label3.TabIndex = 21;
            label3.Text = "HERRAMIENTAS:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(252, 113);
            label4.Name = "label4";
            label4.Size = new Size(125, 25);
            label4.TabIndex = 22;
            label4.Text = "PINTURA:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(477, 113);
            label5.Name = "label5";
            label5.Size = new Size(161, 25);
            label5.TabIndex = 23;
            label5.Text = "ELECTRICOS:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(33, 459);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(94, 25);
            lblTotal.TabIndex = 24;
            lblTotal.Text = "TOTAL:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaGreen;
            ClientSize = new Size(734, 507);
            Controls.Add(lblTotal);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(listElectricos);
            Controls.Add(listPintura);
            Controls.Add(listHerramientas);
            Controls.Add(button1);
            Controls.Add(btnVerInventario);
            Controls.Add(btnAgregarProducto);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnAgregarProducto;
        private Button btnVerInventario;
        private Button button1;
        private ListBox listHerramientas;
        private ListBox listPintura;
        private ListBox listElectricos;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lblTotal;
    }
}