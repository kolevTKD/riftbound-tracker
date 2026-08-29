using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiftboundTracker.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "Sets",
            //    columns: table => new
            //    {
            //        SetId = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        SetName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
            //        Acronym = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
            //        ReleaseDate = table.Column<DateOnly>(type: "date", nullable: true),
            //        CardsCount = table.Column<int>(type: "int", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK__Sets__7E08471D1479C431", x => x.SetId);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Cards",
            //    columns: table => new
            //    {
            //        CardId = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        CardName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
            //        SetId = table.Column<int>(type: "int", nullable: false),
            //        SequenceNumber = table.Column<int>(type: "int", nullable: false),
            //        CardType = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
            //        EnergyCost = table.Column<int>(type: "int", nullable: true),
            //        PowerCost = table.Column<int>(type: "int", nullable: true),
            //        Might = table.Column<int>(type: "int", nullable: true),
            //        Effect = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
            //        Rarity = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: false),
            //        IsAltArt = table.Column<bool>(type: "bit", nullable: false),
            //        IsSigned = table.Column<bool>(type: "bit", nullable: false),
            //        VariantSuffix = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK__Cards__55FECDAE0AF50D07", x => x.CardId);
            //        table.ForeignKey(
            //            name: "FK__Cards__SetId__4D94879B",
            //            column: x => x.SetId,
            //            principalTable: "Sets",
            //            principalColumn: "SetId");
            //    });

            //migrationBuilder.CreateTable(
            //    name: "CollectionEntries",
            //    columns: table => new
            //    {
            //        CardId = table.Column<int>(type: "int", nullable: false),
            //        Quantity = table.Column<int>(type: "int", nullable: false),
            //        FoilQuantity = table.Column<int>(type: "int", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK__Collecti__55FECDAE9A804164", x => x.CardId);
            //        table.ForeignKey(
            //            name: "FK__Collectio__CardI__6FE99F9F",
            //            column: x => x.CardId,
            //            principalTable: "Cards",
            //            principalColumn: "CardId");
            //    });

            //migrationBuilder.CreateIndex(
            //    name: "UQ_Cards_Set_Sequence_Variant",
            //    table: "Cards",
            //    columns: new[] { "SetId", "SequenceNumber", "VariantSuffix" },
            //    unique: true,
            //    filter: "[VariantSuffix] IS NOT NULL");

            //migrationBuilder.CreateIndex(
            //    name: "UQ__Sets__CE4C9173E91C9E69",
            //    table: "Sets",
            //    column: "Acronym",
            //    unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CollectionEntries");

            migrationBuilder.DropTable(
                name: "Cards");

            migrationBuilder.DropTable(
                name: "Sets");
        }
    }
}
