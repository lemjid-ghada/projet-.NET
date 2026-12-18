namespace BiblioApp.Models
{
    public class EmpruntRequest
    {
        public int LivreId { get; set; }
        public string NomEmprunteur { get; set; } = string.Empty;
    }
}