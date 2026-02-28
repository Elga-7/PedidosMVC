    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;

    public class DetallePedidoMongo
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public int PedidoId { get; set; }
        public string Producto { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
    }