using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Marketplace.Migrations
{
    /// <inheritdoc />
    public partial class _123123 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__Status_Hi__order__778AC167",
                table: "Status_History_Order");

            migrationBuilder.DropForeignKey(
                name: "FK__Task_Comp__descr__7A672E12",
                table: "Task_Completion_Status");

            migrationBuilder.DropColumn(
                name: "status_bought_out",
                table: "Order_Items");

            migrationBuilder.RenameColumn(
                name: "description_id",
                table: "Task_Completion_Status",
                newName: "DescriptionId");

            migrationBuilder.RenameIndex(
                name: "IX_Task_Completion_Status_description_id",
                table: "Task_Completion_Status",
                newName: "IX_Task_Completion_Status_DescriptionId");

            migrationBuilder.RenameColumn(
                name: "order_id",
                table: "Status_History_Order",
                newName: "order_items_id");

            migrationBuilder.RenameIndex(
                name: "IX_Status_History_Order_order_id",
                table: "Status_History_Order",
                newName: "IX_Status_History_Order_order_items_id");

            migrationBuilder.AlterColumn<int>(
                name: "employee_marketplace_id",
                table: "Task_History",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "DescriptionId",
                table: "Task",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Reason_cancellation",
                table: "Order_Items",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "phone",
                table: "Byer",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldUnicode: false,
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "personal_discount",
                table: "Byer",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldNullable: true,
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "last_name",
                table: "Byer",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "Byer",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "Byer",
                type: "datetime",
                nullable: false,
                defaultValueSql: "(getdate())",
                oldClrType: typeof(DateTime),
                oldType: "datetime",
                oldNullable: true,
                oldDefaultValueSql: "(getdate())");

            migrationBuilder.AddForeignKey(
                name: "FK_Status_History_Order_Order_Items",
                table: "Status_History_Order",
                column: "order_items_id",
                principalTable: "Order_Items",
                principalColumn: "order_items_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Task_Completion_Status_Title_Description_DescriptionId",
                table: "Task_Completion_Status",
                column: "DescriptionId",
                principalTable: "Title_Description",
                principalColumn: "description_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Status_History_Order_Order_Items",
                table: "Status_History_Order");

            migrationBuilder.DropForeignKey(
                name: "FK_Task_Completion_Status_Title_Description_DescriptionId",
                table: "Task_Completion_Status");

            migrationBuilder.DropColumn(
                name: "DescriptionId",
                table: "Task");

            migrationBuilder.DropColumn(
                name: "Reason_cancellation",
                table: "Order_Items");

            migrationBuilder.RenameColumn(
                name: "DescriptionId",
                table: "Task_Completion_Status",
                newName: "description_id");

            migrationBuilder.RenameIndex(
                name: "IX_Task_Completion_Status_DescriptionId",
                table: "Task_Completion_Status",
                newName: "IX_Task_Completion_Status_description_id");

            migrationBuilder.RenameColumn(
                name: "order_items_id",
                table: "Status_History_Order",
                newName: "order_id");

            migrationBuilder.RenameIndex(
                name: "IX_Status_History_Order_order_items_id",
                table: "Status_History_Order",
                newName: "IX_Status_History_Order_order_id");

            migrationBuilder.AlterColumn<int>(
                name: "employee_marketplace_id",
                table: "Task_History",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "status_bought_out",
                table: "Order_Items",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: true,
                defaultValue: "pending");

            migrationBuilder.AlterColumn<string>(
                name: "phone",
                table: "Byer",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldUnicode: false,
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<decimal>(
                name: "personal_discount",
                table: "Byer",
                type: "decimal(5,2)",
                nullable: true,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)");

            migrationBuilder.AlterColumn<string>(
                name: "last_name",
                table: "Byer",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "Byer",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "Byer",
                type: "datetime",
                nullable: true,
                defaultValueSql: "(getdate())",
                oldClrType: typeof(DateTime),
                oldType: "datetime",
                oldDefaultValueSql: "(getdate())");

            migrationBuilder.AddForeignKey(
                name: "FK__Status_Hi__order__778AC167",
                table: "Status_History_Order",
                column: "order_id",
                principalTable: "Orders",
                principalColumn: "order_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Task_Comp__descr__7A672E12",
                table: "Task_Completion_Status",
                column: "description_id",
                principalTable: "Title_Description",
                principalColumn: "description_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
