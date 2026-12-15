using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PanzioProjektWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Guests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Phone = table.Column<string>(type: "TEXT", nullable: true),
                    RegisteredAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guests", x => x.Id);
                    table.CheckConstraint("CK_Guest_Name", "length(Name) <= 100");
                });

            migrationBuilder.CreateTable(
                name: "RoomTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Capacity = table.Column<int>(type: "INTEGER", nullable: false),
                    PricePerNight = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomTypes", x => x.Id);
                    table.CheckConstraint("CK_RoomType_Capacity", "Capacity >= 1 AND Capacity <= 10");
                    table.CheckConstraint("CK_RoomType_Name", "length(Name) <= 50");
                    table.CheckConstraint("CK_RoomType_PricePerNight", "PricePerNight > 0");
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Number = table.Column<int>(type: "INTEGER", nullable: false),
                    Floor = table.Column<int>(type: "INTEGER", nullable: false),
                    RoomTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rooms_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GuestId = table.Column<int>(type: "INTEGER", nullable: false),
                    RoomId = table.Column<int>(type: "INTEGER", nullable: false),
                    CheckIn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CheckOut = table.Column<DateTime>(type: "TEXT", nullable: false),
                    NumberOfGuests = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    TotalPrice = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.CheckConstraint("CK_Booking_CheckOut", "CheckOut > CheckIn");
                    table.CheckConstraint("CK_Booking_NumberOfGuests", "NumberOfGuests >= 1");
                    table.CheckConstraint("CK_Booking_TotalPrice", "TotalPrice >= 0");
                    table.ForeignKey(
                        name: "FK_Bookings_Guests_GuestId",
                        column: x => x.GuestId,
                        principalTable: "Guests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BookingId = table.Column<int>(type: "INTEGER", nullable: false),
                    Rating = table.Column<int>(type: "INTEGER", nullable: false),
                    Comment = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.CheckConstraint("CK_Review_Rating", "Rating >= 1 AND Rating <= 5");
                    table.ForeignKey(
                        name: "FK_Reviews_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "Email", "Name", "Phone", "RegisteredAt" },
                values: new object[,]
                {
                    { 1, "kovacs.anna@example.com", "Kovács Anna", "+36301234567", new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "nagy.peter@example.com", "Nagy Péter", "+36202345678", new DateTime(2026, 9, 5, 14, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "szabo.eszter@example.com", "Szabó Eszter", "+36703456789", new DateTime(2026, 9, 12, 9, 15, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "toth.gabor@example.com", "Tóth Gábor", null, new DateTime(2026, 9, 20, 18, 45, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "varga.katalin@example.com", "Varga Katalin", "+36304567890", new DateTime(2026, 10, 3, 11, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "kiss.marton@example.com", "Kiss Márton", null, new DateTime(2026, 10, 15, 16, 20, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "Capacity", "Description", "Name", "PricePerNight" },
                values: new object[,]
                {
                    { 1, 1, "Kényelmes egyágyas szoba egy főnek.", "Egyágyas", 12000 },
                    { 2, 2, "Két külön ággyal vagy franciaággyal.", "Kétágyas", 18000 },
                    { 3, 4, "Tágas szoba családoknak, pótággyal.", "Családi", 28000 },
                    { 4, 6, "Különálló hálóval és konyhasarokkal.", "Apartman", 42000 }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Floor", "IsActive", "Number", "RoomTypeId" },
                values: new object[,]
                {
                    { 1, 1, true, 101, 1 },
                    { 2, 1, true, 102, 1 },
                    { 3, 1, true, 103, 2 },
                    { 4, 2, true, 201, 2 },
                    { 5, 2, true, 202, 2 },
                    { 6, 2, true, 203, 3 },
                    { 7, 3, true, 301, 3 },
                    { 8, 3, true, 302, 4 },
                    { 9, 3, false, 303, 4 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckIn", "CheckOut", "CreatedAt", "GuestId", "NumberOfGuests", "RoomId", "Status", "TotalPrice" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 1, "CheckedOut", 36000 },
                    { 2, new DateTime(2026, 11, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 25, 12, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 3, "CheckedOut", 54000 },
                    { 3, new DateTime(2026, 11, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 28, 9, 30, 0, 0, DateTimeKind.Unspecified), 3, 4, 6, "CheckedOut", 140000 },
                    { 4, new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 5, 15, 0, 0, 0, DateTimeKind.Unspecified), 1, 5, 8, "CheckedOut", 84000 },
                    { 5, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 10, 13, 10, 0, 0, DateTimeKind.Unspecified), 4, 2, 4, "CheckedOut", 54000 },
                    { 6, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, 2, "CheckedIn", 60000 },
                    { 7, new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 30, 17, 40, 0, 0, DateTimeKind.Unspecified), 2, 2, 5, "CheckedIn", 54000 },
                    { 8, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, 7, "Confirmed", 196000 },
                    { 9, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 8, 50, 0, 0, DateTimeKind.Unspecified), 6, 1, 1, "Confirmed", 24000 },
                    { 10, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 19, 5, 0, 0, DateTimeKind.Unspecified), 4, 2, 3, "Pending", 54000 },
                    { 11, new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 14, 0, 0, 0, DateTimeKind.Unspecified), 5, 4, 8, "Cancelled", 168000 },
                    { 12, new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 9, 0, 0, 0, DateTimeKind.Unspecified), 6, 2, 8, "Confirmed", 84000 },
                    { 13, new DateTime(2027, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 12, 10, 30, 0, 0, DateTimeKind.Unspecified), 2, 3, 6, "Pending", 84000 },
                    { 14, new DateTime(2027, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 14, 16, 0, 0, 0, DateTimeKind.Unspecified), 3, 2, 4, "Confirmed", 54000 }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "BookingId", "Comment", "CreatedAt", "Rating" },
                values: new object[,]
                {
                    { 1, 1, "Tiszta, csendes szoba, nagyon kedves személyzet.", new DateTime(2026, 11, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 2, 2, "Jó elhelyezkedés, a reggeli lehetett volna változatosabb.", new DateTime(2026, 11, 12, 12, 30, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 3, 3, "A gyerekek imádták, bőven elfértünk négyen.", new DateTime(2026, 11, 19, 18, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 4, 4, null, new DateTime(2026, 11, 25, 9, 20, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 5, 5, "Csendes, tiszta szoba, gyors bejelentkezés.", new DateTime(2026, 12, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_GuestId",
                table: "Bookings",
                column: "GuestId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomId",
                table: "Bookings",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Guests_Email",
                table: "Guests",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_BookingId",
                table: "Reviews",
                column: "BookingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_Number",
                table: "Rooms",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomTypeId",
                table: "Rooms",
                column: "RoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomTypes_Name",
                table: "RoomTypes",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Guests");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "RoomTypes");
        }
    }
}
