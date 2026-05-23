using commando.Models;

namespace commando.Data
{
    public class SqlCommandoRepo : ICommandoRepo
    {
        private readonly CommandoContext _context;

        //using dependancy injection through constructor
        public SqlCommandoRepo(CommandoContext context)
        {
            _context = context;
        }

        public void CreateCommand(Command cmd)
        {
           if (cmd == null)
            {
                throw new ArgumentNullException(nameof(cmd));
            }
            _context.Commands.Add(cmd);
        }

        public void DeleteCommand(Command cmd)
        {
            if (cmd == null)
            {
                throw new ArgumentNullException(nameof(cmd));
            }
            _context.Commands.Remove(cmd);
        }

        public IEnumerable<Command> GetAllCommands()
        {
            return _context.Commands.ToList();
        }

        public Command GetCommandById(int id)
        {
            return _context.Commands.FirstOrDefault(p => p.Id == id);
        }

        public bool SaveChanges()
        {
            return (_context.SaveChanges() >= 0);
        }

        public void UpdateCommand(Command cmd)
        {
            //its chewsday innit
        }
    }
}