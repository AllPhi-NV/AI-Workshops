using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AllPhi.ProjectManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    StartDate = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TaskItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ProjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false),
                    AssignedTo = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    DueDate = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    CompletionNote = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskItems_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    TaskItemId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Author = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Content = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_TaskItems_TaskItemId",
                        column: x => x.TaskItemId,
                        principalTable: "TaskItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "CreatedAt", "Description", "IsDeleted", "Name", "StartDate", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTimeOffset(new DateTime(2025, 11, 26, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Modernize the customer-facing portal with improved UX and mobile responsiveness.", false, "Customer Portal Redesign", new DateTimeOffset(new DateTime(2025, 11, 26, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, new DateTimeOffset(new DateTime(2025, 11, 26, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTimeOffset(new DateTime(2026, 5, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Build a new HR management system for employee onboarding and performance reviews.", false, "Internal HR System", null, 0, new DateTimeOffset(new DateTime(2026, 5, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTimeOffset(new DateTime(2025, 5, 26, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Integrate Stripe and PayPal payment gateways into the e-commerce platform.", false, "Payment Gateway Integration", new DateTimeOffset(new DateTime(2025, 5, 26, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2, new DateTimeOffset(new DateTime(2025, 11, 26, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "TaskItems",
                columns: new[] { "Id", "AssignedTo", "CompletedAt", "CompletionNote", "CreatedAt", "Description", "DueDate", "IsDeleted", "Priority", "ProjectId", "Status", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("10101010-1010-1010-1010-101010101010"), null, null, null, new DateTimeOffset(new DateTime(2026, 5, 6, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Connect HR system to existing payroll API for salary data sync.", new DateTimeOffset(new DateTime(2026, 7, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, 0, new Guid("22222222-2222-2222-2222-222222222222"), 0, "Integrate with payroll system", new DateTimeOffset(new DateTime(2026, 5, 6, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("20202020-2020-2020-2020-202020202020"), "Joris Claes", new DateTimeOffset(new DateTime(2025, 6, 23, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tested with sandbox environment. Ready for production.", new DateTimeOffset(new DateTime(2025, 5, 26, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Configure Stripe API keys and implement payment intent flow.", new DateTimeOffset(new DateTime(2025, 6, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, 3, new Guid("33333333-3333-3333-3333-333333333333"), 2, "Set up Stripe integration", new DateTimeOffset(new DateTime(2025, 6, 23, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30303030-3030-3030-3030-303030303030"), "Lena De Smedt", new DateTimeOffset(new DateTime(2025, 7, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "All payment flows tested successfully.", new DateTimeOffset(new DateTime(2025, 6, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Add PayPal SDK and create checkout button with order capture.", new DateTimeOffset(new DateTime(2025, 7, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, 2, new Guid("33333333-3333-3333-3333-333333333333"), 2, "Implement PayPal checkout", new DateTimeOffset(new DateTime(2025, 7, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("40404040-4040-4040-4040-404040404040"), "Joris Claes", new DateTimeOffset(new DateTime(2025, 7, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Error handling complete. Monitoring in place.", new DateTimeOffset(new DateTime(2025, 6, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Implement retry logic and user notifications for failed transactions.", new DateTimeOffset(new DateTime(2025, 7, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, 1, new Guid("33333333-3333-3333-3333-333333333333"), 2, "Add payment failure handling", new DateTimeOffset(new DateTime(2025, 7, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Lena De Smedt", new DateTimeOffset(new DateTime(2025, 12, 8, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Designs approved by stakeholders. Moving to implementation.", new DateTimeOffset(new DateTime(2025, 11, 26, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Create wireframes and mockups for the new navigation structure.", new DateTimeOffset(new DateTime(2025, 12, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, 2, new Guid("11111111-1111-1111-1111-111111111111"), 2, "Design new navigation menu", new DateTimeOffset(new DateTime(2025, 12, 8, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Joris Claes", null, null, new DateTimeOffset(new DateTime(2025, 12, 11, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Update CSS grid and flexbox for mobile and tablet breakpoints.", new DateTimeOffset(new DateTime(2026, 6, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, 3, new Guid("11111111-1111-1111-1111-111111111111"), 1, "Implement responsive layout", new DateTimeOffset(new DateTime(2026, 5, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), "Lena De Smedt", null, null, new DateTimeOffset(new DateTime(2025, 12, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ensure WCAG 2.1 AA compliance for screen readers and keyboard navigation.", new DateTimeOffset(new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, 1, new Guid("11111111-1111-1111-1111-111111111111"), 0, "Add accessibility features", new DateTimeOffset(new DateTime(2025, 12, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"), null, null, null, new DateTimeOffset(new DateTime(2026, 5, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Reduce page load time by optimizing images and lazy loading components.", new DateTimeOffset(new DateTime(2026, 8, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, 0, new Guid("11111111-1111-1111-1111-111111111111"), 0, "Performance optimization", new DateTimeOffset(new DateTime(2026, 5, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), "Joris Claes", null, null, new DateTimeOffset(new DateTime(2026, 5, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Create database schema for employee profiles, roles, and permissions.", new DateTimeOffset(new DateTime(2026, 6, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, 2, new Guid("22222222-2222-2222-2222-222222222222"), 0, "Define employee data model", new DateTimeOffset(new DateTime(2026, 5, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"), "Lena De Smedt", null, null, new DateTimeOffset(new DateTime(2026, 5, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Implement multi-step form for new employee registration and document upload.", new DateTimeOffset(new DateTime(2026, 6, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, 1, new Guid("22222222-2222-2222-2222-222222222222"), 1, "Build onboarding workflow", new DateTimeOffset(new DateTime(2026, 5, 11, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id", "Author", "Content", "CreatedAt", "TaskItemId" },
                values: new object[,]
                {
                    { new Guid("c0000001-0000-0000-0000-000000000001"), "Lena De Smedt", "I reviewed the wireframes — the nav bar needs to be sticky on scroll. See Figma comment #12.", new DateTimeOffset(new DateTime(2025, 12, 4, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("c0000002-0000-0000-0000-000000000002"), "Joris Claes", "Agreed. I'll update the mockups to reflect that change.", new DateTimeOffset(new DateTime(2025, 12, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("c0000003-0000-0000-0000-000000000003"), "Lena De Smedt", "The tablet breakpoint looks off on iPad Pro. Can you double-check the media query?", new DateTimeOffset(new DateTime(2026, 4, 26, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("c0000004-0000-0000-0000-000000000004"), "Joris Claes", "Fixed. It was using min-width instead of max-width. Pushed to dev.", new DateTimeOffset(new DateTime(2026, 4, 27, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("c0000005-0000-0000-0000-000000000005"), "Joris Claes", "Do we need to support IE11 for this? That might complicate the screen reader implementation.", new DateTimeOffset(new DateTime(2025, 12, 18, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("c0000006-0000-0000-0000-000000000006"), "Lena De Smedt", "No, IE11 is officially deprecated. We're targeting modern browsers only.", new DateTimeOffset(new DateTime(2025, 12, 19, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_TaskItemId",
                table: "Comments",
                column: "TaskItemId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskItems_ProjectId",
                table: "TaskItems",
                column: "ProjectId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "TaskItems");

            migrationBuilder.DropTable(
                name: "Projects");
        }
    }
}
