using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    static List<string> productos = new List<string>();

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(productos);
    }

    [HttpPost]
    public IActionResult Post(string nombre)
    {
        productos.Add(nombre);
        return Ok(productos);
    }
}