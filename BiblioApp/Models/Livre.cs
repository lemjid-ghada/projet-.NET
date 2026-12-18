using System.ComponentModel.DataAnnotations;

namespace BiblioApp.Models
{
    public class Livre
    {
        public int Id { get; set; }

        [Required, StringLength(200), Display(Name = "Titre")]
        public string Titre { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string Auteur { get; set; } = string.Empty;

        [Range(1000, 2100), Display(Name = "Année de publication")]
        public int? AnneePublication { get; set; }

        [Display(Name = "Disponible au prêt")]
        public bool Disponible { get; set; } = true;

        [StringLength(20)]
        public string? ISBN { get; set; }

        public int NombreExemplaires { get; set; }
        public int NombreDisponibles { get; set; }
    }
}