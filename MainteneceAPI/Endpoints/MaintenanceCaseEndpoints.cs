using MainteneceAPI.Models;
using MainteneceAPI.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MainteneceAPI.Endpoints;

public static class MaintenanceCaseEndpoints
{
    public static void MapMaintenanceCaseEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/maintenance-cases");

        group.MapGet("/", async Task<Results<Ok<IReadOnlyList<MaintenanceCaseResponse>>, BadRequest<string>>> (
            IMaintenanceCaseService service,
            CancellationToken cancellationToken,
            string sort = "id",
            string order = "asc") =>
        {
            if (sort is not ("id" or "name" or "date"))
            {
                return TypedResults.BadRequest("Sort must be id, name or date.");
            }

            if (order is not ("asc" or "desc"))
            {
                return TypedResults.BadRequest("Order must be asc or desc.");
            }

            var cases = await service.GetAllAsync(sort.ToLowerInvariant(), order.ToLowerInvariant(), cancellationToken);
            return TypedResults.Ok(cases);
        })
        .WithName("GetMaintenanceCases")
        .WithSummary("List maintenance cases")
        .WithDescription("Lists maintenance cases and can sort them by id, name or date.")
        .Produces<IReadOnlyList<MaintenanceCaseResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapGet("/{id:int}", async Task<Results<Ok<MaintenanceCaseResponse>, NotFound>> (
            int id,
            IMaintenanceCaseService service,
            CancellationToken cancellationToken) =>
        {
            var maintenanceCase = await service.GetByIdAsync(id, cancellationToken);
            return maintenanceCase is null
                ? TypedResults.NotFound()
                : TypedResults.Ok(maintenanceCase);
        })
        .WithName("GetMaintenanceCaseById")
        .WithSummary("Get a maintenance case")
        .WithDescription("Returns one maintenance case with full details.")
        .Produces<MaintenanceCaseResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", async Task<Results<Created<MaintenanceCaseResponse>, BadRequest>> (
            CreateMaintenanceCaseRequest request,
            IMaintenanceCaseService service,
            CancellationToken cancellationToken) =>
        {
            var maintenanceCase = await service.CreateAsync(request, cancellationToken);
            return TypedResults.Created(
                $"/api/maintenance-cases/{maintenanceCase.Id}",
                maintenanceCase);
        })
        .WithName("CreateMaintenanceCase")
        .WithSummary("Create a maintenance case")
        .Produces<MaintenanceCaseResponse>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapPut("/{id:int}", async Task<Results<Ok<MaintenanceCaseResponse>, NotFound, BadRequest>> (
            int id,
            UpdateMaintenanceCaseRequest request,
            IMaintenanceCaseService service,
            CancellationToken cancellationToken) =>
        {
            var maintenanceCase = await service.UpdateAsync(id, request, cancellationToken);
            return maintenanceCase is null
                ? TypedResults.NotFound()
                : TypedResults.Ok(maintenanceCase);
        })
        .WithName("UpdateMaintenanceCase")
        .WithSummary("Update a maintenance case")
        .Produces<MaintenanceCaseResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound>> (
            int id,
            IMaintenanceCaseService service,
            CancellationToken cancellationToken) =>
        {
            var deleted = await service.DeleteAsync(id, cancellationToken);
            return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
        })
        .WithName("DeleteMaintenanceCase")
        .WithSummary("Delete a maintenance case")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);
    }
}
