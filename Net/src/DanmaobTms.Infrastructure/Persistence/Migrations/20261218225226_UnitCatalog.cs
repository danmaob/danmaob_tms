using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DanmaobTms.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UnitCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Units",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EconomicNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Model = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PermitType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PermitNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VehicleConfiguration = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WeightTons = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Plate = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    ModelYear = table.Column<int>(type: "int", nullable: false),
                    LiabilityInsurer = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LiabilityPolicy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    EnvironmentalInsurer = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EnvironmentalPolicy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Ownership = table.Column<int>(type: "int", nullable: false),
                    LessorName = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    LessorRfc = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    LessorForeignTaxId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    LessorTaxResidence = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    LessorTransportPart = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Units", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Units_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Units_TenantId_EconomicNumber",
                table: "Units",
                columns: new[] { "TenantId", "EconomicNumber" },
                unique: true,
                filter: "[IsActive] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Units");
        }
    }
}
