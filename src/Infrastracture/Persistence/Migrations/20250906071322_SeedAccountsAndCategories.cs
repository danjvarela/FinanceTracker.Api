using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedAccountsAndCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "Transactions",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<int>(
                name: "AccountId",
                table: "Transactions",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Transactions",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "TEXT")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Categories",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "TEXT")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Accounts",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "TEXT")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "Id", "Balance", "CreatedAt", "LastUpdatedAt", "Name" },
                values: new object[,]
                {
                    { 1, 0L, new DateTime(2025, 9, 6, 7, 13, 22, 480, DateTimeKind.Utc).AddTicks(320), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cash" },
                    { 2, 0L, new DateTime(2025, 9, 6, 7, 13, 22, 480, DateTimeKind.Utc).AddTicks(452), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "GCash EWallet" },
                    { 3, 0L, new DateTime(2025, 9, 6, 7, 13, 22, 480, DateTimeKind.Utc).AddTicks(453), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paymaya EWallet" },
                    { 4, 0L, new DateTime(2025, 9, 6, 7, 13, 22, 480, DateTimeKind.Utc).AddTicks(454), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gloan" },
                    { 5, 0L, new DateTime(2025, 9, 6, 7, 13, 22, 480, DateTimeKind.Utc).AddTicks(454), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Laiv's Loan" },
                    { 6, 0L, new DateTime(2025, 9, 6, 7, 13, 22, 480, DateTimeKind.Utc).AddTicks(455), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Maya Credit" },
                    { 7, 0L, new DateTime(2025, 9, 6, 7, 13, 22, 480, DateTimeKind.Utc).AddTicks(456), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Billease" },
                    { 8, 0L, new DateTime(2025, 9, 6, 7, 13, 22, 480, DateTimeKind.Utc).AddTicks(457), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shopee Paylater" },
                    { 9, 0L, new DateTime(2025, 9, 6, 7, 13, 22, 480, DateTimeKind.Utc).AddTicks(457), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiktok Paylater" },
                    { 10, 0L, new DateTime(2025, 9, 6, 7, 13, 22, 480, DateTimeKind.Utc).AddTicks(458), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Seabank Savings" },
                    { 11, 0L, new DateTime(2025, 9, 6, 7, 13, 22, 480, DateTimeKind.Utc).AddTicks(459), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Unionbank Savings" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "LastUpdatedAt", "Name", "Type" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1069), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Books", "Expense" },
                    { 2, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1071), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Family Support", "Expense" },
                    { 3, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1072), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fees", "Expense" },
                    { 4, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1073), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Food", "Expense" },
                    { 5, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1074), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gift", "Expense" },
                    { 6, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1075), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Health", "Expense" },
                    { 7, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1075), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Household", "Expense" },
                    { 8, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1076), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Laundry", "Expense" },
                    { 9, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1077), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Others", "Expense" },
                    { 10, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1078), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pets", "Expense" },
                    { 11, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1078), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rent", "Expense" },
                    { 12, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1079), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Social Life", "Expense" },
                    { 13, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1080), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Subscriptions", "Expense" },
                    { 14, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1081), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Transport", "Expense" },
                    { 15, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1082), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Salary", "Income" },
                    { 16, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1082), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cashbacks", "Income" },
                    { 17, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1083), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Audit Adjustment", "Income" },
                    { 18, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1084), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Transfer", "Income" },
                    { 19, new DateTime(2025, 9, 6, 7, 13, 22, 481, DateTimeKind.Utc).AddTicks(1085), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Others", "Income" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.AlterColumn<Guid>(
                name: "CategoryId",
                table: "Transactions",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<Guid>(
                name: "AccountId",
                table: "Transactions",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "Transactions",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "Categories",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "Accounts",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);
        }
    }
}
