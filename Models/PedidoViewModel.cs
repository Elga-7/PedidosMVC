using PedidosMVC.Models;

public class PedidoViewModel
{
    public Pedido Pedido { get; set; }
    public List<DetallePedidoMongo> Detalles { get; set; }
}