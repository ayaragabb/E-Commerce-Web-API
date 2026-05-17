using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Persistence.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrderTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "productOrderItems_ProductName",
                table: "OrderItems",
                newName: "Product_ProductName");

            migrationBuilder.RenameColumn(
                name: "productOrderItems_ProductId",
                table: "OrderItems",
                newName: "Product_ProductId");

            migrationBuilder.RenameColumn(
                name: "productOrderItems_PictureUrl",
                table: "OrderItems",
                newName: "Product_PictureUrl");

            migrationBuilder.RenameColumn(
                name: "OrderAddress_Street",
                table: "Order",
                newName: "Address_Street");

            migrationBuilder.RenameColumn(
                name: "OrderAddress_LastName",
                table: "Order",
                newName: "Address_LastName");

            migrationBuilder.RenameColumn(
                name: "OrderAddress_FirstName",
                table: "Order",
                newName: "Address_FirstName");

            migrationBuilder.RenameColumn(
                name: "OrderAddress_Country",
                table: "Order",
                newName: "Address_Country");

            migrationBuilder.RenameColumn(
                name: "OrderAddress_City",
                table: "Order",
                newName: "Address_City");

            migrationBuilder.RenameColumn(
                name: "EmailUser",
                table: "Order",
                newName: "UserEmail");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quntity",
                table: "OrderItems",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Product_ProductName",
                table: "OrderItems",
                newName: "productOrderItems_ProductName");

            migrationBuilder.RenameColumn(
                name: "Product_ProductId",
                table: "OrderItems",
                newName: "productOrderItems_ProductId");

            migrationBuilder.RenameColumn(
                name: "Product_PictureUrl",
                table: "OrderItems",
                newName: "productOrderItems_PictureUrl");

            migrationBuilder.RenameColumn(
                name: "Address_Street",
                table: "Order",
                newName: "OrderAddress_Street");

            migrationBuilder.RenameColumn(
                name: "Address_LastName",
                table: "Order",
                newName: "OrderAddress_LastName");

            migrationBuilder.RenameColumn(
                name: "Address_FirstName",
                table: "Order",
                newName: "OrderAddress_FirstName");

            migrationBuilder.RenameColumn(
                name: "Address_Country",
                table: "Order",
                newName: "OrderAddress_Country");

            migrationBuilder.RenameColumn(
                name: "Address_City",
                table: "Order",
                newName: "OrderAddress_City");

            migrationBuilder.RenameColumn(
                name: "UserEmail",
                table: "Order",
                newName: "EmailUser");

            migrationBuilder.AlterColumn<int>(
                name: "Quntity",
                table: "OrderItems",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }
    }
}
