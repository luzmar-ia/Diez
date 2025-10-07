namespace Diez.TRES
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
            textTitulo = new TextBox();
            textDescripcion = new TextBox();
            textResponsable = new TextBox();
            cmbPrioridad = new ComboBox();
            dtpVencimiento = new DateTimePicker();
            btnAgregar = new Button();
            dataGridViewTareas = new DataGridView();
            textFiltroR = new TextBox();
            btnFiltrar = new Button();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTareas).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Modern No. 20", 19.7999973F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(335, 34);
            label1.TabIndex = 0;
            label1.Text = "GESTOR DE TAREAS";
            // 
            // textTitulo
            // 
            textTitulo.BackColor = Color.SeaShell;
            textTitulo.Font = new Font("Modern No. 20", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textTitulo.Location = new Point(99, 102);
            textTitulo.Name = "textTitulo";
            textTitulo.Size = new Size(379, 29);
            textTitulo.TabIndex = 1;
            // 
            // textDescripcion
            // 
            textDescripcion.BackColor = Color.SeaShell;
            textDescripcion.Font = new Font("Modern No. 20", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textDescripcion.Location = new Point(165, 150);
            textDescripcion.Name = "textDescripcion";
            textDescripcion.Size = new Size(313, 29);
            textDescripcion.TabIndex = 2;
            // 
            // textResponsable
            // 
            textResponsable.BackColor = Color.SeaShell;
            textResponsable.Font = new Font("Modern No. 20", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textResponsable.Location = new Point(171, 193);
            textResponsable.Name = "textResponsable";
            textResponsable.Size = new Size(307, 29);
            textResponsable.TabIndex = 3;
            // 
            // cmbPrioridad
            // 
            cmbPrioridad.BackColor = Color.SeaShell;
            cmbPrioridad.FormattingEnabled = true;
            cmbPrioridad.Location = new Point(642, 101);
            cmbPrioridad.Name = "cmbPrioridad";
            cmbPrioridad.Size = new Size(250, 28);
            cmbPrioridad.TabIndex = 4;
            cmbPrioridad.SelectedIndexChanged += cmbPrioridad_SelectedIndexChanged;
            // 
            // dtpVencimiento
            // 
            dtpVencimiento.Location = new Point(595, 150);
            dtpVencimiento.Name = "dtpVencimiento";
            dtpVencimiento.Size = new Size(297, 27);
            dtpVencimiento.TabIndex = 5;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.SeaShell;
            btnAgregar.Font = new Font("Modern No. 20", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAgregar.Location = new Point(633, 200);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(124, 36);
            btnAgregar.TabIndex = 6;
            btnAgregar.Text = "AGREGAR";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // dataGridViewTareas
            // 
            dataGridViewTareas.AllowUserToAddRows = false;
            dataGridViewTareas.BackgroundColor = Color.SeaShell;
            dataGridViewTareas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTareas.Location = new Point(12, 255);
            dataGridViewTareas.Name = "dataGridViewTareas";
            dataGridViewTareas.ReadOnly = true;
            dataGridViewTareas.RowHeadersWidth = 51;
            dataGridViewTareas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTareas.Size = new Size(878, 177);
            dataGridViewTareas.TabIndex = 7;
            dataGridViewTareas.CellContentClick += dataGridViewTareas_CellContentClick;
            // 
            // textFiltroR
            // 
            textFiltroR.BackColor = Color.SeaShell;
            textFiltroR.Font = new Font("Modern No. 20", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textFiltroR.Location = new Point(110, 454);
            textFiltroR.Name = "textFiltroR";
            textFiltroR.Size = new Size(237, 29);
            textFiltroR.TabIndex = 8;
            textFiltroR.TextChanged += textFiltroR_TextChanged;
            // 
            // btnFiltrar
            // 
            btnFiltrar.BackColor = Color.SeaShell;
            btnFiltrar.Font = new Font("Modern No. 20", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFiltrar.Location = new Point(369, 450);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(124, 36);
            btnFiltrar.TabIndex = 9;
            btnFiltrar.Text = "FILTRAR";
            btnFiltrar.UseVisualStyleBackColor = false;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.SeaShell;
            button1.Font = new Font("Modern No. 20", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(531, 450);
            button1.Name = "button1";
            button1.Size = new Size(124, 36);
            button1.TabIndex = 10;
            button1.Text = "REPORTE";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Modern No. 20", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 105);
            label2.Name = "label2";
            label2.Size = new Size(88, 22);
            label2.TabIndex = 11;
            label2.Text = "TITULO:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Modern No. 20", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 153);
            label3.Name = "label3";
            label3.Size = new Size(147, 22);
            label3.TabIndex = 12;
            label3.Text = "DESCRIPCIÓN:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Modern No. 20", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 200);
            label4.Name = "label4";
            label4.Size = new Size(161, 22);
            label4.TabIndex = 13;
            label4.Text = "RESPONSABLE:";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Modern No. 20", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(507, 107);
            label5.Name = "label5";
            label5.Size = new Size(129, 22);
            label5.TabIndex = 14;
            label5.Text = "PRIORIDAD:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Modern No. 20", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(510, 152);
            label6.Name = "label6";
            label6.Size = new Size(82, 22);
            label6.TabIndex = 15;
            label6.Text = "FECHA:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Modern No. 20", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(16, 457);
            label7.Name = "label7";
            label7.Size = new Size(88, 22);
            label7.TabIndex = 16;
            label7.Text = "FILTRO:";
            // 
            // button2
            // 
            button2.BackColor = Color.SeaShell;
            button2.Font = new Font("Modern No. 20", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(768, 450);
            button2.Name = "button2";
            button2.Size = new Size(124, 36);
            button2.TabIndex = 17;
            button2.Text = "CERRAR";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(907, 505);
            Controls.Add(button2);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(btnFiltrar);
            Controls.Add(textFiltroR);
            Controls.Add(dataGridViewTareas);
            Controls.Add(btnAgregar);
            Controls.Add(dtpVencimiento);
            Controls.Add(cmbPrioridad);
            Controls.Add(textResponsable);
            Controls.Add(textDescripcion);
            Controls.Add(textTitulo);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewTareas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textTitulo;
        private TextBox textDescripcion;
        private TextBox textResponsable;
        private ComboBox cmbPrioridad;
        private DateTimePicker dtpVencimiento;
        private Button btnAgregar;
        private DataGridView dataGridViewTareas;
        private TextBox textFiltroR;
        private Button btnFiltrar;
        private Button button1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button button2;
    }
}