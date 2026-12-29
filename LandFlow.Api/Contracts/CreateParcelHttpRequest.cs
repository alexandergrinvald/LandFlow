namespace LandFlow.Api.Contracts;

public sealed record CreateParcelHttpRequest(
    string CadastralNumber,
    decimal AreaSqMeters);
