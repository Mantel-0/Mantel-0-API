using Mantel0.Repository;
using Mantel0API.Repository;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Mantel0");

builder.Services.AddScoped<IHosteleriaRepository, HosteleriaRepository>(provider =>
new HosteleriaRepository(connectionString));

builder.Services.AddScoped<IAlergenoRepository, AlergenoRepository>(provider =>
new AlergenoRepository(connectionString));
builder.Services.AddScoped<IOrganizacionRepository, OrganizacionRepository>(provider =>
new OrganizacionRepository(connectionString));

builder.Services.AddScoped<IPlatoRepository, PlatoRepository>(provider =>
new PlatoRepository(connectionString));

builder.Services.AddScoped<IPedidoRepository, PedidoRepository>(provider =>
new PedidoRepository(connectionString));


builder.Services.AddScoped<IIngredienteRepository, IngredienteRepository>(provider =>
new IngredienteRepository(connectionString));

builder.Services.AddScoped<ILoteDespensaRepository, LoteDespensaRepository>(provider =>
new LoteDespensaRepository(connectionString));
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.UseSwagger();
    //app.UseSwaggerUI();

    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();



//PlatoPrincipalController.InicializarDatos();
app.Run();
