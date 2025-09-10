using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Yarp.ReverseProxy;

var builder = WebApplication.CreateBuilder(args);

// Controllers (para o /auth/login)
builder.Services.AddControllers();

// JWT Auth
var jwtKey = builder.Configuration["Jwt:Key"]!;
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = !string.IsNullOrEmpty(jwtIssuer),
            ValidateAudience = !string.IsNullOrEmpty(jwtAudience),
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// YARP
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddTransforms(builderContext => {
        // Copia explicitamente o header Authorization para a requisição ao destino caso exista
        builderContext.AddRequestTransform(async transformContext => {
            if (transformContext.HttpContext.Request.Headers.TryGetValue("Authorization", out var auth))
            {
                // tenta adicionar sem validação (mantém o prefixo Bearer)
                transformContext.ProxyRequest.Headers.TryAddWithoutValidation("Authorization", (string)auth);
            }
            await System.Threading.Tasks.Task.CompletedTask;
        });
    });

var app = builder.Build();

app.UseHttpsRedirection();

// Auth antes do proxy
app.UseAuthentication();
app.UseAuthorization();

// endpoint de login (controller)
app.MapControllers();

// Tudo que for proxied exige JWT
app.MapReverseProxy().RequireAuthorization();

app.Run();
