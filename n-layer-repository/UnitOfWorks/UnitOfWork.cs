using n_layer_core.Interfaces.UnitOfWorks;
using n_layer_repository;

namespace App.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public void Commit() => context.SaveChanges();
    public async Task CommitAsync() => await context.SaveChangesAsync();
}
