using RepositoryDemo.Domain.Abstractions;
using RepositoryDemo.Domain.Models;
using RepositoryDemo.Infrastructure.Logging;
using RepositoryDemo.Shared.Extensions;

namespace RepositoryDemo.Application.Services;

public class DemoService
{
    private readonly IRepository<User> _repository;
    private readonly Logger _logger;

    public DemoService(IRepository<User> repository, Logger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        await _repository.AddAsync(new User { Id = 1, Name = "Alice" });
        await _repository.AddAsync(new User { Id = 2, Name = null });

        var users = await _repository.GetAllAsync();
        var validUsers = users.WhereNotNull().ToList();

        _logger.Log("Users from repository:");
        foreach (var user in validUsers)
        {
            _logger.Log($"- {user.Id}: {user.Name}");
        }

        User? currentUser = null;
        _logger.Log(currentUser?.Name ?? "No user available");

        currentUser = new User { Id = 3, Name = "Bob" };
        _logger.Log(currentUser?.Name ?? "No user available");

        var optionalNames = new List<string?> { "Ana", null, "Carlos" };
        var names = optionalNames.WhereNotNull().ToList();

        _logger.Log("Filtered names:");
        foreach (var name in names)
        {
            _logger.Log($"- {name}");
        }

        _logger.Log("Done.");
    }
}
