using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repository.Migrations
{
    /// <inheritdoc />
    public partial class TourDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Köhnə qeydlər heç vaxt avtomatik silinmir və birləşdirilmir.
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1 FROM dbo.Tours
                    GROUP BY Name COLLATE Turkish_100_CI_AS, Destination COLLATE Turkish_100_CI_AS,
                             StartDate, Price, Capacity HAVING COUNT(*) > 1
                )
                BEGIN
                    THROW 51000, N'Təkrarlanan turlar var. CheckTours.sql ilə ID-ləri yoxlayın.', 1;
                END;");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Tours",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                collation: "Turkish_100_CI_AS",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Destination",
                table: "Tours",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                collation: "Turkish_100_CI_AS",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "CustomerName",
                table: "Bookings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                collation: "Turkish_100_CI_AS",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.CreateIndex(
                name: "UX_Tours_Details",
                table: "Tours",
                columns: new[] { "Name", "Destination", "StartDate", "Price", "Capacity" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Tours_Details",
                table: "Tours");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Tours",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldCollation: "Turkish_100_CI_AS");

            migrationBuilder.AlterColumn<string>(
                name: "Destination",
                table: "Tours",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldCollation: "Turkish_100_CI_AS");

            migrationBuilder.AlterColumn<string>(
                name: "CustomerName",
                table: "Bookings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldCollation: "Turkish_100_CI_AS");
        }
    }
}
