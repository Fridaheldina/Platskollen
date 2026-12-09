using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;

var builder = WebApplication.CreateBuilder(args);

//anslutniingen till sql server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<PlaceDb>(options => options.UseSqlServer(connectionString, o => o.UseNetTopologySuite()));
builder.Services.AddScoped<IPlaceService, PlaceService>();
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddOptions<GeocodingOptions>()
	.BindConfiguration(GeocodingOptions.SectionName)
	.ValidateDataAnnotations()
	.ValidateOnStart();

//Geocoding inställningar, http klient för geocoding
builder.Services.AddHttpClient<IGeocodingClient, GeocodingClient>((services, client) =>
{
    GeocodingOptions options = services.GetRequiredService<IOptions<GeocodingOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);

    string credentials = Convert.ToBase64String(
        Encoding.UTF8.GetBytes($"{options.Username}:{options.Password}"));
    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Basic", credentials);
});

//ProblemDetails
builder.Services.AddProblemDetails();

var app = builder.Build();

//felhantering
app.UseExceptionHandler(); //oväntat fel -> 500
app.UseStatusCodePages(); //förväntat fel -> 400, 404 etc
//Serverar index.html och app.js från mappen wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();
//endpoints
app.MapPlaceEndpoints();

app.Run();

//record för requesten
record SearchRequest(string Wkt);
