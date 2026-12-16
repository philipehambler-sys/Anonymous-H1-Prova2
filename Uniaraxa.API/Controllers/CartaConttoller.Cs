using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Service.Services;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartaController : ControllerBase
{
    private readonly ICartaService _service;

    public CartaController(CartaService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_service.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var carta = _service.GetById(id);
        return carta is null ? NotFound() : Ok(carta);
    }

    [HttpPost]
    public IActionResult Add(Carta carta)
    {
        try
        {

            carta.Id = _service.Add(carta);
            return CreatedAtAction(nameof(GetById), new { id = carta.Id }, carta);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Carta carta)
    {
        try
        {
            carta.Id = id;
            return _service.Update(carta) ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
        => _service.Delete(id) ? NoContent() : NotFound();
}
