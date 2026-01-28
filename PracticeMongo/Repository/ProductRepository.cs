using Microsoft.Extensions.Options;
using PracticeMongo.Data;
using PracticeMongo.Entities;

namespace PracticeMongo.Repository
{
    public interface IProductRepository : IRepository<Product>
    {
    }
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(IOptions<MongoDBSettings> options) : base(options)
        {
        }
    }
}
