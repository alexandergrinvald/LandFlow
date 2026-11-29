namespace LandFlow.Domain;

public sealed class Parcel
{
    public Guid Id { get; private set; }
    public CadastralNumber CadastralNumber { get; private set; }
    public decimal AreaSqMeters { get; private set; }

    public Parcel(Guid id, CadastralNumber cadastralNumber, decimal areaSqMeters)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Parcel id cannot be empty.", nameof(id));

        ArgumentNullException.ThrowIfNull(cadastralNumber);

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(areaSqMeters);

        Id = id;
        CadastralNumber = cadastralNumber;
        AreaSqMeters = areaSqMeters;
    }
}
