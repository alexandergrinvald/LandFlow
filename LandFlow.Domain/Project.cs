using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LandFlow.Domain;

public sealed class Project
{
    private readonly List<Parcel> _parcels = [];

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<Parcel> Parcels => _parcels.AsReadOnly();

    public Project(Guid id, string name, DateTime createdAtUtc)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Project id cannot be empty.", nameof(id));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Project name cannot be empty.", nameof(name));

        Id = id;
        Name = name.Trim();
        CreatedAtUtc = createdAtUtc;
    }

    public void AddParcel(Parcel parcel)
    {
        ArgumentNullException.ThrowIfNull(parcel);

        if (_parcels.Any(p => p.CadastralNumber == parcel.CadastralNumber))
        {
            throw new DuplicateCadastralNumberException(
                $"Parcel with cadastral number '{parcel.CadastralNumber}' already exists in project '{Id}'.");
        }

        _parcels.Add(parcel);
    }
}
