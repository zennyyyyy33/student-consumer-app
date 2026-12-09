using ASPNETCore_DB.Models;
using System.Collections.Generic;

namespace ASPNETCore_DB.Interfaces
{
    public interface IProduct
    {
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        void Create(Product product);
        void Edit(Product product);
        void Delete(Product product);
    }
}
