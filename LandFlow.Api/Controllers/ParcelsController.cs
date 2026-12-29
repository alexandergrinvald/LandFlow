using LandFlow.Api.Contracts;
using LandFlow.Application.Parcels;
using Microsoft.AspNetCore.Mvc;

namespace LandFlow.Api.Controllers;

[ApiController]
[Route("projects/{projectId:guid}/parcels")]
public sealed class ParcelsController(CreateParcelHandler handler) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        Guid projectId,
        CreateParcelHttpRequest request,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new CreateParcelRequest(
                projectId,
                request.CadastralNumber,
                request.AreaSqMeters),
            cancellationToken);

        return result.Status switch
        {
            CreateParcelStatus.Created => Created(
                $"/projects/{projectId}/parcels/{result.ParcelId}",
                new { id = result.ParcelId }),
            CreateParcelStatus.ProjectNotFound => NotFound(),
            CreateParcelStatus.DuplicateCadastralNumber => Conflict(new
            {
                error = "A parcel with this cadastral number already exists in the project."
            }),
            CreateParcelStatus.InvalidRequest => BadRequest(new { error = result.Error }),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}
