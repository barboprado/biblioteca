namespace biblioteca.Formularios
{
    partial class FormListarEmprestimos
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
            dgvEmprestimos = new DataGridView();
            label3 = new Label();
            btFiltrar = new Button();
            label1 = new Label();
            label5 = new Label();
            txtCodEmprestimo = new TextBox();
            label4 = new Label();
            txtMatricula = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvEmprestimos).BeginInit();
            SuspendLayout();
            // 
            // dgvEmprestimos
            // 
            dgvEmprestimos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmprestimos.Location = new Point(10, 218);
            dgvEmprestimos.Margin = new Padding(3, 2, 3, 2);
            dgvEmprestimos.Name = "dgvEmprestimos";
            dgvEmprestimos.RowHeadersWidth = 51;
            dgvEmprestimos.Size = new Size(679, 112);
            dgvEmprestimos.TabIndex = 37;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(10, 69);
            label3.Name = "label3";
            label3.Size = new Size(679, 36);
            label3.TabIndex = 36;
            label3.Text = "Filtros";
            // 
            // btFiltrar
            // 
            btFiltrar.Location = new Point(285, 178);
            btFiltrar.Margin = new Padding(3, 2, 3, 2);
            btFiltrar.Name = "btFiltrar";
            btFiltrar.Size = new Size(148, 28);
            btFiltrar.TabIndex = 35;
            btFiltrar.Text = "Filtrar";
            btFiltrar.UseVisualStyleBackColor = true;
            btFiltrar.Click += btFiltrar_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(10, 8);
            label1.Name = "label1";
            label1.Size = new Size(679, 36);
            label1.TabIndex = 34;
            label1.Text = "Listar Empréstimos";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(374, 105);
            label5.Name = "label5";
            label5.Size = new Size(209, 25);
            label5.TabIndex = 33;
            label5.Text = "Código do empréstimo:";
            // 
            // txtCodEmprestimo
            // 
            txtCodEmprestimo.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCodEmprestimo.Location = new Point(374, 136);
            txtCodEmprestimo.Margin = new Padding(3, 2, 3, 2);
            txtCodEmprestimo.Name = "txtCodEmprestimo";
            txtCodEmprestimo.Size = new Size(316, 32);
            txtCodEmprestimo.TabIndex = 32;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(10, 105);
            label4.Name = "label4";
            label4.Size = new Size(96, 25);
            label4.TabIndex = 39;
            label4.Text = "Matrícula do leitor:";
            // 
            // txtMatricula
            // 
            txtMatricula.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMatricula.Location = new Point(10, 136);
            txtMatricula.Margin = new Padding(3, 2, 3, 2);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(331, 32);
            txtMatricula.TabIndex = 38;
            // 
            // FormListarEmprestimos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(label4);
            Controls.Add(txtMatricula);
            Controls.Add(dgvEmprestimos);
            Controls.Add(label3);
            Controls.Add(btFiltrar);
            Controls.Add(label1);
            Controls.Add(label5);
            Controls.Add(txtCodEmprestimo);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormListarEmprestimos";
            Text = "FormListarEmprestimos";
            ((System.ComponentModel.ISupportInitialize)dgvEmprestimos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEmprestimos;
        private Label label3;
        private Button btFiltrar;
        private Label label1;
        private Label label5;
        private TextBox txtCodEmprestimo;
        private Label label4;
        private TextBox txtMatricula;
    }
}