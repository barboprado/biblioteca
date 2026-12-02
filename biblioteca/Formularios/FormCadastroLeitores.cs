using biblioteca.Contexto;
using biblioteca.Models;

namespace biblioteca.Formularios
{
    public partial class FormCadastroLeitores : Form
    {
        public FormCadastroLeitores()
        {
            InitializeComponent();
        }

        private void btSalvar_Click(object sender, EventArgs e)
        {
            string matricula = txtMatricula.Text.Trim();
            if (ContextoBD.leitores.Any(x => x.Matricula == matricula))
            {
                MessageBox.Show("Matrícula repetida!", "ADS", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else
            {
                Leitor leitor = new Leitor();

                leitor.Nome = txtNome.Text;
                leitor.Curso = txtCurso.Text;
                leitor.Matricula = matricula;
                leitor.Telefone = txtTelefone.Text;

                ContextoBD.leitores.Add(leitor);

                MessageBox.Show("Leitor salvo com sucesso", "ADS", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNome.Select();
                txtCurso.Clear();
                txtNome.Clear();
                txtMatricula.Clear();
                txtTelefone.Clear();
            }

        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            txtNome.Select();
            txtCurso.Clear();
            txtNome.Clear();
            txtMatricula.Clear();
            txtTelefone.Clear();
        }
    }
}
