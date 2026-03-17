class Livro
{

    private static int contadorId = 1;

    public int Id { get; set; }
    public string? Titulo { get; set; }
    public string? Categoria { get; set; }
    public string? Editora { get; set; }

    private List<Livro> Livros = new List<Livro>();

    public void CadastrarLivro(Livro livroParaCadastrar)
    {
        livroParaCadastrar.Id = contadorId++;
        Livros.Add(livroParaCadastrar);

        Console.WriteLine($"Livro Cadastrado Com Sucesso! Id: {livroParaCadastrar.Id} | Nome: {livroParaCadastrar.Titulo} | Editora: {livroParaCadastrar.Editora}");

    }

    public void RemoverLivro(int id)
    {
        Livro? liv = Livros.Find(l => l.Id == id);

        if (liv != null)
        {
            Livros.Remove(liv);
            Console.WriteLine($"Livro Foi Removido Com Sucesso! \n");

        }
        else
        {
            Console.WriteLine($"Livro Não Encontrado.\n");
        }
    }

    public void ListarLivros()
    {
        Console.WriteLine($"=== Lista De Livros ===");

        if (Livros.Count == 0)
        {
            Console.WriteLine($"Nenhum Livro Cadastrado.\n");
            return;
        }

        foreach (var item in Livros)
        {

            Console.WriteLine($"Id: {item.Id} | Nome: {item.Titulo} | Categoria: {item.Categoria} | Editora: {item.Editora}");

        }

    }

    public bool ListaVazia()
    {
        return Livros.Count == 0; 
    }
}