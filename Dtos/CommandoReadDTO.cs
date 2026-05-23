using System.ComponentModel.DataAnnotations;

namespace commando.Dtos
{
    public class CommandoReadDTO
    {
   
        public int Id { get; set; }
       
        public String? HowTo { get; set; }
     
        public string? Line { get; set; }


    }

}