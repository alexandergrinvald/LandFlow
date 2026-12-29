namespace LandFlow.Application.Parcels;

public sealed record CreateParcelRequest(
    Guid ProjectId,
    string CadastralNumber,
    decimal AreaSqMeters);
