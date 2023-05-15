using webapi.Controllers;
using webapi.Services;
using webapi.DocumentModule;
using webapi.Data;
using Microsoft.EntityFrameworkCore;
using webapi.FeatureExtractors;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<Mrc2Context>(options => options.UseSqlite(builder.Configuration.GetConnectionString("mrc2db")));
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add beans
builder.Services.AddTransient<DocumentService>();
builder.Services.AddTransient<Mrc2Context>();
builder.Services.AddSingleton<FeatureExtractorService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

//This is ugly and shouldn't be left here. Preferably we make a service that takes this funtionality and also remembers the module names and classes
Type[] classNames = AppDomain.CurrentDomain.GetAssemblies()
 .SelectMany(t => t.GetTypes()
 .Where(t => t.IsClass && t.Namespace != null && t.Namespace.StartsWith("webapi.DocumentModule.Implementations"))).ToArray();

var list_of_modules = classNames.Select(t => (IModule)Activator.CreateInstance(t));
Console.WriteLine(list_of_modules.Count());
//

app.Run();
