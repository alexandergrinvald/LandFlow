namespace LandFlow.Application.Parcels;

public enum CreateParcelStatus
{
    Created,
    ProjectNotFound,
    DuplicateCadastralNumber,
    InvalidRequest
}

public sealed record CreateParcelResult(
    CreateParcelStatus Status,
    Guid? ParcelId = null,
    string? Error = null)
{
    public static CreateParcelResult Created(Guid parcelId) =>
        new(CreateParcelStatus.Created, parcelId);

    public static CreateParcelResult ProjectNotFound() =>
        new(CreateParcelStatus.ProjectNotFound);

    public static CreateParcelResult DuplicateCadastralNumber() =>
        new(CreateParcelStatus.DuplicateCadastralNumber);

    public static CreateParcelResult InvalidRequest(string error) =>
        new(CreateParcelStatus.InvalidRequest, Error: error);
}
