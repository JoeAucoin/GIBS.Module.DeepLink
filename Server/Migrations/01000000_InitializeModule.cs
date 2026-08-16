using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using GIBS.Module.DeepLink.Migrations.EntityBuilders;
using GIBS.Module.DeepLink.Repository;

namespace GIBS.Module.DeepLink.Migrations
{
    [DbContext(typeof(DeepLinkContext))]
    [Migration("GIBS.Module.DeepLink.01.00.00.00")]
    public class InitializeModule : MultiDatabaseMigration
    {
        public InitializeModule(IDatabase database) : base(database)
        {
        }

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var categoryEntityBuilder = new CategoryEntityBuilder(migrationBuilder, ActiveDatabase);
            categoryEntityBuilder.Create();

            var entityBuilder = new DeepLinkEntityBuilder(migrationBuilder, ActiveDatabase);
            entityBuilder.Create();
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            var entityBuilder = new DeepLinkEntityBuilder(migrationBuilder, ActiveDatabase);
            entityBuilder.Drop();

            var categoryEntityBuilder = new CategoryEntityBuilder(migrationBuilder, ActiveDatabase);
            categoryEntityBuilder.Drop();
        }
    }
}
