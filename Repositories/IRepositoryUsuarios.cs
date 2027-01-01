using PlayboxAPI.Entity;
namespace PlayboxAPI.Repositories;

public interface IRepositoryUsuarios
{
    Task<Usuario?> ObtenerUsuario(string correo);
    Task GuardarUsuario(Usuario usuario);
}