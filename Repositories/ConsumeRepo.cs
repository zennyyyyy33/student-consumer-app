using ASPNETCore_DB.Data;
using ASPNETCore_DB.Interfaces;
using ASPNETCore_DB.Models;

namespace ASPNETCore_DB.Repositories
{
    public class ConsumerRepo : IConsumer
    {
        private readonly SQLiteDBContext _context;

        public ConsumerRepo(SQLiteDBContext context)
        {
            _context = context;
        }

        public Consumer Create(Consumer consumer)
        {
            _context.Consumers.Add(consumer);
            _context.SaveChanges();
            return consumer;
        }

        public bool Delete(Consumer consumer)
        {
            _context.Consumers.Remove(consumer);
            _context.SaveChanges();
            return IsExist(consumer.ConsumerId);
        }

        public Consumer Details(int id)
        {
            return _context.Consumers.FirstOrDefault(c => c.ConsumerId == id);
        }

        public Consumer ByEmail(string email)
        {
            return _context.Consumers.FirstOrDefault(c => c.Email == email);
        }

        public Consumer Edit(Consumer consumer)
        {
            _context.Consumers.Update(consumer);
            _context.SaveChanges();
            return consumer;
        }

        public IQueryable<Consumer> GetConsumers(string searchString, string sortOrder)
        {
            var consumers = _context.Consumers.ToList();

            if (!string.IsNullOrEmpty(searchString))
            {
                consumers = consumers.Where(c => c.FullName!.Contains(searchString)).ToList();
            }

            switch (sortOrder)
            {
                case "name_desc":
                    consumers = consumers.OrderByDescending(c => c.FullName).ToList();
                    break;
                default:
                    consumers = consumers.OrderBy(c => c.FullName).ToList();
                    break;
            }

            return consumers.AsQueryable();
        }

        public bool IsExist(int id)
        {
            return _context.Consumers.Any(c => c.ConsumerId == id);
        }
    }
}

