using commando.Data;
using commando.Models;

namespace Commando.Data
{
    public class MockCommandoRepo : ICommandoRepo
    {
        public void CreateCommand(Command cmd)
        {
            throw new NotImplementedException();
        }

        public void DeleteCommand(Command cmd)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Command> GetAllCommands()
        {
            var commands = new List<Command>
            {
                new Command{Id = 0 , HowTo = "make chicken biryani" ,  Line = "gather grocery" , Platform = "cut the chicken"},
                new Command{Id = 1 , HowTo = "make chilli chicken" ,  Line = "gather grocery" , Platform = "cut the vegetable"},
                new Command{Id = 2 , HowTo = "make chicken bhuna" ,  Line = "gather grocery" , Platform = "fry the chicken"},
                new Command{Id = 3 , HowTo = "make chicken curry" ,  Line = "gather grocery" , Platform = "fry the masala"}
            };
            return commands;
        }

        public Command GetCommandById(int Id)
        {
            return new Command{Id = 0 , HowTo = "make chicken biryani" ,  Line = "gather grocery" , Platform = "cut the chicken"};
        }

        public bool SaveChanges()
        {
            throw new NotImplementedException();
        }

        public void UpdateCommand(Command cmd)
        {
            throw new NotImplementedException();
        }
    }
}