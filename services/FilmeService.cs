using gerenciadorfilmes.Models;
using gerenciadorfilmes.viewmodels;

namespace gerenciadorfilmes.Services;

public class FilmeService : IFilmeService
{
    // Lista em memoria que simula a tabela de generos do banco de dados
    private List<genero> generos = new List<genero>
    {
        new genero { id = 1, name = "Ação" },
        new genero { id = 2, name = "Comédia" },
        new genero { id = 3, name = "Drama" },
        new genero { id = 4, name = "Ficção Científica" },
        new genero { id = 5, name = "Terror" },
        new genero { id = 6, name = "Animação" }
    };

    // Lista em memoria que simula a tabela de filmes do banco de dados com dados iniciais
    private List<filmes> filmesLista = new List<filmes>
    {
        new filmes
        {
            id = 1,
            title = "Vingadores",
            year = 2012,
            duration = 143,
            generoid = 1
        },
        new filmes
        {
            id = 2,
            title = "Toy Story",
            year = 1995,
            duration = 81,
            generoid = 6
        }
    };

    // Metodo responsavel por retornar todos os filmes vinculando o objeto genero correto a cada um
    public List<filmes> Listar()
    {
        foreach (filmes filme in filmesLista)
        {
            filme.genero = ObterGeneroPorId(filme.generoid);
        }
        return filmesLista;
    }

    // Metodo que retorna a lista completa de generos disponiveis no sistema
    public List<genero> ObterGeneros()
    {
        return generos;
    }

    // Metodo que percorre os generos e localiza aquele que possui o id correspondente
    public genero? ObterGeneroPorId(int id)
    {
        foreach (genero g in generos)
        {
            if (g.id == id)
            {
                return g;
            }
        }
        return null;
    }

    // Metodo que recebe a ViewModel do formulario mapeia para o modelo de dominio e salva na lista
    public void Adicionar(novofilmeviewmodel model)
    {
        filmes novoFilme = new filmes();

        // Define um novo id sequencial baseado no tamanho atual da lista
        novoFilme.id = filmesLista.Count + 1;
        novoFilme.title = model.titulo;
        novoFilme.year = model.ano;
        novoFilme.duration = model.duracao;
        novoFilme.generoid = model.gerenoid;

        // Busca e vincula o objeto genero completo para que ele apareça na listagem
        novoFilme.genero = ObterGeneroPorId(model.gerenoid);

        filmesLista.Add(novoFilme);
    }
}
