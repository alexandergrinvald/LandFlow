using System.Collections.Concurrent;
using LandFlow.Application.Parcels;
using LandFlow.Domain;

namespace LandFlow.Infrastructure;

public sealed class InMemoryProjectRepository : IProjectRepository
{
    private readonly ConcurrentDictionary<Guid, Project> _projects = new();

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
        return Task.CompletedTask;
    }
}
