
using TodoApp.WebAPI.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Application ve Infrastructure servislerini ekleme
builder.Services.AddApplication();      // Extension method
builder.Services.AddInfrastructure(builder.Configuration);

//  Controller desteði
builder.Services.AddControllers();

//  Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//  Development ortamýnda Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

//  Controller route mapping
app.MapControllers();

app.Run();
