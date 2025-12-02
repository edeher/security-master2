using System.Text;
using Identity.Entities.Configuration;
using Identity.Persistence;
using Identity.Persistence.Seeders;
using Identity.Repositories.Abstractions;
using Identity.Repositories.Implementations;
using Identity.Services.Abstractions;
using Identity.Services.Implementations;
using Identity.Services.profiles;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Registering context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("defaultConnection"));
});

//Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(policies =>
    {
        policies.Password.RequireDigit = true;
        policies.Password.RequiredLength = 6;
        policies.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(x =>
    {
        x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    }).AddJwtBearer(x =>
    {
        var key = Encoding.UTF8.GetBytes(builder.Configuration["JWT:JWTKey"] ??
                                         throw new InvalidOperationException("JWT key not configured."));
        x.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, //Habilita la validación del emisor
            ValidIssuer = builder.Configuration["JWT:Issuer"], //Define el emisor del token
            ValidateAudience = true, //Habilita la validación de la audiencia
            ValidAudiences = builder.Configuration.GetSection("JWT:Audiences").Get<string[]>(), //Define la audiencia esperada
            ValidateLifetime = true, //Asegúrate de que el token no esté expirado
            ValidateIssuerSigningKey = true, //Valida la clave de firma
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

//Configurando seguridad CORS para evitar ataquest Cross-Origin Resource Sharing
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowConfiguredOrigins", policyBuilder =>
    {
        //Obtenemos las URL de los clientes válidos desde appsettings
        var allowedOrigins = builder.Configuration.GetSection("JWT:Audiences").Get<string[]>() ?? 
                             throw new InvalidOperationException("JWT Audiences not configured.");

        if (allowedOrigins.Any())
        {
            policyBuilder.WithOrigins(allowedOrigins) //Permite solo los orígenes configurados
                .AllowAnyMethod() //Puedes ajustar los métodos según tu necesidad
                .AllowAnyHeader(); //Permitir solo los encabezados necesarios si aplica
        }
        else
        {
            throw new InvalidOperationException("No se configuraron orígenes válidos en JWT:Audiences.");
        }
    });
});

//Registering Services
builder.Services.Configure<AppSettings>(builder.Configuration);
builder.Services.AddTransient<UserDataSeeder>();
builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IPersonService, PersonService>();

builder.Services.AddAutoMapper(config =>
{
    //configuring the mapping perfiles
    config.AddProfile<PersonProfile>();
   

});

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseCors("AllowConfiguredOrigins");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Aplicar migraciones y sembrar datos (asíncronamente)
await ApplyMigrationsAndSeedDataAsync(app);

app.Run();

static async Task ApplyMigrationsAndSeedDataAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (dbContext.Database.GetPendingMigrations().Any())
    {
        await dbContext.Database.MigrateAsync();
    }

    var userDataSeeder = scope.ServiceProvider.GetRequiredService<UserDataSeeder>();
    await userDataSeeder.SeedAsync();
}