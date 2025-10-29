using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PortalSolicitacaoOrcamentos.Application.Infrastructure.Security;
using PortalSolicitacaoOrcamentos.Application.Infrastructure.Security.Models;
using PortalSolicitacaoOrcamentos.Application.Interfaces;
using PortalSolicitacaoOrcamentos.Application.Services;
using PortalSolicitacaoOrcamentos.Domain.Interfaces.Repositories;
using PortalSolicitacaoOrcamentos.Domain.Interfaces.Services;
using PortalSolicitacaoOrcamentos.Domain.Services;
using PortalSolicitacaoOrcamentos.Infrastructure.Classes;
using PortalSolicitacaoOrcamentos.Infrastructure.Contexts;
using PortalSolicitacaoOrcamentos.Infrastructure.Repositories;
using PortalSolicitacaoOrcamentos.Server.Services;
using System.Text;
using static PortalSolicitacaoOrcamentos.Infrastructure.Contexts.SolicitacaoOrcamentosContext;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc(name: "v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Portal Solicitações TID", Version = "v1" });

    var securitySchema = new OpenApiSecurityScheme
    {
        Description = "O esquema usa o Bearer token. Exemplo: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };
    c.AddSecurityDefinition("Bearer", securitySchema);

    OpenApiSecurityRequirement securityRequirement = new()
    {
        { securitySchema, new[] { "Bearer" } }
    };
    c.AddSecurityRequirement(securityRequirement);
});


IConfigurationSection settingsSection = builder.Configuration.GetSection("Settings");
IConfigurationSection connectionSettingsSection = builder.Configuration.GetSection("ConnectionSettings");
ConnectionSettings connectionSettings = connectionSettingsSection.Get<ConnectionSettings>() ?? throw new Exception("ConnectionSettings não encontrado!");

builder.Services.Configure<AppSettings>(settingsSection);
builder.Services.AddSqlServer<SolicitacaoOrcamentosContext>(connectionSettings.GetConnectionString("SolicitacaoOrcamentos"));
builder.Services.AddSqlServer<EXETPSContext>(connectionSettings.GetConnectionString("TID_EXETPS"));
builder.Services.AddScoped<SolicitacaoOrcamentosContextInitialiser>();

#region Services
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IAuthorizationApplicationService, AuthorizationApplicationService>();
builder.Services.AddScoped<IOrcamentoApplicationService, OrcamentoApplicationService>();
#endregion

#region Repositories
builder.Services.AddScoped<IContrAcessoRepository, ContrAcessoRepository>();
builder.Services.AddScoped<IUsuarioPortalWebRepository, UsuarioPortalWebRepository>();
builder.Services.AddScoped<IOrcamentoRepository, OrcamentoRepository>();
#endregion

#region Server Services
builder.Services.AddScoped<ITokenService, TokenService>();
#endregion

AppSettings? appSettings = settingsSection.Get<AppSettings>();

byte[] JWTSecret = Encoding.ASCII.GetBytes(appSettings?.JWTSecret ?? "");
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(JWTSecret),
        ValidateIssuer = false,
        ValidateAudience = false,
        ClockSkew = TimeSpan.Zero
    };
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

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

app.MapFallbackToFile("/index.html");

app.Run();
