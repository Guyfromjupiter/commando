using commando.Models;

namespace commando.Data
{
    public interface ICommandoRepo
    {
        public bool SaveChanges();
        IEnumerable<Command> GetAllCommands();
        Command GetCommandById(int Id);
        void CreateCommand (Command cmd);
        void UpdateCommand (Command cmd);
        void DeleteCommand (Command cmd);

    }
}