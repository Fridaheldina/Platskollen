using System.Globalization;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;

var builder = WebApplication.CreateBuilder(args);

//anslutniingen till sql server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<PlaceDb>(options => options.UseSqlServer(connectionString, o => o.UseNetTopologySuite()));
builder.Services.AddScoped<IPlaceService, PlaceService>();

var app = builder.Build();

//Serverar index.html och app.js från mappen wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapPlaceEndpoints();


app.Run();

//record för requesten
record SearchRequest(string Wkt);

