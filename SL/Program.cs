using System.Text;
using BL;
using DL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "yourdomain.com",
            ValidAudience = "yourdomain.com",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Esta_es_la_contraseña_secreta_127"))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(option =>
            option.AddPolicy("MyPolicy", policy =>
            policy.WithOrigins("http://localhost:4200")
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader()
));

builder.Services.AddDbContext<LoginContext>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("LoginContext")));

builder.Services.AddScoped<IUsuario, BL.Usuario>();
builder.Services.AddScoped<IAuth, BL.Auth>();
builder.Services.AddScoped<IEstado, BL.Estado>();
builder.Services.AddScoped<IMunicipio, BL.Municipio>();
builder.Services.AddScoped<IColonia, BL.Colonia>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("MyPolicy");
app.UseRouting();
app.MapControllers();

app.UseAuthentication();
app.UseAuthorization();


app.Run();
