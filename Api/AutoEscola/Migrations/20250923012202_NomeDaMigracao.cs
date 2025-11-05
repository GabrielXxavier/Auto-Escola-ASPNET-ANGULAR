using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AutoEscola.Migrations
{
    /// <inheritdoc />
    public partial class NomeDaMigracao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserDriverLicense");

            migrationBuilder.DropPrimaryKey(
                name: "PK_User",
                table: "User");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DriverLicense",
                table: "DriverLicense");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "User");

            migrationBuilder.RenameTable(
                name: "User",
                newName: "user");

            migrationBuilder.RenameTable(
                name: "DriverLicense",
                newName: "driver_license");

            migrationBuilder.RenameColumn(
                name: "Role",
                table: "user",
                newName: "role");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "user",
                newName: "phone");

            migrationBuilder.RenameColumn(
                name: "Password",
                table: "user",
                newName: "password");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "user",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "user",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "Cpf",
                table: "user",
                newName: "cpf");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "user",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "user",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "driver_license",
                newName: "price");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "driver_license",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "driver_license",
                newName: "total_driving_lesson");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:category", "A,B,C,D,E,AB,AC")
                .Annotation("Npgsql:Enum:order_status", "finished,opened,completed")
                .Annotation("Npgsql:Enum:payment_method", "PIX,CREDIT_CARD,BOLETO")
                .Annotation("Npgsql:Enum:user_role.role", "admin,student,teacher");

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "user",
                type: "user_role",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "user",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<decimal>(
                name: "price",
                table: "driver_license",
                type: "numeric(19,2)",
                precision: 19,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<int>(
                name: "total_driving_lesson",
                table: "driver_license",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<int>(
                name: "total_classroom_lesson",
                table: "driver_license",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "users_pkey",
                table: "user",
                column: "id");

            migrationBuilder.CreateTable(
                name: "custumer",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: true),
                    Role = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("custumer_pkey", x => x.id);
                    table.ForeignKey(
                        name: "custumer_user_id_fkey",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "enrolled",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    initial_date = table.Column<DateOnly>(type: "date", nullable: false),
                    completion_date = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("enrolled_pkey", x => x.id);
                    table.ForeignKey(
                        name: "enrolled_user_id_fkey",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "lesson",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    initial_date = table.Column<DateOnly>(type: "date", nullable: false),
                    completion_date = table.Column<DateOnly>(type: "date", nullable: true),
                    total_time = table.Column<DateOnly>(type: "date", nullable: true),
                    instructor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("lesson_pkey", x => x.id);
                    table.ForeignKey(
                        name: "lesson_instructor_fkey",
                        column: x => x.instructor,
                        principalTable: "user",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Order",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    date_created = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("Order_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_lesson",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lesson = table.Column<Guid>(type: "uuid", nullable: false),
                    initial_view_date = table.Column<DateOnly>(type: "date", nullable: false),
                    completion_view_date = table.Column<DateOnly>(type: "date", nullable: true),
                    total_time_watched = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("user_lesson_pkey", x => x.id);
                    table.ForeignKey(
                        name: "user_lesson_lesson_fkey",
                        column: x => x.lesson,
                        principalTable: "lesson",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "user_lesson_user_id_fkey",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "payment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    PaymentMethod = table.Column<int>(type: "integer", nullable: false),
                    installment_count = table.Column<int>(type: "integer", nullable: true),
                    amount = table.Column<decimal>(type: "numeric(11,2)", precision: 11, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("payment_pkey", x => x.id);
                    table.ForeignKey(
                        name: "payment_order_id_fkey",
                        column: x => x.order_id,
                        principalTable: "Order",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_custumer_user_id",
                table: "custumer",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_enrolled_user_id",
                table: "enrolled",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_lesson_instructor",
                table: "lesson",
                column: "instructor");

            migrationBuilder.CreateIndex(
                name: "IX_payment_order_id",
                table: "payment",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "IX_user_lesson_lesson",
                table: "user_lesson",
                column: "lesson");

            migrationBuilder.CreateIndex(
                name: "IX_user_lesson_user_id",
                table: "user_lesson",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "custumer");

            migrationBuilder.DropTable(
                name: "enrolled");

            migrationBuilder.DropTable(
                name: "payment");

            migrationBuilder.DropTable(
                name: "user_lesson");

            migrationBuilder.DropTable(
                name: "Order");

            migrationBuilder.DropTable(
                name: "lesson");

            migrationBuilder.DropPrimaryKey(
                name: "users_pkey",
                table: "user");

            migrationBuilder.DropColumn(
                name: "total_classroom_lesson",
                table: "driver_license");

            migrationBuilder.RenameTable(
                name: "user",
                newName: "User");

            migrationBuilder.RenameTable(
                name: "driver_license",
                newName: "DriverLicense");

            migrationBuilder.RenameColumn(
                name: "role",
                table: "User",
                newName: "Role");

            migrationBuilder.RenameColumn(
                name: "phone",
                table: "User",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "password",
                table: "User",
                newName: "Password");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "User",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "User",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "cpf",
                table: "User",
                newName: "Cpf");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "User",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                table: "User",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "price",
                table: "DriverLicense",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "DriverLicense",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "total_driving_lesson",
                table: "DriverLicense",
                newName: "Id");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:Enum:category", "A,B,C,D,E,AB,AC")
                .OldAnnotation("Npgsql:Enum:order_status", "finished,opened,completed")
                .OldAnnotation("Npgsql:Enum:payment_method", "PIX,CREDIT_CARD,BOLETO")
                .OldAnnotation("Npgsql:Enum:user_role.role", "admin,student,teacher");

            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "User",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "user_role");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "User",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldDefaultValueSql: "gen_random_uuid()");

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "User",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "DriverLicense",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(19,2)",
                oldPrecision: 19,
                oldScale: 2);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "DriverLicense",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_User",
                table: "User",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DriverLicense",
                table: "DriverLicense",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "UserDriverLicense",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DriverLicenseId = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDriverLicense", x => new { x.UserId, x.DriverLicenseId });
                    table.ForeignKey(
                        name: "FK_UserDriverLicense_DriverLicense_DriverLicenseId",
                        column: x => x.DriverLicenseId,
                        principalTable: "DriverLicense",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserDriverLicense_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserDriverLicense_DriverLicenseId",
                table: "UserDriverLicense",
                column: "DriverLicenseId");
        }
    }
}
