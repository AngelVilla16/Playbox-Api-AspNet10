using Microsoft.EntityFrameworkCore;
using PlayboxAPI.Data;
using PlayboxAPI.Entity;

namespace PlayboxAPI.Repositories;

public class RepositoryUsuarios:IRepositoryUsuarios
{
    private readonly ApplicationDbContext _context;
    public RepositoryUsuarios(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObtenerUsuario(string correo)
    {
        return await _context.Usuarios.FirstOrDefaultAsync(x => x.Correo == correo);
    }

    public async Task GuardarUsuario(Usuario usuario)
    {
        _context.Usuarios.AddAsync(usuario);
        await _context.SaveChangesAsync();
    }
}