using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SWI.SoftStock.ServerApps.DataModel2.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MachineCount = table.Column<int>(type: "int", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DefaultAgentInterval = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeletedMachines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeletedMachines", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DomainUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DomainName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DomainUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Feedbacks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserIp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Feedbacks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LicenseTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShortName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicenseTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Manufacturers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manufacturers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OperationSystems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Version = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaxNumberOfProcesses = table.Column<long>(type: "bigint", nullable: false),
                    MaxProcessMemorySize = table.Column<long>(type: "bigint", nullable: false),
                    Architecture = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BuildNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationSystems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Publishers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publishers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UploadedDocuments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Content = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StructureUnitUniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UploadedDocuments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StructureUnits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnitType = table.Column<int>(type: "int", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShortName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StructureUnitId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AccountId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StructureUnits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StructureUnits_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StructureUnits_StructureUnits_StructureUnitId",
                        column: x => x.StructureUnitId,
                        principalTable: "StructureUnits",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Processors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcessorId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeviceID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SocketDesignation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Is64BitProcess = table.Column<bool>(type: "bit", nullable: false),
                    ManufacturerId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Processors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Processors_Manufacturers_ManufacturerId",
                        column: x => x.ManufacturerId,
                        principalTable: "Manufacturers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Softwares",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Version = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PublisherId = table.Column<int>(type: "int", nullable: true),
                    SystemComponent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReleaseType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WindowsInstaller = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Softwares", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Softwares_Publishers_PublisherId",
                        column: x => x.PublisherId,
                        principalTable: "Publishers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastActivityDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SendStatus = table.Column<int>(type: "int", nullable: false),
                    SendCount = table.Column<byte>(type: "tinyint", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    StructureUnitId = table.Column<int>(type: "int", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_StructureUnits_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "StructureUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_StructureUnits_StructureUnitId",
                        column: x => x.StructureUnitId,
                        principalTable: "StructureUnits",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Machines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MonitorCount = table.Column<int>(type: "int", nullable: false),
                    MonitorsSameDisplayFormat = table.Column<bool>(type: "bit", nullable: false),
                    MouseButtons = table.Column<int>(type: "int", nullable: false),
                    ScreenOrientation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcessorCount = table.Column<int>(type: "int", nullable: false),
                    MemoryTotalCapacity = table.Column<double>(type: "float", nullable: false),
                    UniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    CompanyUniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrentLinkedStructureUnitId = table.Column<int>(type: "int", nullable: false),
                    CurrentUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastActivityDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDisabled = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CurrentDomainUserId = table.Column<int>(type: "int", nullable: true),
                    ProcessorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Machines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Machines_AspNetUsers_CurrentUserId",
                        column: x => x.CurrentUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Machines_DomainUsers_CurrentDomainUserId",
                        column: x => x.CurrentDomainUserId,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Machines_Processors_ProcessorId",
                        column: x => x.ProcessorId,
                        principalTable: "Processors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Machines_StructureUnits_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "StructureUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Machines_StructureUnits_CurrentLinkedStructureUnitId",
                        column: x => x.CurrentLinkedStructureUnitId,
                        principalTable: "StructureUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Observables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcessName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoftwareId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    UniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Observables", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Observables_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Observables_Softwares_SoftwareId",
                        column: x => x.SoftwareId,
                        principalTable: "Softwares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Observables_StructureUnits_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "StructureUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TokenString = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpireAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StructureUnitUserRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StructureUnitId = table.Column<int>(type: "int", nullable: false),
                    RoleRoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StructureUnitUserRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StructureUnitUserRoles_AspNetRoles_RoleRoleId",
                        column: x => x.RoleRoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StructureUnitUserRoles_AspNetUsers_UserUserId",
                        column: x => x.UserUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StructureUnitUserRoles_StructureUnits_StructureUnitId",
                        column: x => x.StructureUnitId,
                        principalTable: "StructureUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LicenseRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    Software_Id = table.Column<int>(type: "int", nullable: false),
                    UserUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserAnswerText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserUserId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrentStatus = table.Column<int>(type: "int", nullable: false),
                    CurrentStatusDateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicenseRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LicenseRequests_AspNetUsers_UserUserId",
                        column: x => x.UserUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LicenseRequests_AspNetUsers_UserUserId1",
                        column: x => x.UserUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_LicenseRequests_Machines_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_LicenseRequests_Softwares_Software_Id",
                        column: x => x.Software_Id,
                        principalTable: "Softwares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MachineDomainUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DomainUser_Id = table.Column<int>(type: "int", nullable: false),
                    Machine_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MachineDomainUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MachineDomainUsers_DomainUsers_DomainUser_Id",
                        column: x => x.DomainUser_Id,
                        principalTable: "DomainUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MachineDomainUsers_Machines_Machine_Id",
                        column: x => x.Machine_Id,
                        principalTable: "Machines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MachineOperationSystems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BootMode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnvironmentVariables = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogicalDrives = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Secure = table.Column<bool>(type: "bit", nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SystemDirectory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    OperationSystemId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MachineOperationSystems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MachineOperationSystems_Machines_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MachineOperationSystems_OperationSystems_OperationSystemId",
                        column: x => x.OperationSystemId,
                        principalTable: "OperationSystems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MachineSoftwareHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    SoftwareId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    InstallDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MachineSoftwareHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MachineSoftwareHistories_Machines_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MachineSoftwareHistories_Softwares_SoftwareId",
                        column: x => x.SoftwareId,
                        principalTable: "Softwares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MachineSoftwares",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    SoftwareId = table.Column<int>(type: "int", nullable: false),
                    InstallDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MachineSoftwares", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MachineSoftwares_Machines_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MachineSoftwares_Softwares_SoftwareId",
                        column: x => x.SoftwareId,
                        principalTable: "Softwares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MachineStructureUnits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LinkDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    StructureUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MachineStructureUnits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MachineStructureUnits_Machines_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MachineUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LinkDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    UserUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MachineUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MachineUsers_AspNetUsers_UserUserId",
                        column: x => x.UserUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MachineUsers_Machines_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "NetworkAdapters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    Caption = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MacAdress = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NetworkAdapters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NetworkAdapters_Machines_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MachineObservedProcesses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ObservableId = table.Column<int>(type: "int", nullable: false),
                    UniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MachineId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MachineObservedProcesses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MachineObservedProcesses_Machines_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MachineObservedProcesses_Observables_ObservableId",
                        column: x => x.ObservableId,
                        principalTable: "Observables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "LicenseRequestDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Content = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    HcLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LicenseRequestId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicenseRequestDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LicenseRequestDocuments_LicenseRequests_LicenseRequestId",
                        column: x => x.LicenseRequestId,
                        principalTable: "LicenseRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LicenseRequestHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LicenseRequestId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StatusDateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicenseRequestHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LicenseRequestHistories_LicenseRequests_LicenseRequestId",
                        column: x => x.LicenseRequestId,
                        principalTable: "LicenseRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Licenses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LicenseTypeId = table.Column<int>(type: "int", nullable: false),
                    BeginDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Count = table.Column<int>(type: "int", nullable: false),
                    StructureUnitId = table.Column<int>(type: "int", nullable: false),
                    UniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LicenseRequest_Id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Licenses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Licenses_LicenseRequests_LicenseRequest_Id",
                        column: x => x.LicenseRequest_Id,
                        principalTable: "LicenseRequests",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Licenses_LicenseTypes_LicenseTypeId",
                        column: x => x.LicenseTypeId,
                        principalTable: "LicenseTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Licenses_StructureUnits_StructureUnitId",
                        column: x => x.StructureUnitId,
                        principalTable: "StructureUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Processes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MachineObservedProcessId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Processes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Processes_MachineObservedProcesses_MachineObservedProcessId",
                        column: x => x.MachineObservedProcessId,
                        principalTable: "MachineObservedProcesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Documents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Content = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    LicenseId = table.Column<int>(type: "int", nullable: false),
                    HcLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Documents_Licenses_LicenseId",
                        column: x => x.LicenseId,
                        principalTable: "Licenses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LicenseAlerts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LicenseId = table.Column<int>(type: "int", nullable: false),
                    AlertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicenseAlerts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LicenseAlerts_Licenses_LicenseId",
                        column: x => x.LicenseId,
                        principalTable: "Licenses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LicenseSoftwares",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LicenseId = table.Column<int>(type: "int", nullable: false),
                    SoftwareId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicenseSoftwares", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LicenseSoftwares_Licenses_LicenseId",
                        column: x => x.LicenseId,
                        principalTable: "Licenses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LicenseSoftwares_Softwares_SoftwareId",
                        column: x => x.SoftwareId,
                        principalTable: "Softwares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LicenseAlertUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LicenseAlertId = table.Column<int>(type: "int", nullable: false),
                    UserUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicenseAlertUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LicenseAlertUsers_AspNetUsers_UserUserId",
                        column: x => x.UserUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_LicenseAlertUsers_LicenseAlerts_LicenseAlertId",
                        column: x => x.LicenseAlertId,
                        principalTable: "LicenseAlerts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LicenseMachineSoftwares",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LicenseSoftwareId = table.Column<int>(type: "int", nullable: false),
                    MachineSoftwareId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicenseMachineSoftwares", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LicenseMachineSoftwares_LicenseSoftwares_LicenseSoftwareId",
                        column: x => x.LicenseSoftwareId,
                        principalTable: "LicenseSoftwares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_LicenseMachineSoftwares_MachineSoftwares_MachineSoftwareId",
                        column: x => x.MachineSoftwareId,
                        principalTable: "MachineSoftwares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_CompanyId",
                table: "AspNetUsers",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_StructureUnitId",
                table: "AspNetUsers",
                column: "StructureUnitId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_LicenseId",
                table: "Documents",
                column: "LicenseId");

            migrationBuilder.CreateIndex(
                name: "IX_LicenseAlerts_LicenseId",
                table: "LicenseAlerts",
                column: "LicenseId");

            migrationBuilder.CreateIndex(
                name: "IX_LicenseAlertUsers_LicenseAlertId",
                table: "LicenseAlertUsers",
                column: "LicenseAlertId");

            migrationBuilder.CreateIndex(
                name: "IX_LicenseAlertUsers_UserUserId",
                table: "LicenseAlertUsers",
                column: "UserUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LicenseMachineSoftwares_LicenseSoftwareId",
                table: "LicenseMachineSoftwares",
                column: "LicenseSoftwareId");

            migrationBuilder.CreateIndex(
                name: "IX_LicenseMachineSoftwares_MachineSoftwareId",
                table: "LicenseMachineSoftwares",
                column: "MachineSoftwareId");

            migrationBuilder.CreateIndex(
                name: "IX_LicenseRequestDocuments_LicenseRequestId",
                table: "LicenseRequestDocuments",
                column: "LicenseRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_LicenseRequestHistories_LicenseRequestId",
                table: "LicenseRequestHistories",
                column: "LicenseRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_LicenseRequests_MachineId",
                table: "LicenseRequests",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_LicenseRequests_Software_Id",
                table: "LicenseRequests",
                column: "Software_Id");

            migrationBuilder.CreateIndex(
                name: "IX_LicenseRequests_UserUserId",
                table: "LicenseRequests",
                column: "UserUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LicenseRequests_UserUserId1",
                table: "LicenseRequests",
                column: "UserUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_Licenses_LicenseRequest_Id",
                table: "Licenses",
                column: "LicenseRequest_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Licenses_LicenseTypeId",
                table: "Licenses",
                column: "LicenseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Licenses_StructureUnitId",
                table: "Licenses",
                column: "StructureUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_LicenseSoftwares_LicenseId",
                table: "LicenseSoftwares",
                column: "LicenseId");

            migrationBuilder.CreateIndex(
                name: "IX_LicenseSoftwares_SoftwareId",
                table: "LicenseSoftwares",
                column: "SoftwareId");

            migrationBuilder.CreateIndex(
                name: "IX_MachineDomainUsers_DomainUser_Id",
                table: "MachineDomainUsers",
                column: "DomainUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_MachineDomainUsers_Machine_Id",
                table: "MachineDomainUsers",
                column: "Machine_Id");

            migrationBuilder.CreateIndex(
                name: "IX_MachineObservedProcesses_MachineId",
                table: "MachineObservedProcesses",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_MachineObservedProcesses_ObservableId",
                table: "MachineObservedProcesses",
                column: "ObservableId");

            migrationBuilder.CreateIndex(
                name: "IX_MachineOperationSystems_MachineId",
                table: "MachineOperationSystems",
                column: "MachineId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MachineOperationSystems_OperationSystemId",
                table: "MachineOperationSystems",
                column: "OperationSystemId");

            migrationBuilder.CreateIndex(
                name: "IX_Machines_CompanyId",
                table: "Machines",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Machines_CurrentDomainUserId",
                table: "Machines",
                column: "CurrentDomainUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Machines_CurrentLinkedStructureUnitId",
                table: "Machines",
                column: "CurrentLinkedStructureUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Machines_CurrentUserId",
                table: "Machines",
                column: "CurrentUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Machines_ProcessorId",
                table: "Machines",
                column: "ProcessorId");

            migrationBuilder.CreateIndex(
                name: "IX_MachineSoftwareHistories_MachineId",
                table: "MachineSoftwareHistories",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_MachineSoftwareHistories_SoftwareId",
                table: "MachineSoftwareHistories",
                column: "SoftwareId");

            migrationBuilder.CreateIndex(
                name: "IX_MachineSoftwares_MachineId",
                table: "MachineSoftwares",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_MachineSoftwares_SoftwareId",
                table: "MachineSoftwares",
                column: "SoftwareId");

            migrationBuilder.CreateIndex(
                name: "IX_MachineStructureUnits_MachineId",
                table: "MachineStructureUnits",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_MachineUsers_MachineId",
                table: "MachineUsers",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_MachineUsers_UserUserId",
                table: "MachineUsers",
                column: "UserUserId");

            migrationBuilder.CreateIndex(
                name: "IX_NetworkAdapters_MachineId",
                table: "NetworkAdapters",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_Observables_CompanyId",
                table: "Observables",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Observables_CreatedByUserId",
                table: "Observables",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Observables_SoftwareId",
                table: "Observables",
                column: "SoftwareId");

            migrationBuilder.CreateIndex(
                name: "IX_Processes_MachineObservedProcessId",
                table: "Processes",
                column: "MachineObservedProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_Processors_ManufacturerId",
                table: "Processors",
                column: "ManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Softwares_PublisherId",
                table: "Softwares",
                column: "PublisherId");

            migrationBuilder.CreateIndex(
                name: "IX_StructureUnits_AccountId",
                table: "StructureUnits",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_StructureUnits_StructureUnitId",
                table: "StructureUnits",
                column: "StructureUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_StructureUnitUserRoles_RoleRoleId",
                table: "StructureUnitUserRoles",
                column: "RoleRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_StructureUnitUserRoles_StructureUnitId",
                table: "StructureUnitUserRoles",
                column: "StructureUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_StructureUnitUserRoles_UserUserId",
                table: "StructureUnitUserRoles",
                column: "UserUserId");

            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "Id", "Name", "MachineCount", "IsAvailable", "Description", "DefaultAgentInterval" },
                values: new object[] { 1, "Free", 100, true, "Free tier up to 100 agents", 60 });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "Name", "NormalizedName", "ConcurrencyStamp" },
                values: new object[,]
                {
                    { new Guid("7f4979f3-488f-4d87-a216-98c049f93c39"), "Admin", "ADMIN", "7f4979f3-488f-4d87-a216-98c049f93c39" },
                    { new Guid("9ac288f7-772b-4b9c-9a7e-21a6af294612"), "Manager", "MANAGER", "9ac288f7-772b-4b9c-9a7e-21a6af294612" },
                    { new Guid("103b2ead-e846-4d53-8562-c7e68d08bd2e"), "User", "USER", "103b2ead-e846-4d53-8562-c7e68d08bd2e" }
                });

            migrationBuilder.Sql(@"
                CREATE VIEW dbo.vMachineSoftwaresLicenses AS
                SELECT
                    ms.Id AS MachineSoftwareId,
                    m.Id AS MachineId,
                    ms.SoftwareId,
                    assignedLicense.LicenseId,
                    m.CurrentLinkedStructureUnitId,
                    CAST(CASE
                        WHEN assignedLicense.LicenseId IS NOT NULL
                         AND assignedLicense.BeginDate <= SYSUTCDATETIME()
                         AND assignedLicense.ExpirationDate >= SYSUTCDATETIME()
                        THEN 1 ELSE 0 END AS bit) AS IsActive
                FROM dbo.MachineSoftwares AS ms
                INNER JOIN dbo.Machines AS m ON m.Id = ms.MachineId
                OUTER APPLY (
                    SELECT TOP (1)
                        l.Id AS LicenseId,
                        l.BeginDate,
                        l.ExpirationDate
                    FROM dbo.LicenseMachineSoftwares AS lms
                    INNER JOIN dbo.LicenseSoftwares AS ls ON ls.Id = lms.LicenseSoftwareId
                    INNER JOIN dbo.Licenses AS l ON l.Id = ls.LicenseId
                    WHERE lms.MachineSoftwareId = ms.Id
                      AND lms.IsDeleted = 0
                      AND ls.SoftwareId = ms.SoftwareId
                    ORDER BY
                        CASE WHEN l.BeginDate <= SYSUTCDATETIME()
                                   AND l.ExpirationDate >= SYSUTCDATETIME()
                             THEN 0 ELSE 1 END,
                        l.ExpirationDate DESC
                ) AS assignedLicense;
                ");

            migrationBuilder.Sql(@"
                CREATE VIEW dbo.vMachineSoftwares AS
                SELECT
                    m.Id AS MachineId,
                    COUNT(ms.MachineSoftwareId) AS SoftwaresTotalCount,
                    COALESCE(SUM(CASE WHEN ms.IsActive = 1 THEN 1 ELSE 0 END), 0) AS SoftwaresIsActiveCount,
                    COALESCE(SUM(CASE WHEN ms.LicenseId IS NOT NULL AND ms.IsActive = 0 THEN 1 ELSE 0 END), 0) AS SoftwaresIsExpiredCount,
                    COALESCE(SUM(CASE WHEN ms.LicenseId IS NULL THEN 1 ELSE 0 END), 0) AS SoftwaresUnlicensedCount
                FROM dbo.Machines AS m
                LEFT JOIN dbo.vMachineSoftwaresLicenses AS ms ON ms.MachineId = m.Id
                GROUP BY m.Id;
                ");

            migrationBuilder.Sql(@"
                CREATE VIEW dbo.vSoftwareCurrentLinkedStructureUnits AS
                SELECT
                    ms.SoftwareId,
                    ms.CurrentLinkedStructureUnitId,
                    COUNT(*) AS SoftwaresTotalCount,
                    SUM(CASE WHEN ms.IsActive = 1 THEN 1 ELSE 0 END) AS SoftwaresIsActiveCount,
                    SUM(CASE WHEN ms.LicenseId IS NOT NULL AND ms.IsActive = 0 THEN 1 ELSE 0 END) AS SoftwaresIsExpiredLicenseCount,
                    SUM(CASE WHEN ms.LicenseId IS NULL THEN 1 ELSE 0 END) AS SoftwaresUnlicensedCount
                FROM dbo.vMachineSoftwaresLicenses AS ms
                GROUP BY ms.SoftwareId, ms.CurrentLinkedStructureUnitId;
                ");

            migrationBuilder.Sql(@"
DECLARE @LicenseTypes TABLE (ShortName nvarchar(max), Name nvarchar(max));
INSERT INTO @LicenseTypes (ShortName, Name) VALUES
    (N'MIT', N'Massachusetts Institute of Technology License'),
    (N'Apache-2.0', N'Apache License 2.0'),
    (N'BSD', N'Berkeley Software Distribution License (2-Clause / 3-Clause)'),
    (N'0BSD', N'BSD Zero Clause License'),
    (N'ISC', N'Internet Systems Consortium License'),
    (N'BSL-1.0', N'Boost Software License 1.0'),
    (N'GPL', N'GNU General Public License (GPL-2.0 / GPL-3.0)'),
    (N'AGPL', N'GNU Affero General Public License (AGPL-3.0)'),
    (N'LGPL', N'GNU Lesser General Public License (LGPL-2.1 / LGPL-3.0)'),
    (N'MPL-2.0', N'Mozilla Public License 2.0'),
    (N'EPL-2.0', N'Eclipse Public License 2.0'),
    (N'CDDL-1.0', N'Common Development and Distribution License 1.0'),
    (N'EUPL-1.2', N'European Union Public Licence 1.2'),
    (N'CC0-1.0', N'Creative Commons Zero v1.0 Universal'),
    (N'CC-BY-4.0', N'Creative Commons Attribution 4.0 International'),
    (N'BUSL-1.1', N'Business Source License 1.1'),
    (N'SSPL', N'Server Side Public License'),
    (N'EULA', N'End User License Agreement'),
    (N'OEM', N'Original Equipment Manufacturer'),
    (N'SaaS', N'Software as a Service'),
    (N'CAL', N'Client Access License'),
    (N'EA', N'Enterprise Agreement'),
    (N'SLA', N'Service Level Agreement'),
    (N'VLA / VLP', N'Volume Licensing Agreement / Program'),
    (N'FPP', N'Full Packaged Product'),
    (N'SPLA', N'Service Provider License Agreement'),
    (N'NFR', N'Not For Resale'),
    (N'BYOL', N'Bring Your Own License'),
    (N'FOSS / FLOSS', N'Free (Libre) and Open Source Software');

INSERT INTO dbo.LicenseTypes (ShortName, Name)
SELECT source.ShortName, source.Name
FROM @LicenseTypes AS source
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.LicenseTypes AS existing WHERE existing.ShortName = source.ShortName
);

CREATE TABLE dbo.AgentEnrollmentCodes
(
    Id uniqueidentifier NOT NULL CONSTRAINT PK_AgentEnrollmentCodes PRIMARY KEY,
    CompanyUniqueId uniqueidentifier NOT NULL,
    CodeHash nvarchar(64) NOT NULL,
    CreatedOn datetime2 NOT NULL,
    ExpiresAt datetime2 NOT NULL,
    UsedOn datetime2 NULL,
    RevokedOn datetime2 NULL,
    CONSTRAINT UQ_AgentEnrollmentCodes_CodeHash UNIQUE (CodeHash)
);
CREATE INDEX IX_AgentEnrollmentCodes_Company ON dbo.AgentEnrollmentCodes(CompanyUniqueId, ExpiresAt);

CREATE TABLE dbo.AgentMachineCredentials
(
    Id uniqueidentifier NOT NULL CONSTRAINT PK_AgentMachineCredentials PRIMARY KEY,
    CompanyUniqueId uniqueidentifier NOT NULL,
    MachineUniqueId uniqueidentifier NULL,
    PublicKeyBase64 nvarchar(256) NOT NULL,
    CredentialHash nvarchar(64) NOT NULL,
    IssuedAt datetime2 NOT NULL,
    ExpiresAt datetime2 NOT NULL,
    RevokedOn datetime2 NULL,
    CONSTRAINT UQ_AgentMachineCredentials_CredentialHash UNIQUE (CredentialHash)
);
CREATE INDEX IX_AgentMachineCredentials_Machine ON dbo.AgentMachineCredentials(MachineUniqueId);

CREATE TABLE dbo.AgentRequestNonces
(
    CredentialId uniqueidentifier NOT NULL,
    Nonce nvarchar(64) NOT NULL,
    UsedAt datetime2 NOT NULL,
    CONSTRAINT PK_AgentRequestNonces PRIMARY KEY (CredentialId, Nonce)
);
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vSoftwareCurrentLinkedStructureUnits;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vMachineSoftwares;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vMachineSoftwaresLicenses;");
            migrationBuilder.Sql("DROP TABLE IF EXISTS dbo.AgentRequestNonces; DROP TABLE IF EXISTS dbo.AgentMachineCredentials; DROP TABLE IF EXISTS dbo.AgentEnrollmentCodes;");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "DeletedMachines");

            migrationBuilder.DropTable(
                name: "Documents");

            migrationBuilder.DropTable(
                name: "Feedbacks");

            migrationBuilder.DropTable(
                name: "LicenseAlertUsers");

            migrationBuilder.DropTable(
                name: "LicenseMachineSoftwares");

            migrationBuilder.DropTable(
                name: "LicenseRequestDocuments");

            migrationBuilder.DropTable(
                name: "LicenseRequestHistories");

            migrationBuilder.DropTable(
                name: "MachineDomainUsers");

            migrationBuilder.DropTable(
                name: "MachineOperationSystems");

            migrationBuilder.DropTable(
                name: "MachineSoftwareHistories");

            migrationBuilder.DropTable(
                name: "MachineStructureUnits");

            migrationBuilder.DropTable(
                name: "MachineUsers");

            migrationBuilder.DropTable(
                name: "NetworkAdapters");

            migrationBuilder.DropTable(
                name: "Processes");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "StructureUnitUserRoles");

            migrationBuilder.DropTable(
                name: "UploadedDocuments");

            migrationBuilder.DropTable(
                name: "LicenseAlerts");

            migrationBuilder.DropTable(
                name: "LicenseSoftwares");

            migrationBuilder.DropTable(
                name: "MachineSoftwares");

            migrationBuilder.DropTable(
                name: "OperationSystems");

            migrationBuilder.DropTable(
                name: "MachineObservedProcesses");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Licenses");

            migrationBuilder.DropTable(
                name: "Observables");

            migrationBuilder.DropTable(
                name: "LicenseRequests");

            migrationBuilder.DropTable(
                name: "LicenseTypes");

            migrationBuilder.DropTable(
                name: "Machines");

            migrationBuilder.DropTable(
                name: "Softwares");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "DomainUsers");

            migrationBuilder.DropTable(
                name: "Processors");

            migrationBuilder.DropTable(
                name: "Publishers");

            migrationBuilder.DropTable(
                name: "StructureUnits");

            migrationBuilder.DropTable(
                name: "Manufacturers");

            migrationBuilder.DropTable(
                name: "Accounts");
        }
    }
}
