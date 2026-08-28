using gerenciadorfilmes.Models;
using gerenciadorfilmes.viewmodels;

namespace gerenciadorfilmes.Services;

// Define a interface com as operacoes obrigatórias que o servico de filmes deve ter
public interface IFilmeService
{
    // Contrato para o metodo que retorna a lista de todos os filmes salvos
    List<filmes> Listar();

    // Contrato para o metodo que retorna a lista de todos os generos cadastrados
    List<genero> ObterGeneros();

    // Contrato para o metodo que busca e localiza um genero especifico pelo seu id
    genero? ObterGeneroPorId(int id);

    // Contrato para o metodo que recebe a ViewModel e processa o cadastro do novo filme
    void Adicionar(novofilmeviewmodel model);
}
