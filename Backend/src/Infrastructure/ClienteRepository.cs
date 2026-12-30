using GestionNegocio.Application;
using GestionNegocio.Domain;
using Microsoft.EntityFrameworkCore;

namespace GestionNegocio.Infrastructure;

public class ClienteRepository(AppDbContext db) : IClienteRepository
{
    public Task<List<Cliente>> ListarAsync(CancellationToken ct) =>
        db.Clientes.AsNoTracking().Where(c => c.Activo).OrderBy(c => c.Nombre).ToListAsync(ct);

    public Task<Cliente?> ObtenerAsync(int id, CancellationToken ct) =>
        db.Clientes.FirstOrDefaultAsync(c => c.Id == id && c.Activo, ct);

    public Task<bool> ExisteIdentificacionAsync(string identificacion, int? excluirId, CancellationToken ct) =>
        db.Clientes.AnyAsync(c => c.Identificacion == identificacion && c.Id != excluirId, ct);

    public void Agregar(Cliente cliente) => db.Clientes.Add(cliente);

    public Task GuardarAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}