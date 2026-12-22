using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class MoveStatusToLookup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "application_statuses",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_application_statuses", x => x.id);
                    table.CheckConstraint("application_statuses_code_check", "code IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                });

            migrationBuilder.CreateIndex(
                name: "IX_application_statuses_code",
                table: "application_statuses",
                column: "code",
                unique: true);

            migrationBuilder.Sql("""
                INSERT INTO application_statuses (id, code, name) VALUES
                    (1, 'New', 'Новый'),
                    (2, 'InProgress', 'В работе'),
                    (3, 'Closed', 'Закрыт'),
                    (4, 'Cancelled', 'Отменен');
                SELECT setval(pg_get_serial_sequence('application_statuses', 'id'), (SELECT MAX(id) FROM application_statuses));
                """);

            migrationBuilder.AddColumn<int>(
                name: "status_id",
                table: "applications",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE applications AS a
                SET status_id = s.id
                FROM application_statuses AS s
                WHERE s.code = a.status;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "status_id",
                table: "applications",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.DropIndex(
                name: "applications_status_idx",
                table: "applications");

            migrationBuilder.DropCheckConstraint(
                name: "applications_status_check",
                table: "applications");

            migrationBuilder.DropColumn(
                name: "status",
                table: "applications");

            migrationBuilder.CreateIndex(
                name: "applications_status_id_idx",
                table: "applications",
                column: "status_id");

            migrationBuilder.AddForeignKey(
                name: "FK_applications_application_statuses_status_id",
                table: "applications",
                column: "status_id",
                principalTable: "application_statuses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_applications_application_statuses_status_id",
                table: "applications");

            migrationBuilder.DropIndex(
                name: "applications_status_id_idx",
                table: "applications");

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "applications",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE applications AS a
                SET status = s.code
                FROM application_statuses AS s
                WHERE s.id = a.status_id;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "applications",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "status_id",
                table: "applications");

            migrationBuilder.DropTable(
                name: "application_statuses");

            migrationBuilder.CreateIndex(
                name: "applications_status_idx",
                table: "applications",
                column: "status");

            migrationBuilder.AddCheckConstraint(
                name: "applications_status_check",
                table: "applications",
                sql: "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
        }
    }
}
