using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace On_thi_cuoi_ki.Models
{
    public class Band
    {
        [Key]
        public int BandId { get; set; }
        [Required, Length(3, 100, ErrorMessage = "Nhap ten tu 3 den 100 ky tu")]
        public string? Name { get; set; }
        [Required, Range(1900, 3000, ErrorMessage = "Nhap nam tu 1900")]
        public int FormedYear { get; set; }
        [Required, Range(2, 100)]
        public int Members { get; set; }
        [Required]
        public int GenreId { get; set; }
        [ForeignKey("GenreId")]
        public Genre? Genre { get; set; }
    }
}
