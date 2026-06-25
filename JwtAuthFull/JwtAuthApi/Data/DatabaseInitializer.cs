using JwtAuthApi.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace JwtAuthApi.Data
{
    public static class DatabaseInitializer
    {
        private const string InitialMigrationId = "20260601011926_InitialCreate";

        public static void Initialize(AppDbContext dbContext, bool recreateDatabase, ILogger logger)
        {
            if (recreateDatabase)
                dbContext.Database.EnsureDeleted();

            if (UsersTableExistsWithoutMigrationHistory(dbContext))
            {
                logger.LogWarning("Corrigindo banco legado (Users sem histórico de migration).");
                BaselineInitialMigration(dbContext);
            }
            else
            {
                try
                {
                    dbContext.Database.Migrate();
                }
                catch (Exception ex) when (IsUsersTableAlreadyExists(ex))
                {
                    logger.LogWarning("Migration inicial já aplicada parcialmente; corrigindo histórico.");
                    BaselineInitialMigration(dbContext);
                }
            }

            SeedDefaultUsers(dbContext);
        }

        private static bool IsUsersTableAlreadyExists(Exception ex)
        {
            for (var current = ex; current != null; current = current.InnerException)
            {
                if (current is SqlException sql && sql.Number == 2714)
                    return true;
            }

            return false;
        }

        private static bool UsersTableExistsWithoutMigrationHistory(AppDbContext dbContext)
        {
            if (!dbContext.Database.CanConnect())
                return false;

            var usersExists = dbContext.Database
                .SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'Users'")
                .AsEnumerable()
                .FirstOrDefault() > 0;

            if (!usersExists)
                return false;

            var historyExists = dbContext.Database
                .SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'__EFMigrationsHistory'")
                .AsEnumerable()
                .FirstOrDefault() > 0;

            if (!historyExists)
                return true;

            var migrationApplied = dbContext.Database
                .SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM [__EFMigrationsHistory] WHERE [MigrationId] = {0}", InitialMigrationId)
                .AsEnumerable()
                .FirstOrDefault() > 0;

            return !migrationApplied;
        }

        private static void BaselineInitialMigration(AppDbContext dbContext)
        {
            dbContext.Database.ExecuteSqlRaw(
                """
                IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
                BEGIN
                    CREATE TABLE [__EFMigrationsHistory] (
                        [MigrationId] nvarchar(150) NOT NULL,
                        [ProductVersion] nvarchar(32) NOT NULL,
                        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
                    );
                END;

                IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = {0})
                    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
                    VALUES ({0}, {1});
                """,
                InitialMigrationId,
                "10.0.0");
        }

        private static void SeedDefaultUsers(AppDbContext dbContext)
        {
            if (!dbContext.Users.Any(u => u.Username.ToLower() == "admin"))
            {
                dbContext.Users.Add(new User
                {
                    Username = "admin",
                    Password = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = "admin"
                });
                dbContext.SaveChanges();
            }
        }
    }
}
