namespace Diez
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
            label1 = new Label();
            listBox1 = new ListBox();
            btnAuto = new Button();
            btnSalir = new Button();
            dataGridView1 = new DataGridView();
            btnAsalida = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tempus Sans ITC", 48F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(447, 21);
            label1.Name = "label1";
            label1.Size = new Size(383, 104);
            label1.TabIndex = 0;
            label1.Text = "\"GoPark\".";
            // 
            // listBox1
            // 
            listBox1.BackColor = Color.DarkSeaGreen;
            listBox1.Font = new Font("SimSun", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 25;
            listBox1.Location = new Point(1080, 271);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(335, 104);
            listBox1.TabIndex = 1;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // btnAuto
            // 
            btnAuto.BackColor = Color.DarkSeaGreen;
            btnAuto.Font = new Font("SimSun", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAuto.Location = new Point(1080, 134);
            btnAuto.Name = "btnAuto";
            btnAuto.Size = new Size(335, 50);
            btnAuto.TabIndex = 2;
            btnAuto.Text = "AUTO";
            btnAuto.UseVisualStyleBackColor = false;
            btnAuto.Click += btnAuto_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.DarkSeaGreen;
            btnSalir.Font = new Font("SimSun", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(1080, 408);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(335, 50);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.DarkSeaGreen;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 134);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1062, 324);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnAsalida
            // 
            btnAsalida.BackColor = Color.DarkSeaGreen;
            btnAsalida.Font = new Font("SimSun", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAsalida.Location = new Point(1080, 199);
            btnAsalida.Name = "btnAsalida";
            btnAsalida.Size = new Size(335, 50);
            btnAsalida.TabIndex = 6;
            btnAsalida.Text = "AUTO-SALIDA";
            btnAsalida.UseVisualStyleBackColor = false;
            btnAsalida.Click += btnAsalida_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(1427, 544);
            Controls.Add(btnAsalida);
            Controls.Add(dataGridView1);
            Controls.Add(btnSalir);
            Controls.Add(btnAuto);
            Controls.Add(listBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox listBox1;
        private Button btnAuto;
        private Button btnSalir;
        private DataGridView dataGridView1;
        private Button btnAsalida;
    }
}
