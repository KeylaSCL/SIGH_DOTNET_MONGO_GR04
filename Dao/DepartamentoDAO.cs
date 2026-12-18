using ec.edu.monster.Models;
using MongoDB.Driver;

namespace ec.edu.monster.Dao;

public class DepartamentoDAO(IMongoDatabase baseDatos)
{
    private IMongoCollection<Departamento> Coleccion =>
        baseDatos.GetCollection<Departamento>("PEDEP_DEPAR");

    public Task<List<Departamento>> ListarAsync() =>
        Coleccion.Find(_ => true).SortBy(d => d.Codigo).ToListAsync();

    public async Task<Departamento?> BuscarPorCodigoAsync(string codigo) =>
        await Coleccion.Find(d => d.Codigo == codigo).FirstOrDefaultAsync();

    public Task<bool> ExisteAsync(string codigo) =>
        Coleccion.Find(d => d.Codigo == codigo).AnyAsync();

    /// <summary>Devuelve false si ya existe un departamento con ese código.</summary>
    public async Task<bool> InsertarAsync(Departamento departamento)
    {
        try
        {
            await Coleccion.InsertOneAsync(departamento);
            return true;
        }
        catch (MongoWriteException ex)
            when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            return false;
        }
    }

    /// <summary>Modifica solamente la descripción; el código no cambia.</summary>
    public async Task<bool> ActualizarAsync(Departamento departamento)
    {
        var resultado = await Coleccion.UpdateOneAsync(
            d => d.Codigo == departamento.Codigo,
            Builders<Departamento>.Update.Set(d => d.Descripcion, departamento.Descripcion));
        return resultado.MatchedCount > 0;
    }

    public async Task<bool> EliminarAsync(string codigo)
    {
        var resultado = await Coleccion.DeleteOneAsync(d => d.Codigo == codigo);
        return resultado.DeletedCount > 0;
    }
}
