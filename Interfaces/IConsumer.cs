using ASPNETCore_DB.Models;

namespace ASPNETCore_DB.Interfaces
{
    public interface IConsumer
    {
        IQueryable<Consumer> GetConsumers(string searchString, string sortOrder);
        Consumer Details(int id);
        Consumer ByEmail(string email);
        Consumer Create(Consumer consumer);
        Consumer Edit(Consumer consumer);
        bool Delete(Consumer consumer);
        bool IsExist(int id);
    }
}
