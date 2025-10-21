using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.Repository;
using Scrutor;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// ? Register Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//// ? Add DbContext
builder.Services.AddDbContext<PWSEntities>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IDbFactory, DbFactory>();
builder.Services.AddScoped<IUnitofWork, UnitofWork>();

builder.Services.Scan(scan => scan
.FromAssemblies(
    typeof(tblCensusCompleteData).Assembly,  //DataAccess.dll
    typeof(Service.Services.tblMobileUserService).Assembly)  //Services.dll
.AddClasses()
.AsImplementedInterfaces()
.WithScopedLifetime());

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "CIM API v1");
    options.RoutePrefix = string.Empty; // ?? Opens Swagger directly at root (no /swagger needed)
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
