using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#region SecurityFromIdentityApi
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                // Aquí puedes agregar más detalles para depuración
                Console.WriteLine("Authentication failed: " + context.Exception.Message);
                return Task.CompletedTask;
            },
            OnChallenge = context =>
            {
                Console.WriteLine("Challenge triggered: " + context.Error);
                return Task.CompletedTask;
            }
        };

        var key = Encoding.UTF8.GetBytes(builder.Configuration["JWT:JWTKey"] ??
                                         throw new InvalidOperationException("JWT key not configured."));

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "https://localhost:7225/", // El Issuer configurado en tu API de Identity
            ValidateAudience = true,
            ValidAudience = "https://localhost:7180/", // La URL de este api, debe estar configurada en Audience del api Identity
            ValidateLifetime = true, // Opcional, pero recomendado
            ValidateIssuerSigningKey = true, // Valida la clave de firma
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });
builder.Services.AddAuthorization();
#endregion


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
