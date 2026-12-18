using ec.edu.monster.Models;
using MongoDB.Driver;

namespace ec.edu.monster.Dao;

public class UsuarioDAO(IMongoDatabase baseDatos)
{
    // El usuario no distingue mayúsculas de minúsculas, igual que en la versión SQL.
    private static readonly Collation SinMayusculas =
        new("es", strength: CollationStrength.Secondary);

    public async Task<Usuario?> BuscarPorCodigoAsync(string codigo)
    {
        return await baseDatos
            .GetCollection<Usuario>("XEUSU_USUAR")
            .Find(u => u.Codigo == codigo, new FindOptions { Collation = SinMayusculas })
            .FirstOrDefaultAsync();
    }
}
