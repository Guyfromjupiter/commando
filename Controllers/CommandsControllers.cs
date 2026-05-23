using AutoMapper;
using Azure;
using commando.Data;
using commando.Dtos;
using commando.Models;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace commando.Controllers
{
    [Route("/api/commands")]
    [ApiController]
    public class CommandsControllers : ControllerBase
    {
        private readonly ICommandoRepo _repo;
        private readonly IMapper _mapper;

        public CommandsControllers( ICommandoRepo Repository, IMapper mapper)
        {
            _repo = Repository;
            _mapper = mapper;
        }
        // get for id = /api/commands/
        [HttpGet]
        public ActionResult <IEnumerable<CommandoReadDTO>> GetAllCommand() 
        {
            var CommandItems = _repo.GetAllCommands();
            return Ok(_mapper.Map<IEnumerable<CommandoReadDTO>>(CommandItems));
        }
        // get for id = /api/commands/{id}
        [HttpGet("{Id}" , Name = "GetCommandById")]
        public ActionResult <CommandoReadDTO> GetCommandById(int Id)
        {
            var CommandItemsThroughId = _repo.GetCommandById(Id);
            if(CommandItemsThroughId != null)
            {
                return Ok(_mapper.Map<CommandoReadDTO>(CommandItemsThroughId));
            }
            return NotFound();
        }
        // get for id = /api/commands/
        [HttpPost]
        public ActionResult <CommandoReadDTO> CreateCommand(CommandoCreateDTO commandocreatedto)
        {
            var CommandModel= _mapper.Map<Command>(commandocreatedto);
            
            _repo.CreateCommand(CommandModel);
            _repo.SaveChanges();
            var Commandreaddto = _mapper.Map<CommandoReadDTO>(CommandModel);
            return CreatedAtRoute(nameof(GetCommandById), new{Id = Commandreaddto.Id} ,Commandreaddto);
            //return Ok(Commandreaddto);
          
        }

        [HttpPut("{Id}")]
        public ActionResult UpdateCommand(int id,CommandoUpdateDTO commandoupdatedto)
        {
            var commandmodelfromupdate = _repo.GetCommandById(id);
            if (commandmodelfromupdate == null)
            {
                return NotFound();
            }
            _mapper.Map(commandoupdatedto, commandmodelfromupdate);
            _repo.UpdateCommand(commandmodelfromupdate);
            _repo.SaveChanges();

            return NoContent();
        }
        
        [HttpPatch("{id}")]
        public ActionResult UpdateCommand(int id, [FromBody] JsonPatchDocument<CommandoUpdateDTO> PatchDocu)
        {
            var commandmodelfromupdate = _repo.GetCommandById(id);
            if (commandmodelfromupdate == null)
            {
                return NotFound();
            }
            var commandtopatch = _mapper.Map<CommandoUpdateDTO>(commandmodelfromupdate);
            PatchDocu.ApplyTo(commandtopatch, ModelState);
            if(!TryValidateModel(commandtopatch))
            {
                return ValidationProblem(ModelState);
            }
            _mapper.Map(commandtopatch, commandmodelfromupdate);
            _repo.UpdateCommand(commandmodelfromupdate);
            _repo.SaveChanges();

            return NoContent();
        }
        

        //delete /api/commands/{id}
        [HttpDelete("{id}")]
        public ActionResult DeleteCommand ( int id)
        {
            var commandmodelfromupdate = _repo.GetCommandById(id);
            if (commandmodelfromupdate == null)
            {
                return NotFound();
            }
            _repo.DeleteCommand(commandmodelfromupdate);
            _repo.SaveChanges();
            return NoContent();
        }
    }
}