namespace biblioteca.Formularios
{
    partial class FormConsultarLeitores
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
            label2 = new Label();
            label6 = new Label();
            txtTelefone = new TextBox();
            label5 = new Label();
            txtCurso = new TextBox();
            label4 = new Label();
            txtMatricula = new TextBox();
            label1 = new Label();
            txtNome = new TextBox();
            label3 = new Label();
            txtQtdEmprestimos = new TextBox();
            label7 = new Label();
            cbLeitor = new ComboBox();
            SuspendLayout();
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(10, 7);
            label2.Name = "label2";
            label2.Size = new Size(679, 36);
            label2.TabIndex = 11;
            label2.Text = "Consultar Leitores";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(472, 109);
            label6.Name = "label6";
            label6.Size = new Size(87, 25);
            label6.TabIndex = 39;
            label6.Text = "Telefone:";
            // 
            // txtTelefone
            // 
            txtTelefone.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTelefone.Location = new Point(472, 140);
            txtTelefone.Margin = new Padding(3, 2, 3, 2);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.ReadOnly = true;
            txtTelefone.Size = new Size(218, 32);
            txtTelefone.TabIndex = 38;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(10, 170);
            label5.Name = "label5";
            label5.Size = new Size(65, 25);
            label5.TabIndex = 37;
            label5.Text = "Curso:";
            // 
            // txtCurso
            // 
            txtCurso.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCurso.Location = new Point(10, 201);
            txtCurso.Margin = new Padding(3, 2, 3, 2);
            txtCurso.Name = "txtCurso";
            txtCurso.ReadOnly = true;
            txtCurso.Size = new Size(351, 32);
            txtCurso.TabIndex = 36;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(364, 45);
            label4.Name = "label4";
            label4.Size = new Size(96, 25);
            label4.TabIndex = 35;
            label4.Text = "Matrícula:";
            // 
            // txtMatricula
            // 
            txtMatricula.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMatricula.Location = new Point(364, 76);
            txtMatricula.Margin = new Padding(3, 2, 3, 2);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.ReadOnly = true;
            txtMatricula.Size = new Size(326, 32);
            txtMatricula.TabIndex = 34;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(10, 109);
            label1.Name = "label1";
            label1.Size = new Size(67, 25);
            label1.TabIndex = 33;
            label1.Text = "Nome:";
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNome.Location = new Point(10, 140);
            txtNome.Margin = new Padding(3, 2, 3, 2);
            txtNome.Name = "txtNome";
            txtNome.ReadOnly = true;
            txtNome.Size = new Size(442, 32);
            txtNome.TabIndex = 32;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(384, 176);
            label3.Name = "label3";
            label3.Size = new Size(265, 25);
            label3.TabIndex = 41;
            label3.Text = "Total de livros já emprestados:";
            // 
            // txtQtdEmprestimos
            // 
            txtQtdEmprestimos.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtQtdEmprestimos.Location = new Point(384, 201);
            txtQtdEmprestimos.Margin = new Padding(3, 2, 3, 2);
            txtQtdEmprestimos.Name = "txtQtdEmprestimos";
            txtQtdEmprestimos.ReadOnly = true;
            txtQtdEmprestimos.Size = new Size(306, 32);
            txtQtdEmprestimos.TabIndex = 40;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(10, 50);
            label7.Name = "label7";
            label7.Size = new Size(162, 25);
            label7.TabIndex = 47;
            label7.Text = "Selecione o leitor:";
            // 
            // cbLeitor
            // 
            cbLeitor.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLeitor.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbLeitor.FormattingEnabled = true;
            cbLeitor.Location = new Point(10, 76);
            cbLeitor.Margin = new Padding(3, 2, 3, 2);
            cbLeitor.Name = "cbLeitor";
            cbLeitor.Size = new Size(329, 33);
            cbLeitor.TabIndex = 46;
            cbLeitor.SelectedIndexChanged += cbLeitor_SelectedIndexChanged;
            // 
            // FormConsultarLeitores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(label7);
            Controls.Add(cbLeitor);
            Controls.Add(label3);
            Controls.Add(txtQtdEmprestimos);
            Controls.Add(label6);
            Controls.Add(txtTelefone);
            Controls.Add(label5);
            Controls.Add(txtCurso);
            Controls.Add(label4);
            Controls.Add(txtMatricula);
            Controls.Add(label1);
            Controls.Add(txtNome);
            Controls.Add(label2);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormConsultarLeitores";
            Text = "FormConsultarLeitores";
            Load += FormConsultarLeitores_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Label label6;
        private TextBox txtTelefone;
        private Label label5;
        private TextBox txtCurso;
        private Label label4;
        private TextBox txtMatricula;
        private Label label1;
        private TextBox txtNome;
        private Label label3;
        private TextBox txtQtdEmprestimos;
        private Label label7;
        private ComboBox cbLeitor;
    }
}