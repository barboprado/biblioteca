using biblioteca.Contexto;

namespace biblioteca.Formularios
{
    public partial class FormListarEmprestimos : Form
    {
        public FormListarEmprestimos()
        {
            InitializeComponent();
            dgvEmprestimos.DataSource = ContextoBD.emprestimos.Select(x => new
            {
                Codigo = x.Id,
                x.Matricula,
                Leitor = x.NomeLeitor,
                x.Titulo,
                Emprestimo = x.DataEmprestimo.ToString("dd/MM/yyyy"),
                Devolucao = x.DataDevolucaoPrevista.ToString("dd/MM/yyyy")
            }).ToList();
        }

        private void btFiltrar_Click(object sender, EventArgs e)
        {
            string matricula = txtMatricula.Text.Trim();
            string codigo = txtCodEmprestimo.Text.Trim();

            dgvEmprestimos.DataSource = ContextoBD.emprestimos.Where(x => x.Matricula.Contains(matricula) && (codigo == "" || x.Id.ToString() == codigo))
                .Select(x => new
                {
                    Codigo = x.Id,
                    x.Matricula,
                    Leitor = x.NomeLeitor,
                    x.Titulo,
                    Emprestimo = x.DataEmprestimo.ToString("dd/MM/yyyy"),
                    Devolucao = x.DataDevolucaoPrevista.ToString("dd/MM/yyyy")
                })
                .ToList();
        }
    }
}
