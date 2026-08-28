using Microsoft.AspNetCore.Mvc.Rendering;

namespace gerenciadorfilmes.viewmodels;

// Classe que serve para transportar e estruturar os dados necessarios na tela de cadastro
public class novofilmeviewmodel
{
    // Propriedade para receber o titulo do filme digitado no formulario
    public string titulo { get; set; } = string.Empty;

    // Propriedade para receber o ano de lancamento informado no formulario
    public int ano { get; set; }

    // Propriedade para receber o tempo de duracao em minutos
    public int duracao { get; set; }

    // Propriedade para receber o id do genero selecionado no componente select
    public int gerenoid { get; set; }

    // Lista usada para preencher e renderizar as opcoes do menu de selecao de genero no HTML
    public List<SelectListItem> Generos { get; set; } = new();
}
