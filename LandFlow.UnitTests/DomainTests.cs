using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LandFlow.Domain;
using Xunit;

namespace LandFlow.UnitTests;

public sealed class DomainTests
{
    [Fact]
    public void CadastralNumber_NormalizesValue_AndComparesByValue()
    {
        // Arrange & Act
        var first = new CadastralNumber(" il-100-20 ");
        var second = new CadastralNumber("IL-100-20");

        // Assert
        Assert.Equal("IL-100-20", first.Value);
        Assert.Equal(first, second);
    }

    [Fact]
    public void CadastralNumber_ThrowsArgumentException_WhenValueIsWhitespace()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new CadastralNumber("   "));
    }

    [Fact]
    public void Project_AddsParcel_AndThrowsWhenDuplicateCadastralNumberAdded()
    {
        // Arrange
        var project = new Project(
            Guid.NewGuid(),
            "North Sector Cadastral Project",
            DateTime.UtcNow);

        var parcel1 = new Parcel(
            Guid.NewGuid(),
            new CadastralNumber("IL-100-20"),
            450.5m);

        var parcel2 = new Parcel(
            Guid.NewGuid(),
            new CadastralNumber(" il-100-20 "),
            600.0m);

        // Act
        project.AddParcel(parcel1);

        // Assert
        Assert.Single(project.Parcels);
        Assert.Throws<DuplicateCadastralNumberException>(() => project.AddParcel(parcel2));
        Assert.Single(project.Parcels);
    }
}

