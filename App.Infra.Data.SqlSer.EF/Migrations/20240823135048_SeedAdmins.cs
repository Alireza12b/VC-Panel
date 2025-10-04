using App.Domain.Core.Users.Entities;
using App.Domain.Core.Users.StaticData;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infra.Data.SqlServer.EF.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdmins : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            IPasswordHasher<User> passwordHasher = new PasswordHasher<User>();
            var id = 0;

            var roleIds = new[]
            {
                Guid.Parse("9ff34ebe-dcae-4dd0-99ea-59e5311e2345"),
                Guid.Parse("f27f9da7-84c1-4e7f-86a2-6143ce8e2c56")
            };

            foreach (var admin in AdminData.GetAdmins())
            {
                var user = admin.User;
                user.PasswordHash = passwordHasher.HashPassword(user, admin.Password);

                // Insert User
                migrationBuilder.InsertData(
                    table: "AspNetUsers",
                    columns: new[] { "Id", "UserName", "PasswordHash", "ImageFileName", "IsActive", "Email", "RegisterDate", "SecurityStamp", "NormalizedUserName", "NormalizedEmail", "EmailConfirmed", "ShowName", "AccessFailedCount", "IsRemoved", "PhoneNumberConfirmed", "TwoFactorEnabled", "LockoutEnabled" },
                values: new object[] { user.Id, user.UserName, user.PasswordHash, user.ImageFileName, user.IsActive, user.Email, user.RegisterDate, user.SecurityStamp, user.NormalizedUserName, user.NormalizedEmail, user.EmailConfirmed, user.ShowName, 0, false, false, false, false }
                );

                // Insert Customer
                migrationBuilder.InsertData(
                    table: "Customers",
                    columns: new[] { "Id", "UserId" },
                    values: new object[] { ++id, user.Id }
                );

                // Insert Admin
                migrationBuilder.InsertData(
                    table: "Admins",
                    columns: new[] { "Id", "UserId" },
                    values: new object[] { ++id, user.Id }
                );

                // Insert User Roles
                foreach (var roleId in roleIds)
                {
                    migrationBuilder.InsertData(
                        table: "AspNetUserRoles",
                        columns: new[] { "UserId", "RoleId" },
                        values: new object[] { user.Id, roleId }
                    );
                }
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
