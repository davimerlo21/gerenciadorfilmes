namespace gerenciadorfilmes.Models
{
    // Classe de dominio que representa a entidade ou tabela de filmes no sistema
    public class filmes
    {
        // Propriedade identificadora unica de cada filme no sistema
        public int id { get; set; }

        // Propriedade que armazena o nome ou titulo do filme
        public string title { get; set; } = string.Empty;

        // Propriedade que guarda o ano em que o filme foi lançado
        public int year { get; set; }

        // Propriedade que armazena o tempo total de duracao do filme em minutos
        public int duration { get; set; }

        // Chave estrangeira que indica o id do genero ao qual este filme pertence
        public int generoid { get; set; }

        // Propriedade de navegacao para acessar os dados completos do objeto genero associado
        public genero? genero { get; set; }

    }
}
