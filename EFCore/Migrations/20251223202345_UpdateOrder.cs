using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCore.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "IsPaid",
                schema: "UserManagement",
                table: "OrderDetails",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                schema: "UserManagement",
                table: "OrderDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "UserManagement",
                table: "OrderDetails",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Order",
                schema: "UserManagement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Order", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                schema: "UserManagement",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_UserId",
                schema: "UserManagement",
                table: "OrderDetails",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDetails_AspNetUsers_UserId",
                schema: "UserManagement",
                table: "OrderDetails",
                column: "UserId",
                principalSchema: "UserManagement",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDetails_Order_OrderId",
                schema: "UserManagement",
                table: "OrderDetails",
                column: "OrderId",
                principalSchema: "UserManagement",
                principalTable: "Order",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderDetails_AspNetUsers_UserId",
                schema: "UserManagement",
                table: "OrderDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderDetails_Order_OrderId",
                schema: "UserManagement",
                table: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Order",
                schema: "UserManagement");

            migrationBuilder.DropIndex(
                name: "IX_OrderDetails_OrderId",
                schema: "UserManagement",
                table: "OrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_OrderDetails_UserId",
                schema: "UserManagement",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "IsPaid",
                schema: "UserManagement",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "OrderId",
                schema: "UserManagement",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "UserManagement",
                table: "OrderDetails");
        }
    }
}
