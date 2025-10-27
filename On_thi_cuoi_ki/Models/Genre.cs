using System.ComponentModel.DataAnnotations;

namespace On_thi_cuoi_ki.Models
{
    public class Genre
    {
        [Key]
        public int GenreID { get; set; }
        [Required, Length(1, 100, ErrorMessage = "nhap tu 1 den 100 ky tu")]
        public string? Name { get; set; }
        [Required, Length(1, 100, ErrorMessage = "nhap tu 1 den 100 ky tu")]
        public string? Origin { get; set; }
        [Required, Length(1, 100, ErrorMessage = "nhap tu 1 den 100 ky tu")]
        public string? Characteristics { get; set; }
        public ICollection<Band>? Bands { get; set; }
    }
}
