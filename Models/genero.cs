namespace gerenciadorfilmes.Models
{
    // Classe de dominio que representa a entidade ou tabela de generos no sistema
    public class genero
    {
        // Propriedade identificadora unica de cada genero cadastrado
        public int id { get; set; }

        // Propriedade que armazena o nome da categoria ou genero do filme
        public string name { get; set; } = string.Empty;
    }
}
