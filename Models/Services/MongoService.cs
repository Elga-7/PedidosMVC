using MongoDB.Driver;

public class MongoService
{
    private readonly IMongoCollection<DetallePedidoMongo> _collection;

    public MongoService(IConfiguration configuration)
    {
        var client = new MongoClient(configuration["MongoDb:ConnectionString"]);
        var database = client.GetDatabase(configuration["MongoDb:Database"]);
        _collection = database.GetCollection<DetallePedidoMongo>("DetallePedido");
    }

    public List<DetallePedidoMongo> GetDetallesByPedido(int pedidoId)
    {
        return _collection
                .Find(d => d.PedidoId == pedidoId)
                .ToList();
    }
}
