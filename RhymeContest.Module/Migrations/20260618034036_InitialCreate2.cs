using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhymeContest.Module.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DailyTasks",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TargetValue = table.Column<int>(type: "int", nullable: false),
                    XpReward = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyTasks", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ModelDifferences",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContextId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Version = table.Column<int>(type: "int", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModelDifferences", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PermissionPolicyRoleBase",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAdministrative = table.Column<bool>(type: "bit", nullable: false),
                    CanEditModel = table.Column<bool>(type: "bit", nullable: false),
                    PermissionPolicy = table.Column<int>(type: "int", nullable: false),
                    IsAllowPermissionPriority = table.Column<bool>(type: "bit", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(34)", maxLength: 34, nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionPolicyRoleBase", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PermissionPolicyUser",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ChangePasswordOnFirstLogon = table.Column<bool>(type: "bit", nullable: false),
                    StoredPassword = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: true),
                    LockoutEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SubscriptionType = table.Column<int>(type: "int", nullable: true),
                    SubscriptionUntil = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Xp = table.Column<int>(type: "int", nullable: true),
                    Level = table.Column<int>(type: "int", nullable: true),
                    NextLevelXp = table.Column<int>(type: "int", nullable: true),
                    CurrentStreak = table.Column<int>(type: "int", nullable: true),
                    BestStreak = table.Column<int>(type: "int", nullable: true),
                    LastActiveOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OldFirebirdPoetId = table.Column<int>(type: "int", nullable: true),
                    OldSiteId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OldNameId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nickname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PoetUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsPoet = table.Column<bool>(type: "bit", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionPolicyUser", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PoemTags",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoemTags", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PoetBadges",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    XpReward = table.Column<int>(type: "int", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoetBadges", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ModelDifferenceAspects",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Xml = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModelDifferenceAspects", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ModelDifferenceAspects_ModelDifferences_OwnerID",
                        column: x => x.OwnerID,
                        principalTable: "ModelDifferences",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PermissionPolicyActionPermissionObject",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ActionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionPolicyActionPermissionObject", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PermissionPolicyActionPermissionObject_PermissionPolicyRoleBase_RoleID",
                        column: x => x.RoleID,
                        principalTable: "PermissionPolicyRoleBase",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "PermissionPolicyNavigationPermissionObject",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ItemPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TargetTypeFullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NavigateState = table.Column<int>(type: "int", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionPolicyNavigationPermissionObject", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PermissionPolicyNavigationPermissionObject_PermissionPolicyRoleBase_RoleID",
                        column: x => x.RoleID,
                        principalTable: "PermissionPolicyRoleBase",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "PermissionPolicyTypePermissionObject",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TargetTypeFullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoleID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReadState = table.Column<int>(type: "int", nullable: true),
                    WriteState = table.Column<int>(type: "int", nullable: true),
                    CreateState = table.Column<int>(type: "int", nullable: true),
                    DeleteState = table.Column<int>(type: "int", nullable: true),
                    NavigateState = table.Column<int>(type: "int", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionPolicyTypePermissionObject", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PermissionPolicyTypePermissionObject_PermissionPolicyRoleBase_RoleID",
                        column: x => x.RoleID,
                        principalTable: "PermissionPolicyRoleBase",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Anthologies",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    CreatedByID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PublishedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Anthologies", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Anthologies_PermissionPolicyUser_CreatedByID",
                        column: x => x.CreatedByID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "ApplicationRoles",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoleType = table.Column<int>(type: "int", nullable: false),
                    ParentRoleId = table.Column<int>(type: "int", nullable: true),
                    ApplicationUserID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationRoles", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ApplicationRoles_ApplicationRoles_ParentRoleId",
                        column: x => x.ParentRoleId,
                        principalTable: "ApplicationRoles",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_ApplicationRoles_PermissionPolicyUser_ApplicationUserID",
                        column: x => x.ApplicationUserID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "AuthorFollows",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FollowerID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FollowingID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuthorFollows", x => x.ID);
                    table.ForeignKey(
                        name: "FK_AuthorFollows_PermissionPolicyUser_FollowerID",
                        column: x => x.FollowerID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_AuthorFollows_PermissionPolicyUser_FollowingID",
                        column: x => x.FollowingID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Contests",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VoteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SubmissionEndsAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Visibility = table.Column<int>(type: "int", nullable: false),
                    LifecycleStatus = table.Column<int>(type: "int", nullable: false),
                    HostID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    InviteCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OldFirebirdContestId = table.Column<int>(type: "int", nullable: true),
                    OldFirebirdContestNameId = table.Column<int>(type: "int", nullable: true),
                    ContestNumber = table.Column<int>(type: "int", nullable: false),
                    OldOwnerPoetId = table.Column<int>(type: "int", nullable: true),
                    IsOpened = table.Column<bool>(type: "bit", nullable: false),
                    IsReceptionClosed = table.Column<bool>(type: "bit", nullable: false),
                    IsVoteClosed = table.Column<bool>(type: "bit", nullable: false),
                    IsRevealed = table.Column<bool>(type: "bit", nullable: false),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contests", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Contests_PermissionPolicyUser_HostID",
                        column: x => x.HostID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "DailyTaskProgresses",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TaskID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProgressValue = table.Column<int>(type: "int", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    RewardClaimed = table.Column<bool>(type: "bit", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyTaskProgresses", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DailyTaskProgresses_DailyTasks_TaskID",
                        column: x => x.TaskID,
                        principalTable: "DailyTasks",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_DailyTaskProgresses_PermissionPolicyUser_UserID",
                        column: x => x.UserID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PdfExportRequests",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TargetKind = table.Column<int>(type: "int", nullable: false),
                    TargetId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestedByID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ErrorText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PdfExportRequests", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PdfExportRequests_PermissionPolicyUser_RequestedByID",
                        column: x => x.RequestedByID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "PermissionPolicyRolePermissionPolicyUser",
                columns: table => new
                {
                    RolesID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsersID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionPolicyRolePermissionPolicyUser", x => new { x.RolesID, x.UsersID });
                    table.ForeignKey(
                        name: "FK_PermissionPolicyRolePermissionPolicyUser_PermissionPolicyRoleBase_RolesID",
                        column: x => x.RolesID,
                        principalTable: "PermissionPolicyRoleBase",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PermissionPolicyRolePermissionPolicyUser_PermissionPolicyUser_UsersID",
                        column: x => x.UsersID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PermissionPolicyUserLoginInfo",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoginProviderName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderUserKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserForeignKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionPolicyUserLoginInfo", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PermissionPolicyUserLoginInfo_PermissionPolicyUser_UserForeignKey",
                        column: x => x.UserForeignKey,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PoemCollections",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Visibility = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoemCollections", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PoemCollections_PermissionPolicyUser_OwnerID",
                        column: x => x.OwnerID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Poems",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AuthorID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PublishedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ViewsCount = table.Column<int>(type: "int", nullable: false),
                    SourceUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Poems", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Poems_PermissionPolicyUser_AuthorID",
                        column: x => x.AuthorID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PoetBooks",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AuthorID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CoverUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PublishedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoetBooks", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PoetBooks_PermissionPolicyUser_AuthorID",
                        column: x => x.AuthorID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PoetDonations",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromUserID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ToAuthorID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsHidden = table.Column<bool>(type: "bit", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoetDonations", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PoetDonations_PermissionPolicyUser_FromUserID",
                        column: x => x.FromUserID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_PoetDonations_PermissionPolicyUser_ToAuthorID",
                        column: x => x.ToAuthorID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "PoetPatronSubscriptions",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatronID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AuthorID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MonthlyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndsOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoetPatronSubscriptions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PoetPatronSubscriptions_PermissionPolicyUser_AuthorID",
                        column: x => x.AuthorID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_PoetPatronSubscriptions_PermissionPolicyUser_PatronID",
                        column: x => x.PatronID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "PoetBadgeAwards",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BadgeID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    AwardedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoetBadgeAwards", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PoetBadgeAwards_PermissionPolicyUser_UserID",
                        column: x => x.UserID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PoetBadgeAwards_PoetBadges_BadgeID",
                        column: x => x.BadgeID,
                        principalTable: "PoetBadges",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "PermissionPolicyMemberPermissionsObject",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Members = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Criteria = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReadState = table.Column<int>(type: "int", nullable: true),
                    WriteState = table.Column<int>(type: "int", nullable: true),
                    TypePermissionObjectID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionPolicyMemberPermissionsObject", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PermissionPolicyMemberPermissionsObject_PermissionPolicyTypePermissionObject_TypePermissionObjectID",
                        column: x => x.TypePermissionObjectID,
                        principalTable: "PermissionPolicyTypePermissionObject",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "PermissionPolicyObjectPermissionsObject",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Criteria = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReadState = table.Column<int>(type: "int", nullable: true),
                    WriteState = table.Column<int>(type: "int", nullable: true),
                    DeleteState = table.Column<int>(type: "int", nullable: true),
                    NavigateState = table.Column<int>(type: "int", nullable: true),
                    TypePermissionObjectID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionPolicyObjectPermissionsObject", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PermissionPolicyObjectPermissionsObject_PermissionPolicyTypePermissionObject_TypePermissionObjectID",
                        column: x => x.TypePermissionObjectID,
                        principalTable: "PermissionPolicyTypePermissionObject",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "ApplicationPermissions",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TargetType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PermissionType = table.Column<int>(type: "int", nullable: false),
                    Allowed = table.Column<bool>(type: "bit", nullable: false),
                    RoleID = table.Column<int>(type: "int", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationPermissions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ApplicationPermissions_ApplicationRoles_RoleID",
                        column: x => x.RoleID,
                        principalTable: "ApplicationRoles",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContestMemberships",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContestID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    AssignedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AssignedByID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestMemberships", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ContestMemberships_Contests_ContestID",
                        column: x => x.ContestID,
                        principalTable: "Contests",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContestMemberships_PermissionPolicyUser_AssignedByID",
                        column: x => x.AssignedByID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_ContestMemberships_PermissionPolicyUser_UserID",
                        column: x => x.UserID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContestRevealSnapshots",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContestId = table.Column<int>(type: "int", nullable: true),
                    ContestTitleSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContestStatusSnapshot = table.Column<int>(type: "int", nullable: false),
                    StartDateSnapshot = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VoteDateSnapshot = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDateSnapshot = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevealedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevealedBySnapshot = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalEntries = table.Column<int>(type: "int", nullable: false),
                    TotalCountedRatings = table.Column<int>(type: "int", nullable: false),
                    TotalPenalties = table.Column<int>(type: "int", nullable: false),
                    IsLocked = table.Column<bool>(type: "bit", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestRevealSnapshots", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ContestRevealSnapshots_Contests_ContestId",
                        column: x => x.ContestId,
                        principalTable: "Contests",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ContestTopicSuggestions",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContestID = table.Column<int>(type: "int", nullable: true),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    SuggestedByID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsWinnerPriority = table.Column<bool>(type: "bit", nullable: false),
                    SourceNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestTopicSuggestions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ContestTopicSuggestions_Contests_ContestID",
                        column: x => x.ContestID,
                        principalTable: "Contests",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ContestTopicSuggestions_PermissionPolicyUser_SuggestedByID",
                        column: x => x.SuggestedByID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "PoetMedals",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AwardedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ContestID = table.Column<int>(type: "int", nullable: true),
                    Place = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoetMedals", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PoetMedals_Contests_ContestID",
                        column: x => x.ContestID,
                        principalTable: "Contests",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_PoetMedals_PermissionPolicyUser_UserId",
                        column: x => x.UserId,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "AnthologyEntries",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AnthologyID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PoemID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    EditorNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnthologyEntries", x => x.ID);
                    table.ForeignKey(
                        name: "FK_AnthologyEntries_Anthologies_AnthologyID",
                        column: x => x.AnthologyID,
                        principalTable: "Anthologies",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_AnthologyEntries_Poems_PoemID",
                        column: x => x.PoemID,
                        principalTable: "Poems",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "FeaturedPoems",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PoemID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StartsOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndsOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeaturedPoems", x => x.ID);
                    table.ForeignKey(
                        name: "FK_FeaturedPoems_Poems_PoemID",
                        column: x => x.PoemID,
                        principalTable: "Poems",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "PoemCollectionItems",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CollectionID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PoemID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AddedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoemCollectionItems", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PoemCollectionItems_PoemCollections_CollectionID",
                        column: x => x.CollectionID,
                        principalTable: "PoemCollections",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PoemCollectionItems_Poems_PoemID",
                        column: x => x.PoemID,
                        principalTable: "Poems",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PoemComments",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PoemID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AuthorID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ParentCommentID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsHidden = table.Column<bool>(type: "bit", nullable: false),
                    IsModeratorComment = table.Column<bool>(type: "bit", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoemComments", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PoemComments_PermissionPolicyUser_AuthorID",
                        column: x => x.AuthorID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PoemComments_PoemComments_ParentCommentID",
                        column: x => x.ParentCommentID,
                        principalTable: "PoemComments",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_PoemComments_Poems_PoemID",
                        column: x => x.PoemID,
                        principalTable: "Poems",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PoemLikes",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PoemID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UserID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoemLikes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PoemLikes_PermissionPolicyUser_UserID",
                        column: x => x.UserID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PoemLikes_Poems_PoemID",
                        column: x => x.PoemID,
                        principalTable: "Poems",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PoemTagLinks",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PoemID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TagID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoemTagLinks", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PoemTagLinks_PoemTags_TagID",
                        column: x => x.TagID,
                        principalTable: "PoemTags",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PoemTagLinks_Poems_PoemID",
                        column: x => x.PoemID,
                        principalTable: "Poems",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PoetryActivityItems",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActorID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PoemID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoetryActivityItems", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PoetryActivityItems_PermissionPolicyUser_ActorID",
                        column: x => x.ActorID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_PoetryActivityItems_Poems_PoemID",
                        column: x => x.PoemID,
                        principalTable: "Poems",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "PoetBookChapters",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BookID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    PoemID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CustomText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoetBookChapters", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PoetBookChapters_Poems_PoemID",
                        column: x => x.PoemID,
                        principalTable: "Poems",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_PoetBookChapters_PoetBooks_BookID",
                        column: x => x.BookID,
                        principalTable: "PoetBooks",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ContestRevealEntrySnapshots",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SnapshotId = table.Column<int>(type: "int", nullable: true),
                    OriginalEntryId = table.Column<int>(type: "int", nullable: true),
                    EntryNumber = table.Column<int>(type: "int", nullable: false),
                    TopicNameSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntryTitleSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PoemTextSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AuthorDisplayNameSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OriginalAuthorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FinalScore = table.Column<int>(type: "int", nullable: false),
                    VoteCount = table.Column<int>(type: "int", nullable: false),
                    AverageScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Place = table.Column<int>(type: "int", nullable: false),
                    IsWinner = table.Column<bool>(type: "bit", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestRevealEntrySnapshots", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ContestRevealEntrySnapshots_ContestRevealSnapshots_SnapshotId",
                        column: x => x.SnapshotId,
                        principalTable: "ContestRevealSnapshots",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ContestTopics",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContestID = table.Column<int>(type: "int", nullable: true),
                    Number = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    IsBonus = table.Column<bool>(type: "bit", nullable: false),
                    AllowsPreviouslyPublished = table.Column<bool>(type: "bit", nullable: false),
                    RequiresMainEntryBeforeBonus = table.Column<bool>(type: "bit", nullable: false),
                    RulesText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceSuggestionID = table.Column<int>(type: "int", nullable: true),
                    ProposedByID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestTopics", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ContestTopics_ContestTopicSuggestions_SourceSuggestionID",
                        column: x => x.SourceSuggestionID,
                        principalTable: "ContestTopicSuggestions",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_ContestTopics_Contests_ContestID",
                        column: x => x.ContestID,
                        principalTable: "Contests",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ContestTopics_PermissionPolicyUser_ProposedByID",
                        column: x => x.ProposedByID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "ContestTopicSelectionVotes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SuggestionID = table.Column<int>(type: "int", nullable: true),
                    VoterID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Decision = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestTopicSelectionVotes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ContestTopicSelectionVotes_ContestTopicSuggestions_SuggestionID",
                        column: x => x.SuggestionID,
                        principalTable: "ContestTopicSuggestions",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ContestTopicSelectionVotes_PermissionPolicyUser_VoterID",
                        column: x => x.VoterID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "PoemCommentLikes",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommentID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UserID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoemCommentLikes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PoemCommentLikes_PermissionPolicyUser_UserID",
                        column: x => x.UserID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_PoemCommentLikes_PoemComments_CommentID",
                        column: x => x.CommentID,
                        principalTable: "PoemComments",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ContestRevealRatingSnapshots",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntrySnapshotId = table.Column<int>(type: "int", nullable: true),
                    OriginalRatingId = table.Column<int>(type: "int", nullable: true),
                    Score = table.Column<int>(type: "int", nullable: false),
                    PenaltyScore = table.Column<int>(type: "int", nullable: false),
                    CountedScore = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VoterHiddenForever = table.Column<bool>(type: "bit", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestRevealRatingSnapshots", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ContestRevealRatingSnapshots_ContestRevealEntrySnapshots_EntrySnapshotId",
                        column: x => x.EntrySnapshotId,
                        principalTable: "ContestRevealEntrySnapshots",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ContestEntries",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TopicName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TopicID = table.Column<int>(type: "int", nullable: true),
                    PoemTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PoemText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModerationStatus = table.Column<int>(type: "int", nullable: false),
                    ModeratedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModerationComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Picture = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    ContestID = table.Column<int>(type: "int", nullable: true),
                    AuthorID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TotalScore = table.Column<int>(type: "int", nullable: false),
                    VoteCount = table.Column<int>(type: "int", nullable: false),
                    AverageScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    IsWinner = table.Column<bool>(type: "bit", nullable: false),
                    OldFirebirdEntryId = table.Column<int>(type: "int", nullable: true),
                    OldFirebirdRhymeId = table.Column<int>(type: "int", nullable: true),
                    OldFirebirdPoetId = table.Column<int>(type: "int", nullable: true),
                    OldFirebirdTopicId = table.Column<int>(type: "int", nullable: true),
                    EntryNumber = table.Column<int>(type: "int", nullable: false),
                    OutOfContest = table.Column<bool>(type: "bit", nullable: false),
                    IsPreviouslyPublished = table.Column<bool>(type: "bit", nullable: false),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    ImportedRate = table.Column<int>(type: "int", nullable: false),
                    SourceUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestEntries", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ContestEntries_ContestTopics_TopicID",
                        column: x => x.TopicID,
                        principalTable: "ContestTopics",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ContestEntries_Contests_ContestID",
                        column: x => x.ContestID,
                        principalTable: "Contests",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ContestEntries_PermissionPolicyUser_AuthorID",
                        column: x => x.AuthorID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ContestActivityItems",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContestID = table.Column<int>(type: "int", nullable: true),
                    EntryID = table.Column<int>(type: "int", nullable: true),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestActivityItems", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ContestActivityItems_ContestEntries_EntryID",
                        column: x => x.EntryID,
                        principalTable: "ContestEntries",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ContestActivityItems_Contests_ContestID",
                        column: x => x.ContestID,
                        principalTable: "Contests",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ContestComments",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntryID = table.Column<int>(type: "int", nullable: true),
                    AuthorID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsHidden = table.Column<bool>(type: "bit", nullable: false),
                    IsModeratorComment = table.Column<bool>(type: "bit", nullable: false),
                    ParentCommentID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestComments", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ContestComments_ContestComments_ParentCommentID",
                        column: x => x.ParentCommentID,
                        principalTable: "ContestComments",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_ContestComments_ContestEntries_EntryID",
                        column: x => x.EntryID,
                        principalTable: "ContestEntries",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ContestComments_PermissionPolicyUser_AuthorID",
                        column: x => x.AuthorID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ContestFavorites",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    ContestID = table.Column<int>(type: "int", nullable: true),
                    EntryID = table.Column<int>(type: "int", nullable: true),
                    FavoriteAuthorID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestFavorites", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ContestFavorites_ContestEntries_EntryID",
                        column: x => x.EntryID,
                        principalTable: "ContestEntries",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ContestFavorites_Contests_ContestID",
                        column: x => x.ContestID,
                        principalTable: "Contests",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ContestFavorites_PermissionPolicyUser_FavoriteAuthorID",
                        column: x => x.FavoriteAuthorID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_ContestFavorites_PermissionPolicyUser_UserID",
                        column: x => x.UserID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ContestNotifications",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    ContestID = table.Column<int>(type: "int", nullable: true),
                    EntryID = table.Column<int>(type: "int", nullable: true),
                    RecipientID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReadOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestNotifications", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ContestNotifications_ContestEntries_EntryID",
                        column: x => x.EntryID,
                        principalTable: "ContestEntries",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ContestNotifications_Contests_ContestID",
                        column: x => x.ContestID,
                        principalTable: "Contests",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ContestNotifications_PermissionPolicyUser_RecipientID",
                        column: x => x.RecipientID,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ContestRatings",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContestEntryId = table.Column<int>(type: "int", nullable: true),
                    VoterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Score = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsCounted = table.Column<bool>(type: "bit", nullable: false),
                    IsPenalty = table.Column<bool>(type: "bit", nullable: false),
                    PenaltyReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VoterIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VoteFingerprint = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    OldFirebirdVoteId = table.Column<int>(type: "int", nullable: true),
                    OldFirebirdVoteSheetId = table.Column<int>(type: "int", nullable: true),
                    PenaltyScore = table.Column<int>(type: "int", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestRatings", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ContestRatings_ContestEntries_ContestEntryId",
                        column: x => x.ContestEntryId,
                        principalTable: "ContestEntries",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ContestRatings_PermissionPolicyUser_VoterId",
                        column: x => x.VoterId,
                        principalTable: "PermissionPolicyUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "VoteAuditTrails",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RatingID = table.Column<int>(type: "int", nullable: true),
                    Score = table.Column<int>(type: "int", nullable: false),
                    CommentSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsVisibleAfterReveal = table.Column<bool>(type: "bit", nullable: false),
                    GCRecord = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    OptimisticLockField = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VoteAuditTrails", x => x.ID);
                    table.ForeignKey(
                        name: "FK_VoteAuditTrails_ContestRatings_RatingID",
                        column: x => x.RatingID,
                        principalTable: "ContestRatings",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Anthologies_CreatedByID",
                table: "Anthologies",
                column: "CreatedByID");

            migrationBuilder.CreateIndex(
                name: "IX_AnthologyEntries_AnthologyID",
                table: "AnthologyEntries",
                column: "AnthologyID");

            migrationBuilder.CreateIndex(
                name: "IX_AnthologyEntries_PoemID",
                table: "AnthologyEntries",
                column: "PoemID");

            migrationBuilder.CreateIndex(
                name: "IX_AnthologyEntries_SortOrder",
                table: "AnthologyEntries",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationPermissions_RoleID",
                table: "ApplicationPermissions",
                column: "RoleID");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationRoles_ApplicationUserID",
                table: "ApplicationRoles",
                column: "ApplicationUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationRoles_ParentRoleId",
                table: "ApplicationRoles",
                column: "ParentRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AuthorFollows_FollowerID",
                table: "AuthorFollows",
                column: "FollowerID");

            migrationBuilder.CreateIndex(
                name: "IX_AuthorFollows_FollowingID",
                table: "AuthorFollows",
                column: "FollowingID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestActivityItems_ContestID",
                table: "ContestActivityItems",
                column: "ContestID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestActivityItems_EntryID",
                table: "ContestActivityItems",
                column: "EntryID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestComments_AuthorID",
                table: "ContestComments",
                column: "AuthorID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestComments_EntryID",
                table: "ContestComments",
                column: "EntryID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestComments_ParentCommentID",
                table: "ContestComments",
                column: "ParentCommentID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestEntries_AuthorID",
                table: "ContestEntries",
                column: "AuthorID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestEntries_ContestID",
                table: "ContestEntries",
                column: "ContestID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestEntries_OldFirebirdEntryId",
                table: "ContestEntries",
                column: "OldFirebirdEntryId",
                unique: true,
                filter: "[OldFirebirdEntryId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ContestEntries_TopicID",
                table: "ContestEntries",
                column: "TopicID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestFavorites_ContestID",
                table: "ContestFavorites",
                column: "ContestID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestFavorites_EntryID",
                table: "ContestFavorites",
                column: "EntryID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestFavorites_FavoriteAuthorID",
                table: "ContestFavorites",
                column: "FavoriteAuthorID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestFavorites_UserID",
                table: "ContestFavorites",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestMemberships_AssignedByID",
                table: "ContestMemberships",
                column: "AssignedByID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestMemberships_ContestID",
                table: "ContestMemberships",
                column: "ContestID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestMemberships_UserID",
                table: "ContestMemberships",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestNotifications_ContestID",
                table: "ContestNotifications",
                column: "ContestID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestNotifications_EntryID",
                table: "ContestNotifications",
                column: "EntryID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestNotifications_RecipientID",
                table: "ContestNotifications",
                column: "RecipientID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestRatings_ContestEntryId_VoteFingerprint",
                table: "ContestRatings",
                columns: new[] { "ContestEntryId", "VoteFingerprint" },
                unique: true,
                filter: "[VoteFingerprint] IS NOT NULL AND [VoteFingerprint] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_ContestRatings_ContestEntryId_VoterId",
                table: "ContestRatings",
                columns: new[] { "ContestEntryId", "VoterId" },
                unique: true,
                filter: "[VoterId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ContestRatings_OldFirebirdVoteId",
                table: "ContestRatings",
                column: "OldFirebirdVoteId",
                unique: true,
                filter: "[OldFirebirdVoteId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ContestRatings_VoterId",
                table: "ContestRatings",
                column: "VoterId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestRevealEntrySnapshots_SnapshotId",
                table: "ContestRevealEntrySnapshots",
                column: "SnapshotId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestRevealRatingSnapshots_EntrySnapshotId",
                table: "ContestRevealRatingSnapshots",
                column: "EntrySnapshotId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestRevealSnapshots_ContestId",
                table: "ContestRevealSnapshots",
                column: "ContestId",
                unique: true,
                filter: "[ContestId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Contests_HostID",
                table: "Contests",
                column: "HostID");

            migrationBuilder.CreateIndex(
                name: "IX_Contests_OldFirebirdContestId",
                table: "Contests",
                column: "OldFirebirdContestId",
                unique: true,
                filter: "[OldFirebirdContestId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ContestTopics_ContestID",
                table: "ContestTopics",
                column: "ContestID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestTopics_ProposedByID",
                table: "ContestTopics",
                column: "ProposedByID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestTopics_SourceSuggestionID",
                table: "ContestTopics",
                column: "SourceSuggestionID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestTopicSelectionVotes_SuggestionID",
                table: "ContestTopicSelectionVotes",
                column: "SuggestionID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestTopicSelectionVotes_VoterID",
                table: "ContestTopicSelectionVotes",
                column: "VoterID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestTopicSuggestions_ContestID",
                table: "ContestTopicSuggestions",
                column: "ContestID");

            migrationBuilder.CreateIndex(
                name: "IX_ContestTopicSuggestions_SuggestedByID",
                table: "ContestTopicSuggestions",
                column: "SuggestedByID");

            migrationBuilder.CreateIndex(
                name: "IX_DailyTaskProgresses_Date",
                table: "DailyTaskProgresses",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_DailyTaskProgresses_TaskID",
                table: "DailyTaskProgresses",
                column: "TaskID");

            migrationBuilder.CreateIndex(
                name: "IX_DailyTaskProgresses_UserID",
                table: "DailyTaskProgresses",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_FeaturedPoems_Kind_StartsOn",
                table: "FeaturedPoems",
                columns: new[] { "Kind", "StartsOn" });

            migrationBuilder.CreateIndex(
                name: "IX_FeaturedPoems_PoemID",
                table: "FeaturedPoems",
                column: "PoemID");

            migrationBuilder.CreateIndex(
                name: "IX_ModelDifferenceAspects_OwnerID",
                table: "ModelDifferenceAspects",
                column: "OwnerID");

            migrationBuilder.CreateIndex(
                name: "IX_PdfExportRequests_CreatedOn",
                table: "PdfExportRequests",
                column: "CreatedOn");

            migrationBuilder.CreateIndex(
                name: "IX_PdfExportRequests_RequestedByID",
                table: "PdfExportRequests",
                column: "RequestedByID");

            migrationBuilder.CreateIndex(
                name: "IX_PermissionPolicyActionPermissionObject_RoleID",
                table: "PermissionPolicyActionPermissionObject",
                column: "RoleID");

            migrationBuilder.CreateIndex(
                name: "IX_PermissionPolicyMemberPermissionsObject_TypePermissionObjectID",
                table: "PermissionPolicyMemberPermissionsObject",
                column: "TypePermissionObjectID");

            migrationBuilder.CreateIndex(
                name: "IX_PermissionPolicyNavigationPermissionObject_RoleID",
                table: "PermissionPolicyNavigationPermissionObject",
                column: "RoleID");

            migrationBuilder.CreateIndex(
                name: "IX_PermissionPolicyObjectPermissionsObject_TypePermissionObjectID",
                table: "PermissionPolicyObjectPermissionsObject",
                column: "TypePermissionObjectID");

            migrationBuilder.CreateIndex(
                name: "IX_PermissionPolicyRolePermissionPolicyUser_UsersID",
                table: "PermissionPolicyRolePermissionPolicyUser",
                column: "UsersID");

            migrationBuilder.CreateIndex(
                name: "IX_PermissionPolicyTypePermissionObject_RoleID",
                table: "PermissionPolicyTypePermissionObject",
                column: "RoleID");

            migrationBuilder.CreateIndex(
                name: "IX_PermissionPolicyUser_OldFirebirdPoetId",
                table: "PermissionPolicyUser",
                column: "OldFirebirdPoetId",
                unique: true,
                filter: "[OldFirebirdPoetId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PermissionPolicyUserLoginInfo_LoginProviderName_ProviderUserKey",
                table: "PermissionPolicyUserLoginInfo",
                columns: new[] { "LoginProviderName", "ProviderUserKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PermissionPolicyUserLoginInfo_UserForeignKey",
                table: "PermissionPolicyUserLoginInfo",
                column: "UserForeignKey");

            migrationBuilder.CreateIndex(
                name: "IX_PoemCollectionItems_CollectionID",
                table: "PoemCollectionItems",
                column: "CollectionID");

            migrationBuilder.CreateIndex(
                name: "IX_PoemCollectionItems_PoemID",
                table: "PoemCollectionItems",
                column: "PoemID");

            migrationBuilder.CreateIndex(
                name: "IX_PoemCollections_OwnerID",
                table: "PoemCollections",
                column: "OwnerID");

            migrationBuilder.CreateIndex(
                name: "IX_PoemCommentLikes_CommentID",
                table: "PoemCommentLikes",
                column: "CommentID");

            migrationBuilder.CreateIndex(
                name: "IX_PoemCommentLikes_UserID",
                table: "PoemCommentLikes",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_PoemComments_AuthorID",
                table: "PoemComments",
                column: "AuthorID");

            migrationBuilder.CreateIndex(
                name: "IX_PoemComments_ParentCommentID",
                table: "PoemComments",
                column: "ParentCommentID");

            migrationBuilder.CreateIndex(
                name: "IX_PoemComments_PoemID",
                table: "PoemComments",
                column: "PoemID");

            migrationBuilder.CreateIndex(
                name: "IX_PoemLikes_PoemID",
                table: "PoemLikes",
                column: "PoemID");

            migrationBuilder.CreateIndex(
                name: "IX_PoemLikes_UserID",
                table: "PoemLikes",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Poems_AuthorID",
                table: "Poems",
                column: "AuthorID");

            migrationBuilder.CreateIndex(
                name: "IX_Poems_PublishedOn",
                table: "Poems",
                column: "PublishedOn");

            migrationBuilder.CreateIndex(
                name: "IX_PoemTagLinks_PoemID",
                table: "PoemTagLinks",
                column: "PoemID");

            migrationBuilder.CreateIndex(
                name: "IX_PoemTagLinks_TagID",
                table: "PoemTagLinks",
                column: "TagID");

            migrationBuilder.CreateIndex(
                name: "IX_PoetBadgeAwards_BadgeID",
                table: "PoetBadgeAwards",
                column: "BadgeID");

            migrationBuilder.CreateIndex(
                name: "IX_PoetBadgeAwards_Kind_AwardedOn",
                table: "PoetBadgeAwards",
                columns: new[] { "Kind", "AwardedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_PoetBadgeAwards_UserID",
                table: "PoetBadgeAwards",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_PoetBookChapters_BookID",
                table: "PoetBookChapters",
                column: "BookID");

            migrationBuilder.CreateIndex(
                name: "IX_PoetBookChapters_PoemID",
                table: "PoetBookChapters",
                column: "PoemID");

            migrationBuilder.CreateIndex(
                name: "IX_PoetBookChapters_SortOrder",
                table: "PoetBookChapters",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_PoetBooks_AuthorID",
                table: "PoetBooks",
                column: "AuthorID");

            migrationBuilder.CreateIndex(
                name: "IX_PoetDonations_CreatedOn",
                table: "PoetDonations",
                column: "CreatedOn");

            migrationBuilder.CreateIndex(
                name: "IX_PoetDonations_FromUserID",
                table: "PoetDonations",
                column: "FromUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PoetDonations_ToAuthorID",
                table: "PoetDonations",
                column: "ToAuthorID");

            migrationBuilder.CreateIndex(
                name: "IX_PoetMedals_ContestID",
                table: "PoetMedals",
                column: "ContestID");

            migrationBuilder.CreateIndex(
                name: "IX_PoetMedals_UserId",
                table: "PoetMedals",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PoetPatronSubscriptions_AuthorID",
                table: "PoetPatronSubscriptions",
                column: "AuthorID");

            migrationBuilder.CreateIndex(
                name: "IX_PoetPatronSubscriptions_IsActive",
                table: "PoetPatronSubscriptions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PoetPatronSubscriptions_PatronID",
                table: "PoetPatronSubscriptions",
                column: "PatronID");

            migrationBuilder.CreateIndex(
                name: "IX_PoetryActivityItems_ActorID",
                table: "PoetryActivityItems",
                column: "ActorID");

            migrationBuilder.CreateIndex(
                name: "IX_PoetryActivityItems_PoemID",
                table: "PoetryActivityItems",
                column: "PoemID");

            migrationBuilder.CreateIndex(
                name: "IX_VoteAuditTrails_RatingID",
                table: "VoteAuditTrails",
                column: "RatingID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnthologyEntries");

            migrationBuilder.DropTable(
                name: "ApplicationPermissions");

            migrationBuilder.DropTable(
                name: "AuthorFollows");

            migrationBuilder.DropTable(
                name: "ContestActivityItems");

            migrationBuilder.DropTable(
                name: "ContestComments");

            migrationBuilder.DropTable(
                name: "ContestFavorites");

            migrationBuilder.DropTable(
                name: "ContestMemberships");

            migrationBuilder.DropTable(
                name: "ContestNotifications");

            migrationBuilder.DropTable(
                name: "ContestRevealRatingSnapshots");

            migrationBuilder.DropTable(
                name: "ContestTopicSelectionVotes");

            migrationBuilder.DropTable(
                name: "DailyTaskProgresses");

            migrationBuilder.DropTable(
                name: "FeaturedPoems");

            migrationBuilder.DropTable(
                name: "ModelDifferenceAspects");

            migrationBuilder.DropTable(
                name: "PdfExportRequests");

            migrationBuilder.DropTable(
                name: "PermissionPolicyActionPermissionObject");

            migrationBuilder.DropTable(
                name: "PermissionPolicyMemberPermissionsObject");

            migrationBuilder.DropTable(
                name: "PermissionPolicyNavigationPermissionObject");

            migrationBuilder.DropTable(
                name: "PermissionPolicyObjectPermissionsObject");

            migrationBuilder.DropTable(
                name: "PermissionPolicyRolePermissionPolicyUser");

            migrationBuilder.DropTable(
                name: "PermissionPolicyUserLoginInfo");

            migrationBuilder.DropTable(
                name: "PoemCollectionItems");

            migrationBuilder.DropTable(
                name: "PoemCommentLikes");

            migrationBuilder.DropTable(
                name: "PoemLikes");

            migrationBuilder.DropTable(
                name: "PoemTagLinks");

            migrationBuilder.DropTable(
                name: "PoetBadgeAwards");

            migrationBuilder.DropTable(
                name: "PoetBookChapters");

            migrationBuilder.DropTable(
                name: "PoetDonations");

            migrationBuilder.DropTable(
                name: "PoetMedals");

            migrationBuilder.DropTable(
                name: "PoetPatronSubscriptions");

            migrationBuilder.DropTable(
                name: "PoetryActivityItems");

            migrationBuilder.DropTable(
                name: "VoteAuditTrails");

            migrationBuilder.DropTable(
                name: "Anthologies");

            migrationBuilder.DropTable(
                name: "ApplicationRoles");

            migrationBuilder.DropTable(
                name: "ContestRevealEntrySnapshots");

            migrationBuilder.DropTable(
                name: "DailyTasks");

            migrationBuilder.DropTable(
                name: "ModelDifferences");

            migrationBuilder.DropTable(
                name: "PermissionPolicyTypePermissionObject");

            migrationBuilder.DropTable(
                name: "PoemCollections");

            migrationBuilder.DropTable(
                name: "PoemComments");

            migrationBuilder.DropTable(
                name: "PoemTags");

            migrationBuilder.DropTable(
                name: "PoetBadges");

            migrationBuilder.DropTable(
                name: "PoetBooks");

            migrationBuilder.DropTable(
                name: "ContestRatings");

            migrationBuilder.DropTable(
                name: "ContestRevealSnapshots");

            migrationBuilder.DropTable(
                name: "PermissionPolicyRoleBase");

            migrationBuilder.DropTable(
                name: "Poems");

            migrationBuilder.DropTable(
                name: "ContestEntries");

            migrationBuilder.DropTable(
                name: "ContestTopics");

            migrationBuilder.DropTable(
                name: "ContestTopicSuggestions");

            migrationBuilder.DropTable(
                name: "Contests");

            migrationBuilder.DropTable(
                name: "PermissionPolicyUser");
        }
    }
}
