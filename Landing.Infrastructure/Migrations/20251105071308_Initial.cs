using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Landing.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "landing");

            migrationBuilder.CreateTable(
                name: "Category",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(700)", maxLength: 700, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    MagazineType = table.Column<int>(type: "integer", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CeoSpeech",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CeoSpeech", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactRequests",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    LastName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    MobileNo = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "text", nullable: false),
                    IsCheck = table.Column<bool>(type: "boolean", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FaqType",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FaqType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobSection",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobSection", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Fullname = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    Mobile = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    Text = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: false),
                    Answer = table.Column<string>(type: "character varying(10000)", maxLength: 10000, nullable: true),
                    Rate = table.Column<decimal>(type: "numeric", nullable: false),
                    IsAccept = table.Column<bool>(type: "boolean", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SocialNetwork",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Url = table.Column<string>(type: "text", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocialNetwork", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    LastName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    MobileNo = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    Username = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "text", nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    RefreshToken = table.Column<string>(type: "text", nullable: true),
                    RefreshTokenExpiration = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UserRole = table.Column<int>(type: "integer", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Views",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IpAddress = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    UserAgent = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Views", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CeoImage",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ImageAddress = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    CeoSpeechId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CeoImage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CeoImage_CeoSpeech_CeoSpeechId",
                        column: x => x.CeoSpeechId,
                        principalSchema: "landing",
                        principalTable: "CeoSpeech",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Faq",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FaqTitle = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: false),
                    FaqAnswer = table.Column<string>(type: "character varying(20000)", maxLength: 20000, nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    FaqTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Faq", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Faq_FaqType_FaqTypeId",
                        column: x => x.FaqTypeId,
                        principalSchema: "landing",
                        principalTable: "FaqType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Faq_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "landing",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Guide",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    FileName = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guide", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Guide_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "landing",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Job",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: false),
                    Requirement = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    JobSectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Job", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Job_JobSection_JobSectionId",
                        column: x => x.JobSectionId,
                        principalSchema: "landing",
                        principalTable: "JobSection",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Job_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "landing",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Magazine",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(20480)", maxLength: 20480, nullable: false),
                    Text = table.Column<string>(type: "character varying(50000)", maxLength: 50000, nullable: false),
                    HtmlStyle = table.Column<string>(type: "character varying(50000)", maxLength: 50000, nullable: true),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Magazine", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Magazine_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "landing",
                        principalTable: "Category",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Magazine_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "landing",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Multimedia",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    VideoName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Thumbnail = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Multimedia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Multimedia_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "landing",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobRequest",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ApplicantFullName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ApplicantMobileNumber = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    ApplicantMail = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ApplicantDescription = table.Column<string>(type: "character varying(50000)", maxLength: 50000, nullable: false),
                    ApplicantResume = table.Column<string>(type: "text", nullable: false),
                    State = table.Column<int>(type: "integer", nullable: false),
                    JobId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobRequest_Job_JobId",
                        column: x => x.JobId,
                        principalSchema: "landing",
                        principalTable: "Job",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MagazineImage",
                schema: "landing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ImageAddress = table.Column<string>(type: "text", nullable: false),
                    MagazineId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MagazineImage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MagazineImage_Magazine_MagazineId",
                        column: x => x.MagazineId,
                        principalSchema: "landing",
                        principalTable: "Magazine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CeoImage_CeoSpeechId",
                schema: "landing",
                table: "CeoImage",
                column: "CeoSpeechId");

            migrationBuilder.CreateIndex(
                name: "IX_Faq_FaqTypeId",
                schema: "landing",
                table: "Faq",
                column: "FaqTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Faq_UserId",
                schema: "landing",
                table: "Faq",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Guide_UserId",
                schema: "landing",
                table: "Guide",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Job_JobSectionId",
                schema: "landing",
                table: "Job",
                column: "JobSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Job_UserId",
                schema: "landing",
                table: "Job",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_JobRequest_JobId",
                schema: "landing",
                table: "JobRequest",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_Magazine_CategoryId",
                schema: "landing",
                table: "Magazine",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Magazine_UserId",
                schema: "landing",
                table: "Magazine",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MagazineImage_MagazineId",
                schema: "landing",
                table: "MagazineImage",
                column: "MagazineId");

            migrationBuilder.CreateIndex(
                name: "IX_Multimedia_UserId",
                schema: "landing",
                table: "Multimedia",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CeoImage",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "ContactRequests",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "Faq",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "Guide",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "JobRequest",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "MagazineImage",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "Multimedia",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "Reviews",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "SocialNetwork",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "Views");

            migrationBuilder.DropTable(
                name: "CeoSpeech",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "FaqType",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "Job",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "Magazine",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "JobSection",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "Category",
                schema: "landing");

            migrationBuilder.DropTable(
                name: "User",
                schema: "landing");
        }
    }
}
