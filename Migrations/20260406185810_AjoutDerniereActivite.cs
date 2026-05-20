using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arenjini.Migrations
{
    /// <inheritdoc />
    public partial class AjoutDerniereActivite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DerniereActivite",
                table: "Livreurs",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DerniereActivite",
                table: "Livreurs");
        }
    }
}
