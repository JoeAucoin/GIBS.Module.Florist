using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using Oqtane.Migrations.EntityBuilders;

namespace GIBS.Module.Florist.Migrations.EntityBuilders
{
    public class FloristEntityBuilder : AuditableBaseEntityBuilder<FloristEntityBuilder>
    {
        private const string _entityTableName = "GIBSFlorist";
        private readonly PrimaryKey<FloristEntityBuilder> _primaryKey = new("PK_GIBSFlorist", x => x.FloristId);
        private readonly ForeignKey<FloristEntityBuilder> _moduleForeignKey = new("FK_GIBSFlorist_Module", x => x.ModuleId, "Module", "ModuleId", ReferentialAction.Cascade);

        public FloristEntityBuilder(MigrationBuilder migrationBuilder, IDatabase database) : base(migrationBuilder, database)
        {
            EntityTableName = _entityTableName;
            PrimaryKey = _primaryKey;
            ForeignKeys.Add(_moduleForeignKey);
        }

        protected override FloristEntityBuilder BuildTable(ColumnsBuilder table)
        {
            FloristId = AddAutoIncrementColumn(table, "FloristId");
            ModuleId = AddIntegerColumn(table, "ModuleId");
            Name = AddMaxStringColumn(table, "Name");
            Code = AddStringColumn(table, "Code", 20, true);
            Dimensions = AddStringColumn(table, "Dimensions", 50, true);
            Price = AddDecimalColumn(table, "Price", 18, 2, true);
            Description = AddMaxStringColumn(table, "Description", true, true);
            ThumbnailImage = AddStringColumn(table, "ThumbnailImage", 255, true);
            DetailImage = AddStringColumn(table, "DetailImage", 255, true);
            ExtraLargeImage = AddStringColumn(table, "ExtraLargeImage", 255, true);
            DetailPageLink = AddStringColumn(table, "DetailPageLink", 255, true);
            ShoppingCartLink = AddStringColumn(table, "ShoppingCartLink", 255, true);
            Everyday = AddBooleanColumn(table, "Everyday", true);
            Birthday = AddBooleanColumn(table, "Birthday", true);
            Anniversary = AddBooleanColumn(table, "Anniversary", true);
            LoveAndRomance = AddBooleanColumn(table, "LoveAndRomance", true);
            GetWell = AddBooleanColumn(table, "GetWell", true);
            NewBaby = AddBooleanColumn(table, "NewBaby", true);
            ThankYou = AddBooleanColumn(table, "ThankYou", true);
            Sympathy = AddBooleanColumn(table, "Sympathy", true);
            Category = AddStringColumn(table, "Category", 255, true);
            AddAuditableColumns(table);
            return this;
        }

        public OperationBuilder<AddColumnOperation> FloristId { get; set; }
        public OperationBuilder<AddColumnOperation> ModuleId { get; set; }
        public OperationBuilder<AddColumnOperation> Name { get; set; }
        public OperationBuilder<AddColumnOperation> Code { get; set; }
        public OperationBuilder<AddColumnOperation> Dimensions { get; set; }
        public OperationBuilder<AddColumnOperation> Price { get; set; }
        public OperationBuilder<AddColumnOperation> Description { get; set; }
        public OperationBuilder<AddColumnOperation> ThumbnailImage { get; set; }
        public OperationBuilder<AddColumnOperation> DetailImage { get; set; }
        public OperationBuilder<AddColumnOperation> ExtraLargeImage { get; set; }
        public OperationBuilder<AddColumnOperation> DetailPageLink { get; set; }
        public OperationBuilder<AddColumnOperation> ShoppingCartLink { get; set; }
        public OperationBuilder<AddColumnOperation> Everyday { get; set; }
        public OperationBuilder<AddColumnOperation> Birthday { get; set; }
        public OperationBuilder<AddColumnOperation> Anniversary { get; set; }
        public OperationBuilder<AddColumnOperation> LoveAndRomance { get; set; }
        public OperationBuilder<AddColumnOperation> GetWell { get; set; }
        public OperationBuilder<AddColumnOperation> NewBaby { get; set; }
        public OperationBuilder<AddColumnOperation> ThankYou { get; set; }
        public OperationBuilder<AddColumnOperation> Sympathy { get; set; }
        public OperationBuilder<AddColumnOperation> Category { get; set; }
    }
}
