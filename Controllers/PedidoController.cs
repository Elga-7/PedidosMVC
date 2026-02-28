using Microsoft.AspNetCore.Mvc;
using PedidosMVC.Models;

public class PedidoController : Controller
{
    private readonly SqlServerContext _sqlContext;
    private readonly MongoService _mongoService;

    public PedidoController(SqlServerContext sqlContext, MongoService mongoService)
    {
        _sqlContext = sqlContext;
        _mongoService = mongoService;
    }

    public IActionResult Index()
    {
        var pedidos = _sqlContext.Pedido.ToList();

        var resultado = pedidos.Select(p => new PedidoViewModel
        {
            Pedido = p,
            Detalles = _mongoService.GetDetallesByPedido(p.Id)
        }).ToList();

        return View(resultado);
    }
}
