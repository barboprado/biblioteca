using biblioteca.Contexto;

namespace biblioteca.Formularios
{
    public partial class FormConsultarLeitores : Form
    {
        public FormConsultarLeitores()
        {
            InitializeComponent();
            cbLeitor.DisplayMember = "Nome";
            cbLeitor.DataSource = ContextoBD.leitores.ToList();
            cbLeitor.SelectedIndex = -1;
        }

        private void cbLeitor_SelectedIndexChanged(object sender, EventArgs e)
        {
            int verifLeitor = cbLeitor.SelectedIndex;
            if (verifLeitor > -1)
            {
                var leitor = ContextoBD.leitores[verifLeitor];
                txtNome.Text = leitor.Nome;
                txtMatricula.Text = leitor.Matricula;
                txtCurso.Text = leitor.Curso;
                txtTelefone.Text = leitor.Telefone;
                txtQtdEmprestimos.Text = ContextoBD.emprestimos.Count(x => x.Matricula == leitor.Matricula).ToString();
            }
            else
            {
                txtNome.Clear();
                txtMatricula.Clear();
                txtCurso.Clear();
                txtTelefone.Clear();
                txtQtdEmprestimos.Clear();
            }
        }

        private void FormConsultarLeitores_Load(object sender, EventArgs e)
        {

        }
    }
}
