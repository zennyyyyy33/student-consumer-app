using ASPNETCore_DB.Data;
using ASPNETCore_DB.Interfaces;
using ASPNETCore_DB.Models;
using System.Collections.Generic;
using System.Linq;

namespace ASPNETCore_DB.Repositories
{
    public class ProductRepo : IProduct
    {
        private readonly SQLiteDBContext _context;

        public ProductRepo(SQLiteDBContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> GetAll() => _context.Products.ToList();

        public Product GetById(int id) => _context.Products.FirstOrDefault(p => p.ProductId == id);

        public void Create(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void Edit(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
        }

        public void Delete(Product product)
        {
            _context.Products.Remove(product);
            _context.SaveChanges();
        }
    }
}
