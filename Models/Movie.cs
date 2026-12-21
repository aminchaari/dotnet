using System.ComponentModel.DataAnnotations;

namespace AspCoreFirstApp.Models
{
    public class Movie
    {
        public int Id { get; set;}

        [Required(ErrorMessage = "le nom est obligatoire")] [StringLength(100 , MinimumLength = 2 , ErrorMessage = "Le nom doit etre entre 2 et 100")]
        public string Name { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public int GenreId { get; set;}
        public Genre? genre { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}