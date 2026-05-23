using AutoMapper;
using commando.Dtos;
using commando.Models;

namespace commando.Profiles
{
    public class CommandsProfiles : Profile
    {
        public CommandsProfiles()
        {
            CreateMap<Command ,CommandoReadDTO>();
            CreateMap<CommandoCreateDTO,Command>();
            CreateMap<CommandoUpdateDTO,Command>();
            CreateMap<Command,CommandoUpdateDTO>();
        }
    }
}