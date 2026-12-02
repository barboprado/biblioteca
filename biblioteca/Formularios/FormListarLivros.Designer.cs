namespace biblioteca.Formularios
{
    partial class FormListarLivros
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
            label5 = new Label();
            txtGenero = new TextBox();
            label2 = new Label();
            txtTitulo = new TextBox();
            label1 = new Label();
            btFiltrar = new Button();
            label3 = new Label();
            dgvLivros = new DataGridView();
            btLimpar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLivros).BeginInit();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(374, 104);
            label5.Name = "label5";
            label5.Size = new Size(78, 25);
            label5.TabIndex = 24;
            label5.Text = "Gênero:";
            // 
            // txtGenero
            // 
            txtGenero.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtGenero.Location = new Point(374, 134);
            txtGenero.Margin = new Padding(3, 2, 3, 2);
            txtGenero.Name = "txtGenero";
            txtGenero.Size = new Size(316, 32);
            txtGenero.TabIndex = 23;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(10, 104);
            label2.Name = "label2";
            label2.Size = new Size(64, 25);
            label2.TabIndex = 22;
            label2.Text = "Título:";
            // 
            // txtTitulo
            // 
            txtTitulo.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTitulo.Location = new Point(10, 134);
            txtTitulo.Margin = new Padding(3, 2, 3, 2);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(336, 32);
            txtTitulo.TabIndex = 21;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(10, 7);
            label1.Name = "label1";
            label1.Size = new Size(679, 36);
            label1.TabIndex = 25;
            label1.Text = "Listar Livros";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btFiltrar
            // 
            btFiltrar.Location = new Point(198, 176);
            btFiltrar.Margin = new Padding(3, 2, 3, 2);
            btFiltrar.Name = "btFiltrar";
            btFiltrar.Size = new Size(148, 28);
            btFiltrar.TabIndex = 27;
            btFiltrar.Text = "Filtrar";
            btFiltrar.UseVisualStyleBackColor = true;
            btFiltrar.Click += btFiltrar_Click;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(10, 68);
            label3.Name = "label3";
            label3.Size = new Size(679, 36);
            label3.TabIndex = 28;
            label3.Text = "Filtros";
            // 
            // dgvLivros
            // 
            dgvLivros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLivros.Location = new Point(24, 216);
            dgvLivros.Margin = new Padding(3, 2, 3, 2);
            dgvLivros.Name = "dgvLivros";
            dgvLivros.RowHeadersWidth = 51;
            dgvLivros.Size = new Size(655, 112);
            dgvLivros.TabIndex = 29;
            // 
            // btLimpar
            // 
            btLimpar.Location = new Point(374, 176);
            btLimpar.Margin = new Padding(3, 2, 3, 2);
            btLimpar.Name = "btLimpar";
            btLimpar.Size = new Size(148, 28);
            btLimpar.TabIndex = 30;
            btLimpar.Text = "Limpar";
            btLimpar.UseVisualStyleBackColor = true;
            btLimpar.Click += btLimpar_Click;
            // 
            // FormListarLivros
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(btLimpar);
            Controls.Add(dgvLivros);
            Controls.Add(label3);
            Controls.Add(btFiltrar);
            Controls.Add(label1);
            Controls.Add(label5);
            Controls.Add(txtGenero);
            Controls.Add(label2);
            Controls.Add(txtTitulo);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormListarLivros";
            Text = "ListarLivros";
            ((System.ComponentModel.ISupportInitialize)dgvLivros).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private TextBox txtGenero;
        private Label label2;
        private TextBox txtTitulo;
        private Label label1;
        private Button btFiltrar;
        private Label label3;
        private DataGridView dgvLivros;
        private Button btLimpar;
    }
}