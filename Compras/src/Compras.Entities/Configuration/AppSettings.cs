namespace Compras.Entities.Configuration;

public class AppSettings
{
    public Jwt Jwt { get; set; }
}

public class Jwt
{
    public string Issuer { get; set; }
    public string JWTKey { get; set; }
}