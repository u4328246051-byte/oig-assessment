using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OigAssessment.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Organizations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organizations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Organizations_Organizations_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Roles_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    Permission = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Organizations",
                columns: new[] { "Id", "CreatedAt", "Name", "ParentId", "UpdatedAt" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1482), "Root Organization", null, new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1485) });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "Name", "OrganizationId", "UpdatedAt" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1653), "Administrator", new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1653) });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "Name", "OrganizationId", "UpdatedAt" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000003"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2181), "admin@example.com", "System Administrator", new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2181) });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "CreatedAt", "Permission", "RoleId", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1834), 1, new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1834) },
                    { new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1872), 2, new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1872) },
                    { new Guid("00000000-0000-0000-0000-000000000003"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1889), 3, new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1890) },
                    { new Guid("00000000-0000-0000-0000-000000000004"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1906), 4, new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1906) },
                    { new Guid("00000000-0000-0000-0000-000000000005"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1923), 5, new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1923) },
                    { new Guid("00000000-0000-0000-0000-000000000006"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1940), 10, new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1940) },
                    { new Guid("00000000-0000-0000-0000-000000000007"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1956), 11, new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1956) },
                    { new Guid("00000000-0000-0000-0000-000000000008"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1972), 12, new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(1972) },
                    { new Guid("00000000-0000-0000-0000-000000000009"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2067), 13, new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2067) },
                    { new Guid("00000000-0000-0000-0000-000000000010"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2088), 14, new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2089) },
                    { new Guid("00000000-0000-0000-0000-000000000011"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2106), 20, new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2106) },
                    { new Guid("00000000-0000-0000-0000-000000000012"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2123), 21, new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2124) },
                    { new Guid("00000000-0000-0000-0000-000000000013"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2144), 22, new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2144) },
                    { new Guid("00000000-0000-0000-0000-000000000014"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2162), 23, new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2163) }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "Id", "CreatedAt", "RoleId", "UpdatedAt", "UserId" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000020"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2205), new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 2, 11, 19, 3, 2, 501, DateTimeKind.Utc).AddTicks(2206), new Guid("00000000-0000-0000-0000-000000000003") });

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_Name",
                table: "Organizations",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_ParentId",
                table: "Organizations",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_RoleId",
                table: "RolePermissions",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_RoleId_Permission",
                table: "RolePermissions",
                columns: new[] { "RoleId", "Permission" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_OrganizationId",
                table: "Roles",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UserId",
                table: "UserRoles",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UserId_RoleId",
                table: "UserRoles",
                columns: new[] { "UserId", "RoleId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Name",
                table: "Users",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Users_OrganizationId",
                table: "Users",
                column: "OrganizationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Organizations");
        }
    }
}
