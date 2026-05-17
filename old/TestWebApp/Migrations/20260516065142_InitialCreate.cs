using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestWebApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Subject = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    SubmittedDate = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "datetime('now')"),
                    IsRead = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FounderProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PageTitle = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    PageSubtitle = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    PhotoPath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    BioHeading = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    BioLeadText = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    BioParagraph1 = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    BioParagraph2 = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    BioParagraph3 = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    Stat1Value = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Stat1Label = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Stat2Value = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Stat2Label = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Stat3Value = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Stat3Label = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Quote = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    Belief1Title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Belief1Text = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    Belief2Title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Belief2Text = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    Belief3Title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Belief3Text = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    Belief4Title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Belief4Text = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    CtaHeading = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    CtaSubtext = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FounderProfiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GalleryItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    ImagePath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    UploadedDate = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GalleryItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Registrations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    SelectedCourse = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ExperienceLevel = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Comments = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    Age = table.Column<int>(type: "INTEGER", nullable: true),
                    Location = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Gender = table.Column<string>(type: "TEXT", nullable: false),
                    ReferrerNameAndLocation = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    Country = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    RegistrationDate = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "datetime('now')")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registrations", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContactMessages");

            migrationBuilder.DropTable(
                name: "FounderProfiles");

            migrationBuilder.DropTable(
                name: "GalleryItems");

            migrationBuilder.DropTable(
                name: "Registrations");
        }
    }
}
