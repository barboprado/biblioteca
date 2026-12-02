using biblioteca.Models;


namespace biblioteca.Contexto
{
    public static class ContextoBD
    {
        public static List<Leitor> leitores =new List<Leitor>();
        public static List<(int Id, string Titulo, string Autor, string Genero, int QuantidadeDisponivel)> livros = new List<(int, string, string, string, int)>();
        public static List<(int Id, int IdLivro, string Matricula, string NomeLeitor, string Titulo, string Autor, DateTime DataEmprestimo, DateTime DataDevolucaoPrevista)> emprestimos = new List<(int, int, string, string, string, string, DateTime, DateTime)>();

    }
}
