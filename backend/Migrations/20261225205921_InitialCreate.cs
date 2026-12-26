using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "counterparties",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'5', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_counterparties", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'7', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    login = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    role = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                    table.CheckConstraint("users_role_check", "role IN ('Manager','DepartmentHead','Director')");
                });

            migrationBuilder.CreateTable(
                name: "payment_requests",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    number = table.Column<int>(type: "integer", nullable: false),
                    title = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "New"),
                    counterparty_id = table.Column<int>(type: "integer", nullable: false),
                    created_by_user_id = table.Column<int>(type: "integer", nullable: false),
                    assignee_user_id = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payment_requests", x => x.id);
                    table.CheckConstraint("payment_requests_amount_check", "amount > 0");
                    table.CheckConstraint("payment_requests_description_check", "char_length(btrim(description)) BETWEEN 10 AND 500");
                    table.CheckConstraint("payment_requests_status_check", "status IN ('New','InProgress','Closed','Cancelled')");
                    table.CheckConstraint("payment_requests_title_check", "char_length(btrim(title)) BETWEEN 5 AND 80");
                    table.ForeignKey(
                        name: "FK_payment_requests_counterparties_counterparty_id",
                        column: x => x.counterparty_id,
                        principalTable: "counterparties",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_payment_requests_users_assignee_user_id",
                        column: x => x.assignee_user_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_payment_requests_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.InsertData(
                table: "counterparties",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 2, "ООО Связь" },
                    { 3, "ООО Пример" },
                    { 4, "ООО Поставщик" }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "login", "name", "role" },
                values: new object[,]
                {
                    { 2, "manager", "Менеджер", "Manager" },
                    { 3, "head", "Руководитель отдела", "DepartmentHead" },
                    { 5, "director", "Директор", "Director" },
                    { 6, "director2", "Другой директор", "Director" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_payment_requests_assignee_user_id",
                table: "payment_requests",
                column: "assignee_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_payment_requests_created_by_user_id",
                table: "payment_requests",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_payment_requests_number",
                table: "payment_requests",
                column: "number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "payment_requests_counterparty_id_idx",
                table: "payment_requests",
                column: "counterparty_id");

            migrationBuilder.CreateIndex(
                name: "payment_requests_status_idx",
                table: "payment_requests",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_users_login",
                table: "users",
                column: "login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "payment_requests");

            migrationBuilder.DropTable(
                name: "counterparties");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
