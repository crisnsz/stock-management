using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StockManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class LocalizeSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "InventoryLots",
                keyColumn: "Id",
                keyValue: 1,
                column: "LotNumber",
                value: "LOTE-1-20260301090000");

            migrationBuilder.UpdateData(
                table: "InventoryLots",
                keyColumn: "Id",
                keyValue: 2,
                column: "LotNumber",
                value: "LOTE-2-20260301093000");

            migrationBuilder.UpdateData(
                table: "InventoryLots",
                keyColumn: "Id",
                keyValue: 3,
                column: "LotNumber",
                value: "LOTE-3-20260302100000");

            migrationBuilder.UpdateData(
                table: "InventoryLots",
                keyColumn: "Id",
                keyValue: 4,
                column: "LotNumber",
                value: "LOTE-4-20260302103000");

            migrationBuilder.UpdateData(
                table: "PaymentTypes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "EFE", "Pago en efectivo", "Efectivo" });

            migrationBuilder.UpdateData(
                table: "PaymentTypes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "TAR", "Pago con tarjeta", "Tarjeta" });

            migrationBuilder.UpdateData(
                table: "PaymentTypes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "TRA", "Pago por transferencia", "Transferencia" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "Azúcar Morena");

            migrationBuilder.UpdateData(
                table: "StockEntries",
                keyColumn: "Id",
                keyValue: 3,
                column: "SupplierContactPerson",
                value: "Luisa Méndez");

            migrationBuilder.UpdateData(
                table: "StockEntries",
                keyColumn: "Id",
                keyValue: 4,
                column: "SupplierContactPerson",
                value: "Luisa Méndez");

            migrationBuilder.UpdateData(
                table: "StockExits",
                keyColumn: "Id",
                keyValue: 1,
                column: "CustomerName",
                value: "Tienda López");

            migrationBuilder.UpdateData(
                table: "StockExits",
                keyColumn: "Id",
                keyValue: 2,
                column: "CustomerName",
                value: "Cafetería Centro");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 2,
                column: "ContactName",
                value: "Luisa Méndez");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ContactName", "Name" },
                values: new object[] { "Carlos Pérez", "Proveedor Histórico" });

            migrationBuilder.UpdateData(
                table: "UnitsOfMeasure",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "Name" },
                values: new object[] { "UND", "Unidad" });

            migrationBuilder.UpdateData(
                table: "UnitsOfMeasure",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "Name" },
                values: new object[] { "CAJ", "Caja" });

            migrationBuilder.UpdateData(
                table: "UnitsOfMeasure",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Name" },
                values: new object[] { "BOT", "Botella" });

            migrationBuilder.UpdateData(
                table: "UnitsOfMeasure",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Name" },
                values: new object[] { "PAQ", "Paquete" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastName",
                value: "Administradora");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "InventoryLots",
                keyColumn: "Id",
                keyValue: 1,
                column: "LotNumber",
                value: "LOT-1-20260301090000");

            migrationBuilder.UpdateData(
                table: "InventoryLots",
                keyColumn: "Id",
                keyValue: 2,
                column: "LotNumber",
                value: "LOT-2-20260301093000");

            migrationBuilder.UpdateData(
                table: "InventoryLots",
                keyColumn: "Id",
                keyValue: 3,
                column: "LotNumber",
                value: "LOT-3-20260302100000");

            migrationBuilder.UpdateData(
                table: "InventoryLots",
                keyColumn: "Id",
                keyValue: 4,
                column: "LotNumber",
                value: "LOT-4-20260302103000");

            migrationBuilder.UpdateData(
                table: "PaymentTypes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "CASH", "Efectivo", "Cash" });

            migrationBuilder.UpdateData(
                table: "PaymentTypes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "CARD", "Tarjeta", "Card" });

            migrationBuilder.UpdateData(
                table: "PaymentTypes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Description", "Name" },
                values: new object[] { "TRANSFER", "Transferencia", "Transfer" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "Azucar Morena");

            migrationBuilder.UpdateData(
                table: "StockEntries",
                keyColumn: "Id",
                keyValue: 3,
                column: "SupplierContactPerson",
                value: "Luisa Mendez");

            migrationBuilder.UpdateData(
                table: "StockEntries",
                keyColumn: "Id",
                keyValue: 4,
                column: "SupplierContactPerson",
                value: "Luisa Mendez");

            migrationBuilder.UpdateData(
                table: "StockExits",
                keyColumn: "Id",
                keyValue: 1,
                column: "CustomerName",
                value: "Tienda Lopez");

            migrationBuilder.UpdateData(
                table: "StockExits",
                keyColumn: "Id",
                keyValue: 2,
                column: "CustomerName",
                value: "Cafeteria Centro");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 2,
                column: "ContactName",
                value: "Luisa Mendez");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ContactName", "Name" },
                values: new object[] { "Carlos Perez", "Proveedor Legacy" });

            migrationBuilder.UpdateData(
                table: "UnitsOfMeasure",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "Name" },
                values: new object[] { "UNIT", "Unit" });

            migrationBuilder.UpdateData(
                table: "UnitsOfMeasure",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "Name" },
                values: new object[] { "BOX", "Box" });

            migrationBuilder.UpdateData(
                table: "UnitsOfMeasure",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Name" },
                values: new object[] { "BOTTLE", "Bottle" });

            migrationBuilder.UpdateData(
                table: "UnitsOfMeasure",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Name" },
                values: new object[] { "PACK", "Pack" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastName",
                value: "Admin");
        }
    }
}
