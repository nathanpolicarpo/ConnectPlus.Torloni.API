namespace ConnectPlus.Models
{
    public class Contato
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string FormaContato { get; set; }
        public string? CaminhoImagem { get; set; }

        public int TipoContatoId { get; set; }
    }
}