using System.ComponentModel.DataAnnotations;
using GestionNegocio.Domain;

namespace GestionNegocio.Application;

public record ClienteRequest(
    [Required, MaxLength(150)] string Nombre,
    [Required, MaxLength(30)] string Identificacion,
    [EmailAddress] string? Email,
    string? Telefono);

public interface IClienteRepository
{
    Task<List<Cliente>> ListarAsync(CancellationToken ct);
    Task<Cliente?> ObtenerAsync(int id, CancellationToken ct);
    Task<bool> ExisteIdentificacionAsync(string identificacion, int? excluirId, CancellationToken ct);
    void Agregar(Cliente cliente);
    Task GuardarAsync(CancellationToken ct);
}

public class ClienteService(IClienteRepository repo)
{
    public Task<List<Cliente>> ListarAsync(CancellationToken ct) => repo.ListarAsync(ct);
    public Task<Cliente?> ObtenerAsync(int id, CancellationToken ct) => repo.ObtenerAsync(id, ct);

    // null = identificación duplicada
    public async Task<Cliente?> CrearAsync(ClienteRequest r, CancellationToken ct)
    {
        var identificacion = r.Identificacion.Trim();
        if (await repo.ExisteIdentificacionAsync(identificacion, null, ct)) return null;

        var cliente = new Cliente
        {
            Nombre = r.Nombre.Trim(), Identificacion = identificacion,
            Email = r.Email, Telefono = r.Telefono
        };
        repo.Agregar(cliente);
        await repo.GuardarAsync(ct);
        return cliente;
    }

    public async Task<(bool Existe, bool Duplicado)> ActualizarAsync(int id, ClienteRequest r, CancellationToken ct)
    {
        var cliente = await repo.ObtenerAsync(id, ct);
        if (cliente is null) return (false, false);

        var identificacion = r.Identificacion.Trim();
        if (await repo.ExisteIdentificacionAsync(identificacion, id, ct)) return (true, true);

        cliente.Nombre = r.Nombre.Trim();
        cliente.Identificacion = identificacion;
        cliente.Email = r.Email;
        cliente.Telefono = r.Telefono;
        await repo.GuardarAsync(ct);
        return (true, false);
    }

    // Borrado lógico: las facturas futuras necesitarán al cliente
    public async Task<bool> DesactivarAsync(int id, CancellationToken ct)
    {
        var cliente = await repo.ObtenerAsync(id, ct);
        if (cliente is null) return false;
        cliente.Activo = false;
        await repo.GuardarAsync(ct);
        return true;
    }
}