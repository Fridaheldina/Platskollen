using Microsoft.EntityFrameworkCore;
using System.Globalization;
using NetTopologySuite.IO;
using Platskollen.Contracts;

public class PlaceService : IPlaceService
{
    private readonly PlaceDb _placeDb;

    public PlaceService(PlaceDb placeDb)
    {
        _placeDb = placeDb;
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
        //skapar ny plats
        Place placeDb = new();

        placeDb.Name = request.Name;
        placeDb.Category = request.Category;
        placeDb.Description = request.Description;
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





// //ta bort en plats via id
// places.MapDelete("/{id}", async (int id, PlaceDb db) =>
// {
//     var place = await db.Places.FindAsync(id);
//     if (place is null) return Results.NotFound();

//     db.Places.Remove(place);
//     await db.SaveChangesAsync();
//     return Results.NoContent();
// });
