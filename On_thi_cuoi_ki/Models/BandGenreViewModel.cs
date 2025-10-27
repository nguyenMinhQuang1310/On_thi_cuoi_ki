using System.ComponentModel.DataAnnotations;

namespace On_thi_cuoi_ki.Models
{
    public class BandGenreViewModel
    {
        public int BandId { get; set; }
        public string? Name { get; set; }
        public int FormedYear { get; set; }
        public int Members { get; set; }
        public string? GenreName { get; set; }
        public string? Characteristics { get; set; }
    }
}
