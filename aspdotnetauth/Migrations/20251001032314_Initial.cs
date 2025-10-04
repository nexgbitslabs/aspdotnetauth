using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace aspdotnetauth.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccountTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AcctTypeDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AcctTypeOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobTitles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TitleCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TitleDesc = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobTitles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MainMenu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MenuDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MenuDescFr = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainMenu", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MajorAccounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MacChdNo = table.Column<int>(type: "int", nullable: false),
                    MacChdDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MacCOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MajorAccounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TableName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CanRead = table.Column<bool>(type: "bit", nullable: false),
                    CanWrite = table.Column<bool>(type: "bit", nullable: false),
                    CanDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProjectCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectCodeId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProjectDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProjOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectCodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TranTypeDesc = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsMfaEnabled = table.Column<bool>(type: "bit", nullable: false),
                    IsMfaRequired = table.Column<bool>(type: "bit", nullable: false),
                    MfaSecret = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Years",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YearDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PerfYear = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Years", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MainmenuItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SMenuSubDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SMenuSubDescFr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrlLink = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MainMenuId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainmenuItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MainmenuItem_MainMenu_MainMenuId",
                        column: x => x.MainMenuId,
                        principalTable: "MainMenu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChartOfAccounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccNo = table.Column<int>(type: "int", nullable: false),
                    AccDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MajorAccountId = table.Column<int>(type: "int", nullable: false),
                    AccOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChartOfAccounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChartOfAccounts_MajorAccounts_MajorAccountId",
                        column: x => x.MajorAccountId,
                        principalTable: "MajorAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EditableProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileImg = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MemberId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Dob = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TitleId = table.Column<int>(type: "int", nullable: false),
                    Residence = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateJoined = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeathDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EditableProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EditableProfiles_JobTitles_TitleId",
                        column: x => x.TitleId,
                        principalTable: "JobTitles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EditableProfiles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GeneralLedgers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionId = table.Column<int>(type: "int", nullable: false),
                    GlTransDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OpTypeId = table.Column<int>(type: "int", nullable: false),
                    GlAccOpsTypeId = table.Column<int>(type: "int", nullable: true),
                    GlTransDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GlStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GlMember = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GlPostingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GlDebitAmt = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GlCreditAmt = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GlBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GlFiscalYear = table.Column<int>(type: "int", nullable: false),
                    GlProjectCode = table.Column<int>(type: "int", nullable: false),
                    ProjectCodesId = table.Column<int>(type: "int", nullable: true),
                    GlTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeneralLedgers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GeneralLedgers_AccountTypes_GlAccOpsTypeId",
                        column: x => x.GlAccOpsTypeId,
                        principalTable: "AccountTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GeneralLedgers_ProjectCodes_ProjectCodesId",
                        column: x => x.ProjectCodesId,
                        principalTable: "ProjectCodes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GeneralLedgers_Users_GlMember",
                        column: x => x.GlMember,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GeneralLedgers_Users_GlStaffId",
                        column: x => x.GlStaffId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GeneralLedgers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MainGeneralLedgers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionId = table.Column<int>(type: "int", nullable: false),
                    GlTransDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GlMainAccountId = table.Column<int>(type: "int", nullable: false),
                    MajorAccountId = table.Column<int>(type: "int", nullable: true),
                    GlSubAccountId = table.Column<int>(type: "int", nullable: false),
                    ChartOfAccountId = table.Column<int>(type: "int", nullable: true),
                    GlAccOpsType = table.Column<int>(type: "int", nullable: false),
                    AccountOpsTypeId = table.Column<int>(type: "int", nullable: true),
                    GlTransDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GlStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ProjectId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProjectCodesId = table.Column<int>(type: "int", nullable: true),
                    GlPostingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GlDebitAmt = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GlCreditAmt = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GClosingBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GlFiscalYear = table.Column<int>(type: "int", nullable: false),
                    GlTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainGeneralLedgers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MainGeneralLedgers_AccountTypes_AccountOpsTypeId",
                        column: x => x.AccountOpsTypeId,
                        principalTable: "AccountTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MainGeneralLedgers_ChartOfAccounts_ChartOfAccountId",
                        column: x => x.ChartOfAccountId,
                        principalTable: "ChartOfAccounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MainGeneralLedgers_MajorAccounts_MajorAccountId",
                        column: x => x.MajorAccountId,
                        principalTable: "MajorAccounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MainGeneralLedgers_ProjectCodes_ProjectCodesId",
                        column: x => x.ProjectCodesId,
                        principalTable: "ProjectCodes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MainGeneralLedgers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TransDocs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubAccDocDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubAccDocPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubAccDocRef = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransactionId = table.Column<int>(type: "int", nullable: false),
                    GeneralLedgerId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransDocs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransDocs_GeneralLedgers_GeneralLedgerId",
                        column: x => x.GeneralLedgerId,
                        principalTable: "GeneralLedgers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChartOfAccounts_MajorAccountId",
                table: "ChartOfAccounts",
                column: "MajorAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_EditableProfiles_TitleId",
                table: "EditableProfiles",
                column: "TitleId");

            migrationBuilder.CreateIndex(
                name: "IX_EditableProfiles_UserId",
                table: "EditableProfiles",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_GeneralLedgers_GlAccOpsTypeId",
                table: "GeneralLedgers",
                column: "GlAccOpsTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_GeneralLedgers_GlMember",
                table: "GeneralLedgers",
                column: "GlMember");

            migrationBuilder.CreateIndex(
                name: "IX_GeneralLedgers_GlStaffId",
                table: "GeneralLedgers",
                column: "GlStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_GeneralLedgers_ProjectCodesId",
                table: "GeneralLedgers",
                column: "ProjectCodesId");

            migrationBuilder.CreateIndex(
                name: "IX_GeneralLedgers_UserId",
                table: "GeneralLedgers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MainGeneralLedgers_AccountOpsTypeId",
                table: "MainGeneralLedgers",
                column: "AccountOpsTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MainGeneralLedgers_ChartOfAccountId",
                table: "MainGeneralLedgers",
                column: "ChartOfAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_MainGeneralLedgers_MajorAccountId",
                table: "MainGeneralLedgers",
                column: "MajorAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_MainGeneralLedgers_ProjectCodesId",
                table: "MainGeneralLedgers",
                column: "ProjectCodesId");

            migrationBuilder.CreateIndex(
                name: "IX_MainGeneralLedgers_UserId",
                table: "MainGeneralLedgers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MainmenuItem_MainMenuId",
                table: "MainmenuItem",
                column: "MainMenuId");

            migrationBuilder.CreateIndex(
                name: "IX_TransDocs_GeneralLedgerId",
                table: "TransDocs",
                column: "GeneralLedgerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EditableProfiles");

            migrationBuilder.DropTable(
                name: "MainGeneralLedgers");

            migrationBuilder.DropTable(
                name: "MainmenuItem");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "TransDocs");

            migrationBuilder.DropTable(
                name: "TransTypes");

            migrationBuilder.DropTable(
                name: "Years");

            migrationBuilder.DropTable(
                name: "JobTitles");

            migrationBuilder.DropTable(
                name: "ChartOfAccounts");

            migrationBuilder.DropTable(
                name: "MainMenu");

            migrationBuilder.DropTable(
                name: "GeneralLedgers");

            migrationBuilder.DropTable(
                name: "MajorAccounts");

            migrationBuilder.DropTable(
                name: "AccountTypes");

            migrationBuilder.DropTable(
                name: "ProjectCodes");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
