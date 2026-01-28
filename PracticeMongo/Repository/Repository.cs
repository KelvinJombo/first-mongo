
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using PracticeMongo.Data;

namespace PracticeMongo.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {

        private readonly IMongoCollection<T> _mongoCollection;
        public Repository(IOptions<MongoDBSettings> options) 
        {
            //Instantiate MongoDB Client using options.Value.ConnectionString

            var client = new MongoClient(options.Value.ConnectionString);

            //Database Instance using options.Value.DatabaseName

            var database = client.GetDatabase(options.Value.DatabaseName);

            //Collection from the Database

            _mongoCollection = database.GetCollection<T>(typeof(T).Name);
        }

        public async Task CreateAsync(T entity)
        {
            await _mongoCollection.InsertOneAsync(entity);
        }       

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _mongoCollection.Find(_ => true).ToListAsync();
        }

        public async Task<T> GetByIdAsync(string id)
        {
            var objectId = new ObjectId(id);

            return await _mongoCollection.Find(Builders<T>.Filter.Eq("_id", objectId)).FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(string id, T entity)
        {
            var objectId = new ObjectId(id);
            await _mongoCollection.ReplaceOneAsync(Builders<T>.Filter.Eq("_id", objectId), entity);
        }

        public async Task DeleteAsync(string id)
        {
            var objectId = new ObjectId(id);

            await _mongoCollection.DeleteOneAsync(Builders<T>.Filter.Eq("_id", objectId));
        }
    }
}
