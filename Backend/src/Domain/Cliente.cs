namespace GestionNegocio.Domain;

public class Cliente
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public required string Identificacion { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public bool Activo { get; set; } = true;
}