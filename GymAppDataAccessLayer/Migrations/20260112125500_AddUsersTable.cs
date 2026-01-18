using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymAppDataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddUsersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Users table already created manually in SQL Server
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No action needed
        }
    }
}
