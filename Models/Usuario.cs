using MongoDB.Bson.Serialization.Attributes;

namespace ec.edu.monster.Models;

[BsonIgnoreExtraElements]
public class Usuario
{
    [BsonId]
    public string Codigo { get; set; } = "";

    [BsonElement("PEPER_CODIGO")]
    public string? CodigoPersona { get; set; }

    [BsonElement("XEEST_CODIGO")]
    public string? CodigoEstado { get; set; }

    [BsonElement("XEUSU_PASWD")]
    public string? ContrasenaAlmacenada { get; set; }

    [BsonElement("XEUSU_INTFAL")]
    public int IntentosFallidos { get; set; }
}
