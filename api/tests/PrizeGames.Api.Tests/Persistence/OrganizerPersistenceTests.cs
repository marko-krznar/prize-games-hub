using Microsoft.EntityFrameworkCore;
using PrizeGames.Domain.Entities;
using PrizeGames.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace PrizeGames.Api.Tests.Persistence;

public class OrganizerPersistenceTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine")
        .Build();

    private DbContextOptions<AppDbContext> _options = null!;

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_postgres.GetConnectionString())
            .Options;

        await using var context = new AppDbContext(_options);
        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await _postgres.DisposeAsync();
    }

    [Fact]
    public async Task SaveOrganizer_CanBeReadBySlug()
    {
        var now = DateTimeOffset.UtcNow;
        var organizer = new Organizer
        {
            Id = Guid.NewGuid(),
            Name = "Konzum",
            Slug = "konzum",
            WebUrl = "https://www.konzum.hr",
            LogoUrl = "https://www.konzum.hr/logo.png",
            CreatedAt = now,
            UpdatedAt = now
        };

        await using (var writeContext = new AppDbContext(_options))
        {
            writeContext.Organizers.Add(organizer);
            await writeContext.SaveChangesAsync();
        }

        await using var readContext = new AppDbContext(_options);
        var loaded = await readContext.Organizers
            .SingleOrDefaultAsync(o => o.Slug == "konzum");

        Assert.NotNull(loaded);
        Assert.Equal(organizer.Id, loaded.Id);
        Assert.Equal("Konzum", loaded.Name);
        Assert.Equal("konzum", loaded.Slug);
        Assert.Equal("https://www.konzum.hr", loaded.WebUrl);
    }

    [Fact]
    public async Task SaveTwoOrganizersWithSameSlug_ThrowsDbUpdateException()
    {
        var now = DateTimeOffset.UtcNow;
        var first = new Organizer
        {
            Id = Guid.NewGuid(),
            Name = "Plodine",
            Slug = "plodine",
            CreatedAt = now,
            UpdatedAt = now
        };
        var second = new Organizer
        {
            Id = Guid.NewGuid(),
            Name = "Plodine Duplicate",
            Slug = "plodine",
            CreatedAt = now,
            UpdatedAt = now
        };

        await using var context = new AppDbContext(_options);
        context.Organizers.Add(first);
        await context.SaveChangesAsync();

        context.Organizers.Add(second);
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }
}
