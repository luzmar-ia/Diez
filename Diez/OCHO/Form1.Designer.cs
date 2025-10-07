namespace Diez.OCHO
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
            textMesero = new TextBox();
            textNumero = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            comboEstado = new ComboBox();
            label4 = new Label();
            btnNuevoPedido = new Button();
            btnAgregarPlatillo = new Button();
            btnAgregarPedido = new Button();
            btnCerrarPedido = new Button();
            listPlatillos = new ListBox();
            listPedidos = new ListBox();
            btnGuardarPlatillo = new Button();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // textMesero
            // 
            textMesero.BackColor = Color.WhiteSmoke;
            textMesero.Location = new Point(126, 121);
            textMesero.Name = "textMesero";
            textMesero.Size = new Size(286, 27);
            textMesero.TabIndex = 11;
            // 
            // textNumero
            // 
            textNumero.BackColor = Color.WhiteSmoke;
            textNumero.Location = new Point(157, 78);
            textNumero.Name = "textNumero";
            textNumero.Size = new Size(255, 27);
            textNumero.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tw Cen MT", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(17, 121);
            label3.Name = "label3";
            label3.Size = new Size(103, 27);
            label3.TabIndex = 9;
            label3.Text = "MESERO: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tw Cen MT", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(17, 78);
            label2.Name = "label2";
            label2.Size = new Size(134, 27);
            label2.TabIndex = 8;
            label2.Text = "NO. PEDIDO:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tw Cen MT", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(341, 50);
            label1.TabIndex = 12;
            label1.Text = "“El Sabor Casero”";
            // 
            // comboEstado
            // 
            comboEstado.FormattingEnabled = true;
            comboEstado.Location = new Point(118, 168);
            comboEstado.Name = "comboEstado";
            comboEstado.Size = new Size(151, 28);
            comboEstado.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tw Cen MT", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(17, 169);
            label4.Name = "label4";
            label4.Size = new Size(95, 27);
            label4.TabIndex = 14;
            label4.Text = "ESTADO:";
            // 
            // btnNuevoPedido
            // 
            btnNuevoPedido.BackColor = Color.WhiteSmoke;
            btnNuevoPedido.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNuevoPedido.Location = new Point(87, 230);
            btnNuevoPedido.Name = "btnNuevoPedido";
            btnNuevoPedido.Size = new Size(225, 34);
            btnNuevoPedido.TabIndex = 15;
            btnNuevoPedido.Text = "NUEVO PEDIDO";
            btnNuevoPedido.UseVisualStyleBackColor = false;
            btnNuevoPedido.Click += btnNuevoPedido_Click;
            // 
            // btnAgregarPlatillo
            // 
            btnAgregarPlatillo.BackColor = Color.WhiteSmoke;
            btnAgregarPlatillo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAgregarPlatillo.Location = new Point(87, 279);
            btnAgregarPlatillo.Name = "btnAgregarPlatillo";
            btnAgregarPlatillo.Size = new Size(225, 34);
            btnAgregarPlatillo.TabIndex = 16;
            btnAgregarPlatillo.Text = "AGREGAR PLATILLO";
            btnAgregarPlatillo.UseVisualStyleBackColor = false;
            btnAgregarPlatillo.Click += btnAgregarPlatillo_Click;
            // 
            // btnAgregarPedido
            // 
            btnAgregarPedido.BackColor = Color.WhiteSmoke;
            btnAgregarPedido.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAgregarPedido.Location = new Point(87, 330);
            btnAgregarPedido.Name = "btnAgregarPedido";
            btnAgregarPedido.Size = new Size(225, 34);
            btnAgregarPedido.TabIndex = 17;
            btnAgregarPedido.Text = "AGREGAR PEDIDO";
            btnAgregarPedido.UseVisualStyleBackColor = false;
            btnAgregarPedido.Click += btnAgregarPedido_Click;
            // 
            // btnCerrarPedido
            // 
            btnCerrarPedido.BackColor = Color.WhiteSmoke;
            btnCerrarPedido.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCerrarPedido.Location = new Point(87, 382);
            btnCerrarPedido.Name = "btnCerrarPedido";
            btnCerrarPedido.Size = new Size(225, 34);
            btnCerrarPedido.TabIndex = 18;
            btnCerrarPedido.Text = "CERRAR PEDIDO";
            btnCerrarPedido.UseVisualStyleBackColor = false;
            btnCerrarPedido.Click += btnCerrarPedido_Click;
            // 
            // listPlatillos
            // 
            listPlatillos.BackColor = Color.WhiteSmoke;
            listPlatillos.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listPlatillos.FormattingEnabled = true;
            listPlatillos.ItemHeight = 28;
            listPlatillos.Location = new Point(450, 78);
            listPlatillos.Name = "listPlatillos";
            listPlatillos.Size = new Size(331, 340);
            listPlatillos.TabIndex = 19;
            // 
            // listPedidos
            // 
            listPedidos.BackColor = Color.WhiteSmoke;
            listPedidos.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listPedidos.FormattingEnabled = true;
            listPedidos.ItemHeight = 28;
            listPedidos.Location = new Point(826, 78);
            listPedidos.Name = "listPedidos";
            listPedidos.Size = new Size(393, 340);
            listPedidos.TabIndex = 20;
            // 
            // btnGuardarPlatillo
            // 
            btnGuardarPlatillo.BackColor = Color.WhiteSmoke;
            btnGuardarPlatillo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardarPlatillo.Location = new Point(1085, 441);
            btnGuardarPlatillo.Name = "btnGuardarPlatillo";
            btnGuardarPlatillo.Size = new Size(134, 34);
            btnGuardarPlatillo.TabIndex = 21;
            btnGuardarPlatillo.Text = "CERRAR";
            btnGuardarPlatillo.UseVisualStyleBackColor = false;
            btnGuardarPlatillo.Click += btnGuardarPlatillo_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tw Cen MT", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(451, 49);
            label5.Name = "label5";
            label5.Size = new Size(251, 27);
            label5.TabIndex = 22;
            label5.Text = "PLATILLOS AGREGADOS:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tw Cen MT", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(827, 49);
            label6.Name = "label6";
            label6.Size = new Size(228, 27);
            label6.TabIndex = 23;
            label6.Text = "PEDIDOS REALIZADOS:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 128);
            ClientSize = new Size(1250, 487);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(btnGuardarPlatillo);
            Controls.Add(listPedidos);
            Controls.Add(listPlatillos);
            Controls.Add(btnCerrarPedido);
            Controls.Add(btnAgregarPedido);
            Controls.Add(btnAgregarPlatillo);
            Controls.Add(btnNuevoPedido);
            Controls.Add(label4);
            Controls.Add(comboEstado);
            Controls.Add(label1);
            Controls.Add(textMesero);
            Controls.Add(textNumero);
            Controls.Add(label3);
            Controls.Add(label2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textMesero;
        private TextBox textNumero;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox comboEstado;
        private Label label4;
        private Button btnNuevoPedido;
        private Button btnAgregarPlatillo;
        private Button btnAgregarPedido;
        private Button btnCerrarPedido;
        private ListBox listPlatillos;
        private ListBox listPedidos;
        private Button btnGuardarPlatillo;
        private Label label5;
        private Label label6;
    }
}