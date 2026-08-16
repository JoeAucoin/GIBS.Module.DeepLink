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
        private const string _entityTableName = "GIBS_DeepLink";
        private readonly PrimaryKey<DeepLinkEntityBuilder> _primaryKey = new("PK_GIBS_DeepLink", x => x.DeepLinkId);
        private readonly ForeignKey<DeepLinkEntityBuilder> _moduleForeignKey = new("FK_GIBS_DeepLink_Module", x => x.ModuleId, "Module", "ModuleId", ReferentialAction.Cascade);
        private readonly ForeignKey<DeepLinkEntityBuilder> _categoryForeignKey = new("FK_GIBS_DeepLink_Category", x => x.CategoryId, "GIBS_DeepLink_Category", "CategoryId", ReferentialAction.NoAction);
        public DeepLinkEntityBuilder(MigrationBuilder migrationBuilder, IDatabase database) : base(migrationBuilder, database)
        {
            EntityTableName = _entityTableName;
            PrimaryKey = _primaryKey;
            ForeignKeys.Add(_moduleForeignKey);
            ForeignKeys.Add(_categoryForeignKey);
        }

        protected override DeepLinkEntityBuilder BuildTable(ColumnsBuilder table)
        {
            DeepLinkId = AddAutoIncrementColumn(table,"DeepLinkId");
            ModuleId = AddIntegerColumn(table,"ModuleId");
            CategoryId = AddIntegerColumn(table, "CategoryId");
            Name = AddMaxStringColumn(table,"Name");
            Url = AddStringColumn(table, "Url", 400, false);
            Description = AddMaxStringColumn(table, "Description", true);
            Slug = AddStringColumn(table, "Slug", 400, false);
            ClickCount = AddIntegerColumn(table, "ClickCount", false, 0);
            IsActive = AddBooleanColumn(table, "IsActive", true);

            AddAuditableColumns(table);
            return this;
        }

        public OperationBuilder<AddColumnOperation> DeepLinkId { get; set; }
        public OperationBuilder<AddColumnOperation> ModuleId { get; set; }
        public OperationBuilder<AddColumnOperation> CategoryId { get; set; }
        public OperationBuilder<AddColumnOperation> Name { get; set; }
        public OperationBuilder<AddColumnOperation> Url { get; set; }
        public OperationBuilder<AddColumnOperation> Description { get; set; }
        public OperationBuilder<AddColumnOperation> Slug { get; set; }
        public OperationBuilder<AddColumnOperation> ClickCount { get; set; }
        public OperationBuilder<AddColumnOperation> IsActive { get; set; }

    }
}
