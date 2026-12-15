using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PanzioProjektWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class NewDatas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "PricePerNight",
                table: "RoomTypes",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.AlterColumn<int>(
                name: "TotalPrice",
                table: "Bookings",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), 36000 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 11, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 25, 12, 0, 0, 0, DateTimeKind.Unspecified), 54000 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 11, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 28, 9, 30, 0, 0, DateTimeKind.Unspecified), 140000 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 5, 15, 0, 0, 0, DateTimeKind.Unspecified), 84000 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 10, 13, 10, 0, 0, DateTimeKind.Unspecified), 54000 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), 60000 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 30, 17, 40, 0, 0, DateTimeKind.Unspecified), 54000 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), 196000 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 8, 50, 0, 0, DateTimeKind.Unspecified), 24000 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 19, 5, 0, 0, DateTimeKind.Unspecified), 54000 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 14, 0, 0, 0, DateTimeKind.Unspecified), 168000 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 9, 0, 0, 0, DateTimeKind.Unspecified), 84000 });

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 11, 7, 10, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 11, 12, 12, 30, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 11, 19, 18, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 9, 20, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "PricePerNight",
                value: 12000);

            migrationBuilder.UpdateData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "PricePerNight",
                value: 18000);

            migrationBuilder.UpdateData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "PricePerNight",
                value: 28000);

            migrationBuilder.UpdateData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "PricePerNight",
                value: 42000);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "PricePerNight",
                table: "RoomTypes",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<double>(
                name: "TotalPrice",
                table: "Bookings",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), 36000.0 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 25, 12, 0, 0, 0, DateTimeKind.Unspecified), 54000.0 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 28, 9, 30, 0, 0, DateTimeKind.Unspecified), 140000.0 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 8, 15, 0, 0, 0, DateTimeKind.Unspecified), 84000.0 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 12, 13, 10, 0, 0, DateTimeKind.Unspecified), 54000.0 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 2, 10, 0, 0, 0, DateTimeKind.Unspecified), 48000.0 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 5, 17, 40, 0, 0, DateTimeKind.Unspecified), 36000.0 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 10, 11, 0, 0, 0, DateTimeKind.Unspecified), 196000.0 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 12, 8, 50, 0, 0, DateTimeKind.Unspecified), 24000.0 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 19, 5, 0, 0, DateTimeKind.Unspecified), 54000.0 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 8, 14, 0, 0, 0, DateTimeKind.Unspecified), 168000.0 });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CheckIn", "CheckOut", "CreatedAt", "TotalPrice" },
                values: new object[] { new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), 84000.0 });

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 10, 9, 10, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 10, 14, 12, 30, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 10, 21, 18, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 10, 28, 9, 20, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "PricePerNight",
                value: 12000.0);

            migrationBuilder.UpdateData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "PricePerNight",
                value: 18000.0);

            migrationBuilder.UpdateData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "PricePerNight",
                value: 28000.0);

            migrationBuilder.UpdateData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "PricePerNight",
                value: 42000.0);
        }
    }
}
