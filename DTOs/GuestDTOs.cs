using System.ComponentModel.DataAnnotations;

namespace PanzioProjektWebAPI.DTOs
{
    public class GetGuestDTO
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100, ErrorMessage = "A név nem lehet hosszabb 100 karakternél!")]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; } 
        [Phone]
        public string? Phone { get; set; }
        [Required]
        public DateTime RegisteredAt { get; set; }
    }

    public class PostGuestDTO
    {
        [Required]
        [MaxLength(100, ErrorMessage = "A név nem lehet hosszabb 100 karakternél!")]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string? Phone { get; set; }
    }

    public class PutGuestDTO
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100, ErrorMessage = "A név nem lehet hosszabb 100 karakternél!")]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string? Phone { get; set; }
    }
}
