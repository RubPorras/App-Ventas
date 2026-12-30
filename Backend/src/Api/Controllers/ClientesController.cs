using GestionNegocio.Application;
using Microsoft.AspNetCore.Mvc;

namespace GestionNegocio.Api.Controllers;

[ApiController]
[Route("api/clientes")]
public class ClientesController(ClienteService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) =>
        Ok(await service.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct) =>
        await service.ObtenerAsync(id, ct) is { } c ? Ok(c) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Crear(ClienteRequest r, CancellationToken ct) =>
        await service.CrearAsync(r, ct) is { } c
            ? CreatedAtAction(nameof(Obtener), new { id = c.Id }, c)
            : Conflict("La identificación ya existe.");

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ClienteRequest r, CancellationToken ct)
    {
        var (existe, duplicado) = await service.ActualizarAsync(id, r, ct);
        if (!existe) return NotFound();
        return duplicado ? Conflict("La identificación ya existe.") : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct) =>
        await service.DesactivarAsync(id, ct) ? NoContent() : NotFound();
}