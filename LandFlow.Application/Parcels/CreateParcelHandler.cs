using LandFlow.Domain;

namespace LandFlow.Application.Parcels;

public sealed class CreateParcelHandler(IProjectRepository projects)
{
    public async Task<CreateParcelResult> HandleAsync(
        CreateParcelRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var project = await projects.GetByIdAsync(
            request.ProjectId,
            cancellationToken);

        if (project is null)
            return CreateParcelResult.ProjectNotFound();

        CadastralNumber cadastralNumber;
        Parcel parcel;

        try
        {
            cadastralNumber = new CadastralNumber(request.CadastralNumber);
            parcel = new Parcel(Guid.NewGuid(), cadastralNumber, request.AreaSqMeters);
        }
        catch (ArgumentException exception)
        {
            return CreateParcelResult.InvalidRequest(exception.Message);
        }

        try
        {
            project.AddParcel(parcel);
        }
        catch (DuplicateCadastralNumberException)
        {
            return CreateParcelResult.DuplicateCadastralNumber();
        }

        await projects.SaveChangesAsync(cancellationToken);

        return CreateParcelResult.Created(parcel.Id);
    }
}
