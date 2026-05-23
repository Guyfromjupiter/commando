using System.ComponentModel.DataAnnotations;

namespace commando.Dtos
{
    public class CommandoCreateDTO
    {
        [Required]
        [MaxLength(250)]
        public String? HowTo { get; set; }
        [Required]
        public string? Line { get; set; }
        [Required]
        public string? Platform { get; set; }
       
    }

}