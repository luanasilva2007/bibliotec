Bibliotecaria bib = new Bibliotecaria()
{
    Matricula = "fn-2905",
    Nome = "luana",
    Email = "bibliotecaria@bibliotec.com",
    Senha = "1234"
};

List<Aluno> alunos = new List<Aluno>()
{
    new Aluno {Nome = "Karen Elaine", CPF = "123.456.678-99", Email = "Karen@email.com"},
    new Aluno {Nome = "Isabelle Angelina", CPF = "111.222.333-44", Email = "Isa@email.com"},
    new Aluno {Nome = "Ana Victoria", CPF = "555.666.777-88", Email = "Ana@email.com"},
};

Livro Catalogo = new Livro();

bool Logado = false;

while (!Logado)  // Login do Sistema
{
    Console.WriteLine($"=== Login Bibliotecaria ===");
    Console.Write("Email: ");
    string emailImput = Console.ReadLine()!;
    Console.Write($"Senha: ");
    string senhaImput = Console.ReadLine()!;

    if (emailImput == bib.Email && senhaImput == bib.Senha)
    {
        Logado = true;
        Console.WriteLine($"Login realizado com sucesso!\n");
    }
    else
    {
        Console.WriteLine($"Login e senha incorretos. Tente novamente.\n");

    }
}

bool sair = false;

while (!sair)
{
    Console.WriteLine($"=== Menu Principal ===");
    Console.WriteLine($"1 - Cadastrar Livro");
    Console.WriteLine($"2 - Remover Livro");
    Console.WriteLine($"3 - Listar Livro");
    Console.WriteLine($"4 - Listar Alunos");
    Console.WriteLine($"0 - Sair");

    Console.Write($"Escolha uma opção: ");
    string opcao = Console.ReadLine()!;

    switch (opcao)
    {
        case "1":

            Livro novoLivro = new Livro();

            Console.WriteLine($"Digite o nome do Livro: ");
            novoLivro.Titulo = Console.ReadLine()!;

            Console.WriteLine($"Digite a categoria do livro: ");
            novoLivro.Categoria = Console.ReadLine()!;

            Console.WriteLine($"Digite o nome da Editora: ");
            novoLivro.Editora = Console.ReadLine()!;

            Catalogo.CadastrarLivro(novoLivro);
            break;

        case "2":

            if (Catalogo.ListaVazia())
            {
                Console.WriteLine($"Nenhum livro cadastrado.");
                break;
            }

            Console.WriteLine($"Digite o Id do livro para remover: ");
            int idRemover;

            if (int.TryParse(Console.ReadLine(), out idRemover))
            {
                Catalogo.RemoverLivro(idRemover);
            }
            else
            {
                Console.WriteLine($"Id invalido.");
            }
            break;

        case "3":
            Catalogo.ListarLivros();
            break;

        case "4":
            Console.WriteLine($"=== Lista de Alunos ===");
            int i = 1;
            foreach (var Alu in alunos)
            {
                Console.WriteLine($"{i}. Nome: {Alu.Nome} | CPF: {Alu.CPF} | Email: {Alu.Email}");
                i++;
            }
            Console.WriteLine();
            break;

        case "0":
            sair = true;
            Console.WriteLine($"Saindo do Sistema...");
            break;

        default:
            Console.WriteLine($"Opção invalida. Tente novamente.\n");
            break;
    }
}
