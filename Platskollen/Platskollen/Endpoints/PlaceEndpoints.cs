using Platskollen.Contracts;
public static class PlaceEndpoints
{
    public static RouteGroupBuilder MapPlaceEndpoints(this IEndpointRouteBuilder app)
    {
        var places = app.MapGroup("/api/places").WithTags("Places");

        //hämtar alla platser
        places.MapGet("/", (IPlaceService service, CancellationToken ct) => service.GetAllAsync(ct));

        //hämtar en plats med id
        places.MapGet("/{id:int}", async (int id, IPlaceService service, CancellationToken ct) =>
        await service.GetByIdAsync(id, ct) is { } place
        ? Results.Ok(place)
        : Results.NotFound());

        //skapar ny plats
        places.MapPost("/", async (CreatePlaceDto request, IPlaceService service, CancellationToken ct) =>
       {
           var result = await service.CreateAsync(request, ct);
           if (result.Error != null)
           {
               return Results.BadRequest(result.Error);
           }
           return Results.Created(
                $"/api/places/{result.Place!.Id}",
                result.Place);
       });

       //uppdatera en plats
         places.MapPut("/{id:int}", async (int id, UpdatePlaceDto request, IPlaceService service, CancellationToken ct) =>
          {
                var result = await service.UpdateAsync(id, request, ct);
                if (result.Error != null)
                {
                 return Results.BadRequest(result.Error);
                }
                return Results.Ok(result.Place);
          });

          //ta bort en plats via id
        places.MapDelete("/{id:int}", async (
            int id, 
            IPlaceService service, 
            CancellationToken ct) =>
          {
                var result = await service.DeleteAsync(id, ct);
                if (result.Error != null)
                {
                 return Results.NotFound(result.Error);
                }
                return Results.Ok(result.Place);
          });

              return places;
    }

}

