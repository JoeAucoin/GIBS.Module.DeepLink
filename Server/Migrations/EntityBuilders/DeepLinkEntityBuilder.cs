using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using Oqtane.Migrations.EntityBuilders;

namespace GIBS.Module.DeepLink.Migrations.EntityBuilders
{
    public class DeepLinkEntityBuilder : AuditableBaseEntityBuilder<DeepLinkEntityBuilder>
    {
        private const string _entityTableName = "GIBSDeepLink";
        private readonly PrimaryKey<DeepLinkEntityBuilder> _primaryKey = new("PK_GIBSDeepLink", x => x.DeepLinkId);
        private readonly ForeignKey<DeepLinkEntityBuilder> _moduleForeignKey = new("FK_GIBSDeepLink_Module", x => x.ModuleId, "Module", "ModuleId", ReferentialAction.Cascade);

        public DeepLinkEntityBuilder(MigrationBuilder migrationBuilder, IDatabase database) : base(migrationBuilder, database)
        {
            EntityTableName = _entityTableName;
            PrimaryKey = _primaryKey;
            ForeignKeys.Add(_moduleForeignKey);
        }

        protected override DeepLinkEntityBuilder BuildTable(ColumnsBuilder table)
        {
            DeepLinkId = AddAutoIncrementColumn(table,"DeepLinkId");
            ModuleId = AddIntegerColumn(table,"ModuleId");
            Name = AddMaxStringColumn(table,"Name");
            AddAuditableColumns(table);
            return this;
        }

        public OperationBuilder<AddColumnOperation> DeepLinkId { get; set; }
        public OperationBuilder<AddColumnOperation> ModuleId { get; set; }
        public OperationBuilder<AddColumnOperation> Name { get; set; }
    }
}
