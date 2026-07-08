using RepositoryDemo.Application.Services;
using RepositoryDemo.Domain.Abstractions;
using RepositoryDemo.Domain.Models;
using RepositoryDemo.Infrastructure.Logging;
using RepositoryDemo.Infrastructure.Repositories;

namespace RepositoryDemo;

internal class Program
{
    private static async Task Main(string[] args)
    {
        IRepository<User> repository = new Repository<User>();
        Logger logger = new();
        DemoService demoService = new(repository, logger);

        await demoService.RunAsync();
    }
}
