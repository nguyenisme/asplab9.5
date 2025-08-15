using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web.Migrations
{
    public partial class s2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Authorized",
                keyColumn: "Id",
                keyValue: new Guid("5aead1dd-ef3e-46d2-86b0-a3aac1f3dbaa"));

            migrationBuilder.InsertData(
                table: "Authorized",
                columns: new[] { "Id", "GroupId", "RoleId" },
                values: new object[] { new Guid("aff5ce10-5e44-4717-ad03-36cb3d33172b"), new Guid("4ec316f5-28d8-4f9c-8ddb-d330f9bc1460"), new Guid("39c325cd-45a2-4b29-ac6b-c6ef5416dcd5") });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("24c9f1e2-5b1d-45eb-815f-b78f6d7749a0"),
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 20, 16, 1, 892, DateTimeKind.Local).AddTicks(1907));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("5155682e-a45d-4ed2-abcc-d7c893036d92"),
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 20, 16, 1, 892, DateTimeKind.Local).AddTicks(1884));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60808f0b-39f1-4166-9cec-70322ff3c143"),
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 20, 16, 1, 892, DateTimeKind.Local).AddTicks(1897));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e080ec20-4496-456f-a109-c2f810879c22"),
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 20, 16, 1, 892, DateTimeKind.Local).AddTicks(1901));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("effd077e-ac86-4588-beb0-62d71a229eec"),
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 20, 16, 1, 892, DateTimeKind.Local).AddTicks(1888));

            migrationBuilder.UpdateData(
                table: "Member",
                keyColumn: "Id",
                keyValue: new Guid("78c27f5f-3855-4255-a38b-193363050b0e"),
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 20, 16, 1, 892, DateTimeKind.Local).AddTicks(1768));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "Id",
                keyValue: new Guid("39c325cd-45a2-4b29-ac6b-c6ef5416dcd5"),
                column: "Code",
                value: "view-groups");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Authorized",
                keyColumn: "Id",
                keyValue: new Guid("aff5ce10-5e44-4717-ad03-36cb3d33172b"));

            migrationBuilder.InsertData(
                table: "Authorized",
                columns: new[] { "Id", "GroupId", "RoleId" },
                values: new object[] { new Guid("5aead1dd-ef3e-46d2-86b0-a3aac1f3dbaa"), new Guid("4ec316f5-28d8-4f9c-8ddb-d330f9bc1460"), new Guid("39c325cd-45a2-4b29-ac6b-c6ef5416dcd5") });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("24c9f1e2-5b1d-45eb-815f-b78f6d7749a0"),
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 20, 11, 54, 534, DateTimeKind.Local).AddTicks(776));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("5155682e-a45d-4ed2-abcc-d7c893036d92"),
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 20, 11, 54, 534, DateTimeKind.Local).AddTicks(719));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("60808f0b-39f1-4166-9cec-70322ff3c143"),
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 20, 11, 54, 534, DateTimeKind.Local).AddTicks(731));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e080ec20-4496-456f-a109-c2f810879c22"),
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 20, 11, 54, 534, DateTimeKind.Local).AddTicks(771));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("effd077e-ac86-4588-beb0-62d71a229eec"),
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 20, 11, 54, 534, DateTimeKind.Local).AddTicks(725));

            migrationBuilder.UpdateData(
                table: "Member",
                keyColumn: "Id",
                keyValue: new Guid("78c27f5f-3855-4255-a38b-193363050b0e"),
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 20, 11, 54, 534, DateTimeKind.Local).AddTicks(652));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "Id",
                keyValue: new Guid("39c325cd-45a2-4b29-ac6b-c6ef5416dcd5"),
                column: "Code",
                value: "view-group");
        }
    }
}
