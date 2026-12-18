using Microsoft.EntityFrameworkCore;
using System.Globalization;
using NetTopologySuite.IO;
using Platskollen.Contracts;
using NetTopologySuite.Geometries;

public class PlaceService : IPlaceService
{
    private readonly PlaceDb _placeDb;
    private readonly IAddressService _addressService;

    public PlaceService(PlaceDb placeDb, IAddressService addressService)
    {
        _placeDb = placeDb;
        _addressService = addressService;
    }

    //hämtar alla platser
    public async Task<List<PlaceDto>> GetAllAsync(CancellationToken ct)
    {
        return (await _placeDb.Places.AsNoTracking().ToListAsync(ct)).Select(p => p.ToDto()).ToList();
    }

    //hämtar en plats med ett id
    public async Task<PlaceDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _placeDb.Places
        .AsNoTracking()
        .FirstOrDefaultAsync(p => p.Id == id, ct) is { } place
            ? place.ToDto()
            : null;
    }


    //skapa plats
    public async Task<(PlaceDto? Place, string? Error)> CreateAsync(
        CreatePlaceDto request,
        CancellationToken ct)
    {

        try
        {
            //skapar ny plats
            Place placeDb = new();

            placeDb.Name = request.Name;
            placeDb.Category = request.Category;
            placeDb.Description = request.Description;
            placeDb.Address = request.Address;
            placeDb.CreatedAt = DateTime.UtcNow;

            //kontrollerar vilken typ av geometri som skickas
            if (request.GeometryType == "Point")
            {
                if (request.Latitude == null || request.Longitude == null)
                {
                    return (null, "En punkt måste ha latitude och longitud");
                }

                //omvandlar koordinaterna till wkt och sedan till en geometri
                var point = new WKTReader().Read(
                    string.Format(
                        CultureInfo.InvariantCulture,
                        "POINT ({0} {1})",
                        request.Longitude,
                        request.Latitude));

                point.SRID = 4326;

                placeDb.Geometry = point;

            }
            else if (request.GeometryType == "Polygon")
            {
                if (string.IsNullOrWhiteSpace(request.Wkt))
                {
                    return (null, "En polygon måste ha WKT");
                }

                //omvandlar wkt till en geometri
                var polygon = new WKTReader().Read(request.Wkt);
                polygon.SRID = 4326;

                //hämtar en punkt som garanterat ligger inuti polygonen
                var interiorPoint = polygon.InteriorPoint;

                //hämtar närmaste adress inom 1000m från punkten
                placeDb.Address = await _addressService.GetAddressAsync(
                    interiorPoint.AsText(),
                    "4326",
                    ct);

                //sparar polygonens geometri på platsen
                placeDb.Geometry = polygon;
            }
            else
            {
                return (null, "Ogiltig geometrityp");
            }
            //sparar platsen i databasen
            _placeDb.Places.Add(placeDb);
            await _placeDb.SaveChangesAsync(ct);
            //omvandlar den sparade platsen till en DTO och returnerar den
            return (placeDb.ToDto(), null);
        }
        catch (Exception ex)
        {
            return (null, $"Kunde inte spara platsen: {ex.Message}");
        }
    }

    //hämtar adressen för en plats baserat på latitude och longitude
    public async Task<string?> GetAddressAsync(
    double latitude,
    double longitude,
    CancellationToken ct)
    {
        // Omvandlar koordinaterna till en punkt med SRID 4326
        var point = new Point(longitude, latitude)
        {
            SRID = 4326
        };

        // Hämtar adressen från adressservicen
        return await _addressService.GetAddressAsync(
            point.AsText(),
            "4326",
            ct);
    }



    //hämtar adress från centrumpunkten på en polygon
    public async Task<string?> GetPolygonAddressAsync(
        string wkt,
        CancellationToken ct)
    {
        //omvandlar polygonens WKT-sträng till en geometri
        var polygon = new WKTReader().Read(wkt);

        //anger koordinatsystemet WGS84
        polygon.SRID = 4326;

        //hämtar en punkt som ligger inuti polygonen
        var interiorPoint = polygon.InteriorPoint;

        //hämtar närmsta adress inom 1000m från punkten
        return await _addressService.GetAddressAsync(
            interiorPoint.AsText(),
            "4326",
            ct);
    }



    //uppdatera en plats
    public async Task<(PlaceDto? Place, string? Error)> UpdateAsync(
        int id,
        UpdatePlaceDto request,
        CancellationToken ct)
    {
        //hämtar platsen med det angivna id:t
        var place = await _placeDb.Places
        .FirstOrDefaultAsync(p => p.Id == id, ct);
        //kontrollerar om platsen finns
        if (place == null)
        {
            return (null, "Platsen hittades inte");
        }

        //uppdaterar informationen om platsen
        place.Name = request.Name;
        place.Category = request.Category;
        place.Description = request.Description;

        //sparar ändringarna i databasen
        await _placeDb.SaveChangesAsync(ct);
        return (place.ToDto(), null);
    }

    //söker efter platser som ligger inom eller överlappar ett område
    public async Task<(List<PlaceDto>? Places, string? Error)> SearchWithinAsync(
        string wkt,
        CancellationToken ct)
    {
        Geometry searchArea;

        try
        {
            //omvandlar WKT-strängen till en geometri
            searchArea = new WKTReader().Read(wkt);
        }
        catch (Exception ex) when (ex is ParseException or ArgumentException)
        {
            //parseException = felaktig syntax, ArgumentException = t.ex polygon som inte är stängd
            return (null, "Sökområdett har ogiltig WKT");
        }
        //sökområdet måste vara een giltif polygon (inte t.ex en linje eller självkorsande)
        if (searchArea is not Polygon || !searchArea.IsValid)
        {
            return (null, "Sökområdet måste vara en giltig polygon");
        }
        //Samma koordinatsystem som dom sparade platsern, annars ger SQL server inga träffar
        searchArea.SRID = 4326;

        //databasen gör den spatiala jämförelsen (STIntersects)
        var places = await _placeDb.Places
        .AsNoTracking()
        .Where(p => p.Geometry.Intersects(searchArea))
        .ToListAsync(ct);

        return (places.Select(p => p.ToDto()).ToList(), null);
    }



    //ta bort en plats via id
    public async Task<(PlaceDto? Place, string? Error)> DeleteAsync(
        int id,
        CancellationToken ct)
    {
        //hämtar platsen med det angivna id:t
        var place = await _placeDb.Places
        .FirstOrDefaultAsync(p => p.Id == id, ct);

        //kontrollerar om platsen finns
        if (place == null)
        {
            return (null, "Platsen hittades inte");
        }

        //tar bort platsen från databasen
        _placeDb.Places.Remove(place);
        await _placeDb.SaveChangesAsync(ct);

        //omvandlar den borttagna platsen till en dto och returnerar den
        return (place.ToDto(), null);
    }
}