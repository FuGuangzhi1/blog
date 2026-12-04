using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Blog.Fu.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccessControl",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    ActionName = table.Column<string>(type: "TEXT", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessControl", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ChatRoom",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatRoom", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "DataDictionary",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: false),
                    ParentID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Sort = table.Column<int>(type: "INTEGER", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataDictionary", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DataDictionary_DataDictionary_ParentID",
                        column: x => x.ParentID,
                        principalTable: "DataDictionary",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Diary",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    Tilte = table.Column<string>(type: "TEXT", nullable: true),
                    Weather = table.Column<string>(type: "TEXT", nullable: true),
                    Mood = table.Column<string>(type: "TEXT", nullable: true),
                    Content = table.Column<string>(type: "TEXT", nullable: true),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diary", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "DiaryRecord",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    Content = table.Column<string>(type: "TEXT", nullable: true),
                    DiaryRecordTypeID = table.Column<Guid>(type: "TEXT", nullable: true),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiaryRecord", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "FileData",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    FileName = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    Base64Data = table.Column<string>(type: "TEXT", nullable: true),
                    GuidName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileData", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ManagementIP",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    IPAddress = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Remark = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ManagementIPTypeID = table.Column<Guid>(type: "TEXT", nullable: true),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManagementIP", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "QuestionLibrary",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    QuestionLibraryName = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionLibrary", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Resource",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    ResourceName = table.Column<string>(type: "TEXT", nullable: false),
                    ParentID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Path = table.Column<string>(type: "TEXT", nullable: false),
                    Level = table.Column<long>(type: "INTEGER", nullable: false),
                    Icon = table.Column<string>(type: "TEXT", nullable: false),
                    Sort = table.Column<int>(type: "INTEGER", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resource", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Resource_Resource_ParentID",
                        column: x => x.ParentID,
                        principalTable: "Resource",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Role",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoleName = table.Column<string>(type: "TEXT", nullable: false),
                    RoleDescribe = table.Column<string>(type: "TEXT", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Role", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TestTable",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    IntTest = table.Column<int>(type: "INTEGER", nullable: false),
                    StringTest = table.Column<string>(type: "TEXT", nullable: true),
                    DateTimeTest = table.Column<DateTime>(type: "TEXT", nullable: true),
                    BoolTest = table.Column<bool>(type: "INTEGER", nullable: false),
                    NullTest = table.Column<string>(type: "TEXT", nullable: true),
                    EmptyTest = table.Column<string>(type: "TEXT", nullable: true),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestTable", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    NickName = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Account = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    GitHub = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Sex = table.Column<string>(type: "TEXT", maxLength: 6, nullable: true),
                    Age = table.Column<int>(type: "INTEGER", nullable: false),
                    Hobby = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Address = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    UserAvatar = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    LastLoginDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsVerified = table.Column<bool>(type: "INTEGER", nullable: false),
                    AvatarUrl = table.Column<string>(type: "TEXT", nullable: true),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "UserRelationship",
                columns: table => new
                {
                    UserID = table.Column<Guid>(type: "TEXT", nullable: false),
                    ObjectID = table.Column<Guid>(type: "TEXT", nullable: false),
                    Relationship = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRelationship", x => new { x.UserID, x.ObjectID });
                });

            migrationBuilder.CreateTable(
                name: "ExamQuestion",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    ExamQuestionName = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    ExamQuestionType = table.Column<string>(type: "TEXT", nullable: false),
                    QuestionLibraryID = table.Column<Guid>(type: "TEXT", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamQuestion", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ExamQuestion_QuestionLibrary_QuestionLibraryID",
                        column: x => x.QuestionLibraryID,
                        principalTable: "QuestionLibrary",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleAccessControl",
                columns: table => new
                {
                    AccessControlID = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoleID = table.Column<Guid>(type: "TEXT", nullable: false),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleAccessControl", x => new { x.RoleID, x.AccessControlID });
                    table.ForeignKey(
                        name: "FK_RoleAccessControl_AccessControl_AccessControlID",
                        column: x => x.AccessControlID,
                        principalTable: "AccessControl",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleAccessControl_Role_RoleID",
                        column: x => x.RoleID,
                        principalTable: "Role",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleResource",
                columns: table => new
                {
                    RoleID = table.Column<Guid>(type: "TEXT", nullable: false),
                    ResourceID = table.Column<Guid>(type: "TEXT", nullable: false),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleResource", x => new { x.RoleID, x.ResourceID });
                    table.ForeignKey(
                        name: "FK_RoleResource_Resource_ResourceID",
                        column: x => x.ResourceID,
                        principalTable: "Resource",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleResource_Role_RoleID",
                        column: x => x.RoleID,
                        principalTable: "Role",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Article",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    Tilte = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    CoverImg = table.Column<string>(type: "TEXT", nullable: true),
                    Heat = table.Column<long>(type: "INTEGER", nullable: false),
                    Like = table.Column<bool>(type: "INTEGER", nullable: false),
                    Trample = table.Column<bool>(type: "INTEGER", nullable: false),
                    Content = table.Column<string>(type: "TEXT", nullable: true),
                    UserID = table.Column<Guid>(type: "TEXT", nullable: false),
                    ArticleTypeID = table.Column<Guid>(type: "TEXT", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Article", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Article_DataDictionary_ArticleTypeID",
                        column: x => x.ArticleTypeID,
                        principalTable: "DataDictionary",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Article_User_UserID",
                        column: x => x.UserID,
                        principalTable: "User",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Chat",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    ChatContent = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    FileURL = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    UserID = table.Column<Guid>(type: "TEXT", nullable: false),
                    ObjectID = table.Column<Guid>(type: "TEXT", nullable: false),
                    ContentType = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsReceived = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsRead = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chat", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Chat_User_ObjectID",
                        column: x => x.ObjectID,
                        principalTable: "User",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Chat_User_UserID",
                        column: x => x.UserID,
                        principalTable: "User",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChatRoomMessages",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    FileURL = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    Content = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    SendUserID = table.Column<Guid>(type: "TEXT", nullable: false),
                    ChatRoomID = table.Column<Guid>(type: "TEXT", nullable: false),
                    ContentType = table.Column<int>(type: "INTEGER", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatRoomMessages", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ChatRoomMessages_ChatRoom_ChatRoomID",
                        column: x => x.ChatRoomID,
                        principalTable: "ChatRoom",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChatRoomMessages_User_SendUserID",
                        column: x => x.SendUserID,
                        principalTable: "User",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChatRoomUsers",
                columns: table => new
                {
                    ChatRoomId = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    JoinedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Nickname = table.Column<string>(type: "TEXT", nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Identity = table.Column<int>(type: "INTEGER", nullable: false),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatRoomUsers", x => new { x.ChatRoomId, x.UserId });
                    table.ForeignKey(
                        name: "FK_ChatRoomUsers_ChatRoom_ChatRoomId",
                        column: x => x.ChatRoomId,
                        principalTable: "ChatRoom",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChatRoomUsers_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PassWord",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    NewPassWord = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    UserID = table.Column<Guid>(type: "TEXT", nullable: true),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PassWord", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PassWord_User_UserID",
                        column: x => x.UserID,
                        principalTable: "User",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoleId = table.Column<Guid>(type: "TEXT", nullable: false),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.RoleId, x.UserId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserRoles_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Answer",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    AnswerDetails = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    IsOk = table.Column<bool>(type: "INTEGER", nullable: false),
                    ExamQuestionID = table.Column<Guid>(type: "TEXT", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Answer", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Answer_ExamQuestion_ExamQuestionID",
                        column: x => x.ExamQuestionID,
                        principalTable: "ExamQuestion",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Comment",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    CommentContent = table.Column<string>(type: "TEXT", nullable: true),
                    UserID = table.Column<Guid>(type: "TEXT", nullable: false),
                    Level = table.Column<int>(type: "INTEGER", nullable: false),
                    Article = table.Column<Guid>(type: "TEXT", nullable: true),
                    ParentCommentID = table.Column<Guid>(type: "TEXT", nullable: true),
                    IsAnonymity = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comment", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Comment_Article_Article",
                        column: x => x.Article,
                        principalTable: "Article",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Comment_Comment_ParentCommentID",
                        column: x => x.ParentCommentID,
                        principalTable: "Comment",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Comment_User_UserID",
                        column: x => x.UserID,
                        principalTable: "User",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChatRoomMessageUsers",
                columns: table => new
                {
                    ChatRoomMessageID = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserID = table.Column<Guid>(type: "TEXT", nullable: false),
                    Relationship = table.Column<int>(type: "INTEGER", nullable: false),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatRoomMessageUsers", x => new { x.ChatRoomMessageID, x.UserID });
                    table.ForeignKey(
                        name: "FK_ChatRoomMessageUsers_ChatRoomMessages_ChatRoomMessageID",
                        column: x => x.ChatRoomMessageID,
                        principalTable: "ChatRoomMessages",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChatRoomMessageUsers_User_UserID",
                        column: x => x.UserID,
                        principalTable: "User",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "DataDictionary",
                columns: new[] { "ID", "CreateTime", "Creator", "CreatorID", "IsDeleted", "LastModified", "LastModifiedID", "ParentID", "Sort", "UpdateTime", "Value" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000117"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null, 0, null, "日志类型" },
                    { new Guid("00000000-0000-0000-0000-000000000118"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null, 0, null, "IP类型" },
                    { new Guid("00000000-0000-0000-0000-000000000120"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null, 0, null, "聊天室类型" },
                    { new Guid("00000000-0000-0000-0000-000000000121"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null, 0, null, "文章类型" }
                });

            migrationBuilder.InsertData(
                table: "ManagementIP",
                columns: new[] { "ID", "CreateTime", "Creator", "CreatorID", "IPAddress", "IsDeleted", "LastModified", "LastModifiedID", "ManagementIPTypeID", "Remark", "UpdateTime" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000400"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "127.0.0.1", false, null, null, new Guid("00000000-0000-0000-0000-000000000119"), "本机测试", null },
                    { new Guid("00000000-0000-0000-0000-000000000401"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "::1", false, null, null, new Guid("00000000-0000-0000-0000-000000000119"), "本机测试", null }
                });

            migrationBuilder.InsertData(
                table: "Resource",
                columns: new[] { "ID", "CreateTime", "Creator", "CreatorID", "Icon", "IsDeleted", "LastModified", "LastModifiedID", "Level", "ParentID", "Path", "ResourceName", "Sort", "UpdateTime" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000105"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "user", false, null, null, 0L, null, "", "个人管理", 0, null },
                    { new Guid("00000000-0000-0000-0000-000000000106"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "tool", false, null, null, 0L, null, "", "系统管理", 1, null },
                    { new Guid("00000000-0000-0000-0000-000000000112"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "video-camera", false, null, null, 0L, null, "", "珍藏", 2, null },
                    { new Guid("00000000-0000-0000-0000-000000000123"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "video-camera", false, null, null, 0L, null, "", "实时技术", 3, null }
                });

            migrationBuilder.InsertData(
                table: "Role",
                columns: new[] { "ID", "CreateTime", "Creator", "CreatorID", "IsDeleted", "LastModified", "LastModifiedID", "RoleDescribe", "RoleName", "UpdateTime" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, "最高权力，为所欲为", "主角", null },
                    { new Guid("00000000-0000-0000-0000-000000000103"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, "拥有一般的权限", "将臣", null },
                    { new Guid("00000000-0000-0000-0000-000000000104"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, "小白鼠", "平民", null }
                });

            migrationBuilder.InsertData(
                table: "TestTable",
                columns: new[] { "ID", "BoolTest", "CreateTime", "Creator", "CreatorID", "DateTimeTest", "EmptyTest", "IntTest", "IsDeleted", "LastModified", "LastModifiedID", "NullTest", "StringTest", "UpdateTime" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000300"), true, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, false, null, null, null, "帅哥1", null },
                    { new Guid("00000000-0000-0000-0000-000000000301"), false, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, false, null, null, null, "帅哥2", null },
                    { new Guid("00000000-0000-0000-0000-000000000302"), false, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 3, false, null, null, null, "帅哥3", null },
                    { new Guid("00000000-0000-0000-0000-000000000303"), true, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 4, false, null, null, null, "帅哥4", null },
                    { new Guid("00000000-0000-0000-0000-000000000304"), true, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 5, false, null, null, null, "帅哥5", null }
                });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "ID", "Account", "Address", "Age", "AvatarUrl", "CreateTime", "Creator", "CreatorID", "Email", "GitHub", "Hobby", "IsDeleted", "IsVerified", "LastLoginDate", "LastModified", "LastModifiedID", "Name", "NickName", "Phone", "Sex", "UpdateTime", "UserAvatar" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000010"), "guest", null, 0, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, null, null, null, false, true, null, null, null, "匿名访客", "匿名访客", null, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000100"), "1314520", null, 18, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "FuGuangzhi1@Outlook.com", "https://github.com/FuGuangzhi1", null, false, false, null, null, null, "小fu同学", "付少", null, "男", null, null }
                });

            migrationBuilder.InsertData(
                table: "DataDictionary",
                columns: new[] { "ID", "CreateTime", "Creator", "CreatorID", "IsDeleted", "LastModified", "LastModifiedID", "ParentID", "Sort", "UpdateTime", "Value" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000119"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, new Guid("00000000-0000-0000-0000-000000000118"), 0, null, "白名单" },
                    { new Guid("00000000-0000-0000-0000-000000000126"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, new Guid("00000000-0000-0000-0000-000000000117"), 0, null, "成功" },
                    { new Guid("00000000-0000-0000-0000-000000000127"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, new Guid("00000000-0000-0000-0000-000000000117"), 0, null, "错误" },
                    { new Guid("00000000-0000-0000-0000-000000000128"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, new Guid("00000000-0000-0000-0000-000000000117"), 0, null, "警告" },
                    { new Guid("00000000-0000-0000-0000-000000000129"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, new Guid("00000000-0000-0000-0000-000000000117"), 0, null, "提示" },
                    { new Guid("00000000-0000-0000-0000-000000000130"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, new Guid("00000000-0000-0000-0000-000000000118"), 0, null, "黑名单" }
                });

            migrationBuilder.InsertData(
                table: "PassWord",
                columns: new[] { "ID", "CreateTime", "Creator", "CreatorID", "IsDeleted", "LastModified", "LastModifiedID", "NewPassWord", "UpdateTime", "UserID" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000101"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, "PBKDF2-SHA256$210000$YmxvZy1mdS1kZWZhdWx0LXNhbHQ=$gontZcxSyGPlTvVwmkVHrRSF5lvB9Z0dxd9yS8tdayQ=", null, new Guid("00000000-0000-0000-0000-000000000100") });

            migrationBuilder.InsertData(
                table: "Resource",
                columns: new[] { "ID", "CreateTime", "Creator", "CreatorID", "Icon", "IsDeleted", "LastModified", "LastModifiedID", "Level", "ParentID", "Path", "ResourceName", "Sort", "UpdateTime" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000107"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "bars", false, null, null, 1L, new Guid("00000000-0000-0000-0000-000000000105"), "personalInfo", "个人信息", 0, null },
                    { new Guid("00000000-0000-0000-0000-000000000108"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "bars", false, null, null, 1L, new Guid("00000000-0000-0000-0000-000000000105"), "diary", "日记", 2, null },
                    { new Guid("00000000-0000-0000-0000-000000000109"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "bars", false, null, null, 1L, new Guid("00000000-0000-0000-0000-000000000106"), "userManage", "用户管理", 0, null },
                    { new Guid("00000000-0000-0000-0000-000000000110"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "bars", false, null, null, 1L, new Guid("00000000-0000-0000-0000-000000000106"), "role", "角色管理", 1, null },
                    { new Guid("00000000-0000-0000-0000-000000000111"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "bars", false, null, null, 1L, new Guid("00000000-0000-0000-0000-000000000106"), "permissions", "权限管理", 2, null },
                    { new Guid("00000000-0000-0000-0000-000000000113"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "car", false, null, null, 1L, new Guid("00000000-0000-0000-0000-000000000112"), "video", "视频", 0, null },
                    { new Guid("00000000-0000-0000-0000-000000000114"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "bars", false, null, null, 1L, new Guid("00000000-0000-0000-0000-000000000106"), "dictionaryData", "字典表", 4, null },
                    { new Guid("00000000-0000-0000-0000-000000000115"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "bars", false, null, null, 1L, new Guid("00000000-0000-0000-0000-000000000106"), "log", "系统日志", 3, null },
                    { new Guid("00000000-0000-0000-0000-000000000116"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "bars", false, null, null, 1L, new Guid("00000000-0000-0000-0000-000000000106"), "test", "测试", 5, null },
                    { new Guid("00000000-0000-0000-0000-000000000122"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "car", false, null, null, 1L, new Guid("00000000-0000-0000-0000-000000000112"), "picture", "图片", 1, null },
                    { new Guid("00000000-0000-0000-0000-000000000124"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "video-camera", false, null, null, 1L, new Guid("00000000-0000-0000-0000-000000000123"), "chatRoom", "聊天室", 0, null },
                    { new Guid("00000000-0000-0000-0000-000000000125"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, "video-camera", false, null, null, 1L, new Guid("00000000-0000-0000-0000-000000000123"), "friendChat", "好友聊天", 0, null }
                });

            migrationBuilder.InsertData(
                table: "RoleResource",
                columns: new[] { "ResourceID", "RoleID", "CreateTime", "Creator", "CreatorID", "IsDeleted", "LastModified", "LastModifiedID", "UpdateTime" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000105"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000106"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000112"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000120"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000121"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000123"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000105"), new Guid("00000000-0000-0000-0000-000000000103"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000106"), new Guid("00000000-0000-0000-0000-000000000103"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000105"), new Guid("00000000-0000-0000-0000-000000000104"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000106"), new Guid("00000000-0000-0000-0000-000000000104"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "RoleId", "UserId", "CreateTime", "Creator", "CreatorID", "IsDeleted", "LastModified", "LastModifiedID", "UpdateTime" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000102"), new Guid("00000000-0000-0000-0000-000000000100"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, null, null, null });

            migrationBuilder.InsertData(
                table: "RoleResource",
                columns: new[] { "ResourceID", "RoleID", "CreateTime", "Creator", "CreatorID", "IsDeleted", "LastModified", "LastModifiedID", "UpdateTime" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000107"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000108"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000109"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000110"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000111"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000113"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000114"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000115"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000116"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000122"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000124"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000125"), new Guid("00000000-0000-0000-0000-000000000102"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000107"), new Guid("00000000-0000-0000-0000-000000000103"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000108"), new Guid("00000000-0000-0000-0000-000000000103"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000109"), new Guid("00000000-0000-0000-0000-000000000103"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000107"), new Guid("00000000-0000-0000-0000-000000000104"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null },
                    { new Guid("00000000-0000-0000-0000-000000000108"), new Guid("00000000-0000-0000-0000-000000000104"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, false, null, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Answer_ExamQuestionID",
                table: "Answer",
                column: "ExamQuestionID");

            migrationBuilder.CreateIndex(
                name: "IX_Article_ArticleTypeID",
                table: "Article",
                column: "ArticleTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_Article_IsDeleted_CreateTime",
                table: "Article",
                columns: new[] { "IsDeleted", "CreateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Article_UserID",
                table: "Article",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Chat_ObjectID",
                table: "Chat",
                column: "ObjectID");

            migrationBuilder.CreateIndex(
                name: "IX_Chat_UserID_ObjectID_CreateTime",
                table: "Chat",
                columns: new[] { "UserID", "ObjectID", "CreateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_ChatRoomMessages_ChatRoomID_CreateTime",
                table: "ChatRoomMessages",
                columns: new[] { "ChatRoomID", "CreateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_ChatRoomMessages_SendUserID",
                table: "ChatRoomMessages",
                column: "SendUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ChatRoomMessageUsers_UserID",
                table: "ChatRoomMessageUsers",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_ChatRoomUsers_UserId",
                table: "ChatRoomUsers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Article_CreateTime",
                table: "Comment",
                columns: new[] { "Article", "CreateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Comment_ParentCommentID",
                table: "Comment",
                column: "ParentCommentID");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_UserID",
                table: "Comment",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_DataDictionary_ParentID",
                table: "DataDictionary",
                column: "ParentID");

            migrationBuilder.CreateIndex(
                name: "IX_DataDictionary_Value",
                table: "DataDictionary",
                column: "Value");

            migrationBuilder.CreateIndex(
                name: "IX_Diary_IsDeleted_CreateTime",
                table: "Diary",
                columns: new[] { "IsDeleted", "CreateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_ExamQuestion_QuestionLibraryID",
                table: "ExamQuestion",
                column: "QuestionLibraryID");

            migrationBuilder.CreateIndex(
                name: "IX_PassWord_UserID",
                table: "PassWord",
                column: "UserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Resource_ParentID_Sort",
                table: "Resource",
                columns: new[] { "ParentID", "Sort" });

            migrationBuilder.CreateIndex(
                name: "IX_RoleAccessControl_AccessControlID",
                table: "RoleAccessControl",
                column: "AccessControlID");

            migrationBuilder.CreateIndex(
                name: "IX_RoleResource_ResourceID",
                table: "RoleResource",
                column: "ResourceID");

            migrationBuilder.CreateIndex(
                name: "IX_RoleResource_RoleID",
                table: "RoleResource",
                column: "RoleID");

            migrationBuilder.CreateIndex(
                name: "IX_User_Account",
                table: "User",
                column: "Account");

            migrationBuilder.CreateIndex(
                name: "IX_User_Email",
                table: "User",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UserId",
                table: "UserRoles",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Answer");

            migrationBuilder.DropTable(
                name: "Chat");

            migrationBuilder.DropTable(
                name: "ChatRoomMessageUsers");

            migrationBuilder.DropTable(
                name: "ChatRoomUsers");

            migrationBuilder.DropTable(
                name: "Comment");

            migrationBuilder.DropTable(
                name: "Diary");

            migrationBuilder.DropTable(
                name: "DiaryRecord");

            migrationBuilder.DropTable(
                name: "FileData");

            migrationBuilder.DropTable(
                name: "ManagementIP");

            migrationBuilder.DropTable(
                name: "PassWord");

            migrationBuilder.DropTable(
                name: "RoleAccessControl");

            migrationBuilder.DropTable(
                name: "RoleResource");

            migrationBuilder.DropTable(
                name: "TestTable");

            migrationBuilder.DropTable(
                name: "UserRelationship");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "ExamQuestion");

            migrationBuilder.DropTable(
                name: "ChatRoomMessages");

            migrationBuilder.DropTable(
                name: "Article");

            migrationBuilder.DropTable(
                name: "AccessControl");

            migrationBuilder.DropTable(
                name: "Resource");

            migrationBuilder.DropTable(
                name: "Role");

            migrationBuilder.DropTable(
                name: "QuestionLibrary");

            migrationBuilder.DropTable(
                name: "ChatRoom");

            migrationBuilder.DropTable(
                name: "DataDictionary");

            migrationBuilder.DropTable(
                name: "User");
        }
    }
}
