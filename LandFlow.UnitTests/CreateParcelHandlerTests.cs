using LandFlow.Application.Parcels;
using LandFlow.Domain;

namespace LandFlow.UnitTests;

public sealed class CreateParcelHandlerTests
{
    [Fact]
    public async Task HandleAsync_CreatesParcel_WhenProjectExistsAndNumberIsUnique()
    {
        var project = CreateProject();
        var repository = new TestProjectRepository(project);
        var handler = new CreateParcelHandler(repository);

        var result = await handler.HandleAsync(
            new CreateParcelRequest(project.Id, "il-100-20", 450.5m),
            CancellationToken.None);

        Assert.Equal(CreateParcelStatus.Created, result.Status);
        Assert.NotNull(result.ParcelId);
        var parcel = Assert.Single(project.Parcels);
        Assert.Equal(result.ParcelId, parcel.Id);
        Assert.Equal("IL-100-20", parcel.CadastralNumber.Value);
        Assert.Equal(1, repository.SaveCount);
    }

    [Fact]
    public async Task HandleAsync_ReturnsProjectNotFound_WhenProjectDoesNotExist()
    {
        var repository = new TestProjectRepository();
        var handler = new CreateParcelHandler(repository);

        var result = await handler.HandleAsync(
            new CreateParcelRequest(Guid.NewGuid(), "IL-100-20", 450.5m),
            CancellationToken.None);

        Assert.Equal(CreateParcelStatus.ProjectNotFound, result.Status);
        Assert.Equal(0, repository.SaveCount);
    }

    [Fact]
    public async Task HandleAsync_ReturnsDuplicate_WhenCadastralNumberAlreadyExistsInProject()
    {
        var project = CreateProject();
        project.AddParcel(new Parcel(
            Guid.NewGuid(),
            new CadastralNumber("IL-100-20"),
            300m));

        var repository = new TestProjectRepository(project);
        var handler = new CreateParcelHandler(repository);

        var result = await handler.HandleAsync(
            new CreateParcelRequest(project.Id, " il-100-20 ", 450.5m),
            CancellationToken.None);

        Assert.Equal(CreateParcelStatus.DuplicateCadastralNumber, result.Status);
        Assert.Single(project.Parcels);
        Assert.Equal(0, repository.SaveCount);
    }

    [Fact]
    public async Task HandleAsync_ReturnsInvalidRequest_WhenCadastralNumberIsBlank()
    {
        var project = CreateProject();
        var repository = new TestProjectRepository(project);
        var handler = new CreateParcelHandler(repository);

        var result = await handler.HandleAsync(
            new CreateParcelRequest(project.Id, "   ", 450.5m),
            CancellationToken.None);

        Assert.Equal(CreateParcelStatus.InvalidRequest, result.Status);
        Assert.Empty(project.Parcels);
        Assert.Equal(0, repository.SaveCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task HandleAsync_ReturnsInvalidRequest_WhenAreaIsNotPositive(decimal areaSqMeters)
    {
        var project = CreateProject();
        var repository = new TestProjectRepository(project);
        var handler = new CreateParcelHandler(repository);

        var result = await handler.HandleAsync(
            new CreateParcelRequest(project.Id, "IL-100-20", areaSqMeters),
            CancellationToken.None);

        Assert.Equal(CreateParcelStatus.InvalidRequest, result.Status);
        Assert.Empty(project.Parcels);
        Assert.Equal(0, repository.SaveCount);
    }

    private static Project CreateProject() =>
        new(Guid.NewGuid(), "Test project", DateTime.UtcNow);

    private sealed class TestProjectRepository(params Project[] projects) : IProjectRepository
    {
        private readonly Dictionary<Guid, Project> _projects =
            projects.ToDictionary(project => project.Id);

        public int SaveCount { get; private set; }

        public Task<Project?> GetByIdAsync(
            Guid projectId,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _projects.TryGetValue(projectId, out var project);
            return Task.FromResult(project);
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            SaveCount++;
            return Task.CompletedTask;
        }
    }
}
