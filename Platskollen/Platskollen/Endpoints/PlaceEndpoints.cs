
using Platskollen.Contracts;

public static class PlaceEndpoints
{
    public static RouteGroupBuilder MapPlaceEndpoints(this IEndpointRouteBuilder app)
    {
        var places = app.MapGroup("/api/places").WithTags("Places");

        // GET - Hämtar alla platser
        places.MapGet("/", (IPlaceService service, CancellationToken ct) =>
            service.GetAllAsync(ct));

        // GET - Hämtar en plats med id
        places.MapGet("/{id:int}", async (
            int id,
            IPlaceService service,
            CancellationToken ct) =>
        {
            var place = await service.GetByIdAsync(id, ct);

            return place is not null
                ? Results.Ok(place)
                : Results.NotFound();
        });

        //GET - hämta närmaste adress utifrån latitude och longitude
        places.MapGet("/nearest-address", async (
            double latitude,
            double longitude,
            IPlaceService service,
            CancellationToken ct) =>
        {
            try
            {
                var address = await service.GetAddressAsync(latitude, longitude, ct);

                return Results.Ok(new { address });
            }
            catch (Exception ex)
            {
                return Results.Problem(
                    statusCode: 500,
                    title: "Kunde inte hämta adress",
                    detail: ex.Message);
            }
        });



        // POST - Skapar ny plats
        places.MapPost("/", async (
            CreatePlaceDto request,
            IPlaceService service,
            CancellationToken ct) =>
        {
            var errors = DtoValidator.Validate(request);

            Console.WriteLine($"Antal valideringsfel: {errors.Count}");
            Console.WriteLine($"Beskrivningens längd: {request.Description?.Length}");

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var result = await service.CreateAsync(request, ct);

            if (result.Error != null)
            {
                return Results.ValidationProblem(
                    new Dictionary<string, string[]>
                    {
                        ["request"] = [result.Error]
                    });
            }

            return Results.Created(
                $"/api/places/{result.Place!.Id}",
                result.Place);
        });

        // PUT - Uppdaterar en plats
        places.MapPut("/{id:int}", async (
            int id,
            UpdatePlaceDto request,
            IPlaceService service,
            CancellationToken ct) =>
        {

            var errors = DtoValidator.Validate(request);

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var result = await service.UpdateAsync(id, request, ct);

            if (result.Error != null)
            {
                return Results.Problem(
                    statusCode: 404,
                    title: "Platsen hittades inte",
                    detail: result.Error);
            }

            return Results.Ok(result.Place);
        });

        // DELETE - Tar bort en plats via id
        places.MapDelete("/{id:int}", async (
            int id,
            IPlaceService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteAsync(id, ct);

            if (result.Error != null)
            {
                return Results.Problem(
                    statusCode: 404,
                    title: "Platsen hittades inte",
                    detail: result.Error);
            }

            return Results.Ok(result.Place);
        });


        return places;
    }
}
