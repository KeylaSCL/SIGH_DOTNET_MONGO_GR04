using MongoDB.Bson.Serialization.Attributes;

namespace ec.edu.monster.Models;

[BsonIgnoreExtraElements]
public class Departamento
{
    [BsonId]
    public string Codigo { get; set; } = "";

    [BsonElement("PEDEP_DESCRI")]
    public string Descripcion { get; set; } = "";
}
