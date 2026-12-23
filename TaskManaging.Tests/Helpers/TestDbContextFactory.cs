using Microsoft.EntityFrameworkCore;
using TaskManaging.Api.Data;

namespace TaskManaging.Tests.Helpers
{
    public static class TestDbContextFactory
    {
        public static TaskDbContext Create()
        {
            var options = new DbContextOptionsBuilder<TaskDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new TaskDbContext(options);
        }
    }
}