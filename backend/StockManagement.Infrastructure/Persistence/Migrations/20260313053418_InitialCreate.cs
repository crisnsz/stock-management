using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StockManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PaymentTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Code = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "INTEGER", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedByUserId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Code = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    ContactName = table.Column<string>(type: "TEXT", maxLength: 120, nullable: true),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 40, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 120, nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "INTEGER", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedByUserId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UnitsOfMeasure",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Code = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "INTEGER", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedByUserId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnitsOfMeasure", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Dni = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Username = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Password = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "INTEGER", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedByUserId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    SupplierId = table.Column<int>(type: "INTEGER", nullable: false),
                    UnitOfMeasureId = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "INTEGER", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedByUserId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_UnitsOfMeasure_UnitOfMeasureId",
                        column: x => x.UnitOfMeasureId,
                        principalTable: "UnitsOfMeasure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InventoryLots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LotNumber = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    SupplierId = table.Column<int>(type: "INTEGER", nullable: false),
                    QuantityAvailable = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    ProductionDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "INTEGER", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedByUserId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryLots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryLots_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryLots_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    InventoryLotId = table.Column<int>(type: "INTEGER", nullable: false),
                    QuantityReceived = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    UnitOfMeasureId = table.Column<int>(type: "INTEGER", nullable: false),
                    EnteredByUserId = table.Column<int>(type: "INTEGER", nullable: false),
                    SupplierId = table.Column<int>(type: "INTEGER", nullable: false),
                    SupplierContactPerson = table.Column<string>(type: "TEXT", maxLength: 120, nullable: true),
                    EntryDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ProductionDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "INTEGER", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedByUserId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockEntries_InventoryLots_InventoryLotId",
                        column: x => x.InventoryLotId,
                        principalTable: "InventoryLots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockEntries_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockEntries_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockEntries_UnitsOfMeasure_UnitOfMeasureId",
                        column: x => x.UnitOfMeasureId,
                        principalTable: "UnitsOfMeasure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockEntries_Users_EnteredByUserId",
                        column: x => x.EnteredByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockExits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    InventoryLotId = table.Column<int>(type: "INTEGER", nullable: false),
                    QuantityOut = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    UnitOfMeasureId = table.Column<int>(type: "INTEGER", nullable: false),
                    CustomerName = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    PaymentTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                    AmountReceived = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    ExitDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ProcessedByUserId = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "INTEGER", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedByUserId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockExits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockExits_InventoryLots_InventoryLotId",
                        column: x => x.InventoryLotId,
                        principalTable: "InventoryLots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockExits_PaymentTypes_PaymentTypeId",
                        column: x => x.PaymentTypeId,
                        principalTable: "PaymentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockExits_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockExits_UnitsOfMeasure_UnitOfMeasureId",
                        column: x => x.UnitOfMeasureId,
                        principalTable: "UnitsOfMeasure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockExits_Users_ProcessedByUserId",
                        column: x => x.ProcessedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "PaymentTypes",
                columns: new[] { "Id", "Code", "CreatedAt", "CreatedByUserId", "Description", "IsActive", "Name", "UpdatedAt", "UpdatedByUserId" },
                values: new object[,]
                {
                    { 1, "CASH", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Efectivo", true, "Cash", null, null },
                    { 2, "CARD", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Tarjeta", true, "Card", null, null },
                    { 3, "TRANSFER", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Transferencia", true, "Transfer", null, null }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "Code", "ContactName", "CreatedAt", "CreatedByUserId", "Email", "Name", "Phone", "Status", "UpdatedAt", "UpdatedByUserId" },
                values: new object[,]
                {
                    { 1, "DC", "Marcos Ruiz", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "central@example.com", "Distribuidora Central", "555-0101", 1, null, null },
                    { 2, "BN", "Luisa Mendez", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "norte@example.com", "Bebidas del Norte", "555-0102", 1, null, null },
                    { 3, "PL", "Carlos Perez", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "legacy@example.com", "Proveedor Legacy", "555-0103", 2, null, null }
                });

            migrationBuilder.InsertData(
                table: "UnitsOfMeasure",
                columns: new[] { "Id", "Code", "CreatedAt", "CreatedByUserId", "Description", "IsActive", "Name", "UpdatedAt", "UpdatedByUserId" },
                values: new object[,]
                {
                    { 1, "UNIT", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Unidad individual", true, "Unit", null, null },
                    { 2, "BOX", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Caja", true, "Box", null, null },
                    { 3, "BOTTLE", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Botella", true, "Bottle", null, null },
                    { 4, "PACK", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Paquete", true, "Pack", null, null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "CreatedByUserId", "Dni", "FirstName", "LastName", "Password", "Status", "UpdatedAt", "UpdatedByUserId", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "10000001", "Ana", "Admin", "admin123", 1, null, null, "admin" },
                    { 2, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "10000002", "Diego", "Ventas", "ventas123", 1, null, null, "ventas" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Code", "CreatedAt", "CreatedByUserId", "Name", "Status", "SupplierId", "UnitOfMeasureId", "UpdatedAt", "UpdatedByUserId" },
                values: new object[,]
                {
                    { 1, "1-1", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Arroz Premium", 1, 1, 2, null, null },
                    { 2, "1-2", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Frijol Rojo", 1, 1, 2, null, null },
                    { 3, "2-3", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Agua Mineral", 1, 2, 3, null, null },
                    { 4, "2-4", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Jugo Tropical", 3, 2, 4, null, null },
                    { 5, "1-5", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Azucar Morena", 2, 1, 1, null, null }
                });

            migrationBuilder.InsertData(
                table: "InventoryLots",
                columns: new[] { "Id", "CreatedAt", "CreatedByUserId", "ExpirationDate", "LotNumber", "ProductId", "ProductionDate", "QuantityAvailable", "SupplierId", "UpdatedAt", "UpdatedByUserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2027, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), "LOT-1-20260301090000", 1, new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), 42m, 1, null, null },
                    { 2, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2027, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), "LOT-2-20260301093000", 2, new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), 18m, 1, null, null },
                    { 3, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Utc), "LOT-3-20260302100000", 3, new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), 70m, 2, null, null },
                    { 4, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2026, 8, 15, 0, 0, 0, 0, DateTimeKind.Utc), "LOT-4-20260302103000", 4, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), 10m, 2, null, null }
                });

            migrationBuilder.InsertData(
                table: "StockEntries",
                columns: new[] { "Id", "CreatedAt", "CreatedByUserId", "EnteredByUserId", "EntryDate", "ExpirationDate", "InventoryLotId", "ProductId", "ProductionDate", "QuantityReceived", "SupplierContactPerson", "SupplierId", "UnitOfMeasureId", "UpdatedAt", "UpdatedByUserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, 1, new DateTime(2026, 3, 1, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, 1, new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), 50m, "Marcos Ruiz", 1, 2, null, null },
                    { 2, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, 1, new DateTime(2026, 3, 1, 9, 30, 0, 0, DateTimeKind.Utc), new DateTime(2027, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), 2, 2, new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), 20m, "Marcos Ruiz", 1, 2, null, null },
                    { 3, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, 2, new DateTime(2026, 3, 2, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Utc), 3, 3, new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), 80m, "Luisa Mendez", 2, 3, null, null },
                    { 4, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, 2, new DateTime(2026, 3, 2, 10, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 15, 0, 0, 0, 0, DateTimeKind.Utc), 4, 4, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), 15m, "Luisa Mendez", 2, 4, null, null }
                });

            migrationBuilder.InsertData(
                table: "StockExits",
                columns: new[] { "Id", "AmountReceived", "CreatedAt", "CreatedByUserId", "CustomerName", "ExitDate", "InventoryLotId", "PaymentTypeId", "ProcessedByUserId", "ProductId", "QuantityOut", "UnitOfMeasureId", "UpdatedAt", "UpdatedByUserId" },
                values: new object[,]
                {
                    { 1, 320m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Tienda Lopez", new DateTime(2026, 3, 3, 11, 0, 0, 0, DateTimeKind.Utc), 1, 1, 2, 1, 8m, 2, null, null },
                    { 2, 180m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Cafeteria Centro", new DateTime(2026, 3, 4, 12, 15, 0, 0, DateTimeKind.Utc), 3, 2, 2, 3, 10m, 3, null, null },
                    { 3, 90m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Mini Market Sur", new DateTime(2026, 3, 5, 15, 45, 0, 0, DateTimeKind.Utc), 4, 3, 1, 4, 5m, 4, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLots_LotNumber",
                table: "InventoryLots",
                column: "LotNumber");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLots_ProductId",
                table: "InventoryLots",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLots_SupplierId",
                table: "InventoryLots",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTypes_Code",
                table: "PaymentTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Code",
                table: "Products",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_SupplierId",
                table: "Products",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_UnitOfMeasureId",
                table: "Products",
                column: "UnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_StockEntries_EnteredByUserId",
                table: "StockEntries",
                column: "EnteredByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StockEntries_InventoryLotId",
                table: "StockEntries",
                column: "InventoryLotId");

            migrationBuilder.CreateIndex(
                name: "IX_StockEntries_ProductId",
                table: "StockEntries",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StockEntries_SupplierId",
                table: "StockEntries",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_StockEntries_UnitOfMeasureId",
                table: "StockEntries",
                column: "UnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_StockExits_InventoryLotId",
                table: "StockExits",
                column: "InventoryLotId");

            migrationBuilder.CreateIndex(
                name: "IX_StockExits_PaymentTypeId",
                table: "StockExits",
                column: "PaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StockExits_ProcessedByUserId",
                table: "StockExits",
                column: "ProcessedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StockExits_ProductId",
                table: "StockExits",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StockExits_UnitOfMeasureId",
                table: "StockExits",
                column: "UnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_Code",
                table: "Suppliers",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UnitsOfMeasure_Code",
                table: "UnitsOfMeasure",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StockEntries");

            migrationBuilder.DropTable(
                name: "StockExits");

            migrationBuilder.DropTable(
                name: "InventoryLots");

            migrationBuilder.DropTable(
                name: "PaymentTypes");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "UnitsOfMeasure");
        }
    }
}
