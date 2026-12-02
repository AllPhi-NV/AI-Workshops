using AllPhi.ProjectManager.Domain.Entities;
using AllPhi.ProjectManager.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.Infrastructure.Persistence;

/// <summary>
/// Provides seed data for the application database.
/// </summary>
public static class SeedData
{
    /// <summary>
    /// Seeds the database with initial projects, tasks, and comments.
    /// </summary>
    /// <param name="modelBuilder">The model builder used to configure entity seed data.</param>
    public static void Seed(ModelBuilder modelBuilder)
    {
        // Fixed timestamps for deterministic migrations
        var sixMonthsAgo = new DateTimeOffset(2025, 11, 26, 10, 0, 0, TimeSpan.Zero);
        var twelveMonthsAgo = new DateTimeOffset(2025, 5, 26, 10, 0, 0, TimeSpan.Zero);
        var baseTimestamp = new DateTimeOffset(2026, 5, 1, 10, 0, 0, TimeSpan.Zero);

        // Project IDs
        var project1Id = new Guid("11111111-1111-1111-1111-111111111111");
        var project2Id = new Guid("22222222-2222-2222-2222-222222222222");
        var project3Id = new Guid("33333333-3333-3333-3333-333333333333");

        // Seed Projects
        modelBuilder.Entity<Project>().HasData(
            new
            {
                Id = project1Id,
                Name = "Customer Portal Redesign",
                Description = "Modernize the customer-facing portal with improved UX and mobile responsiveness.",
                Status = ProjectStatus.Active,
                StartDate = (DateTimeOffset?)sixMonthsAgo,
                CreatedAt = sixMonthsAgo,
                UpdatedAt = sixMonthsAgo,
                IsDeleted = false
            },
            new
            {
                Id = project2Id,
                Name = "Internal HR System",
                Description = "Build a new HR management system for employee onboarding and performance reviews.",
                Status = ProjectStatus.Draft,
                StartDate = (DateTimeOffset?)null,
                CreatedAt = baseTimestamp,
                UpdatedAt = baseTimestamp,
                IsDeleted = false
            },
            new
            {
                Id = project3Id,
                Name = "Payment Gateway Integration",
                Description = "Integrate Stripe and PayPal payment gateways into the e-commerce platform.",
                Status = ProjectStatus.Completed,
                StartDate = (DateTimeOffset?)twelveMonthsAgo,
                CreatedAt = twelveMonthsAgo,
                UpdatedAt = twelveMonthsAgo.AddMonths(6),
                IsDeleted = false
            }
        );

        // Task IDs for Project 1 (Active)
        var task1Id = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var task2Id = new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        var task3Id = new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc");
        var task4Id = new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd");

        // Task IDs for Project 2 (Draft)
        var task5Id = new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");
        var task6Id = new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff");
        var task7Id = new Guid("10101010-1010-1010-1010-101010101010");

        // Task IDs for Project 3 (Completed)
        var task8Id = new Guid("20202020-2020-2020-2020-202020202020");
        var task9Id = new Guid("30303030-3030-3030-3030-303030303030");
        var task10Id = new Guid("40404040-4040-4040-4040-404040404040");

        // Seed TaskItems for Project 1 (Active)
        modelBuilder.Entity<TaskItem>().HasData(
            new
            {
                Id = task1Id,
                ProjectId = project1Id,
                Title = "Design new navigation menu",
                Description = "Create wireframes and mockups for the new navigation structure.",
                Status = TaskItemStatus.Done,
                Priority = Priority.High,
                AssignedTo = "Lena De Smedt",
                DueDate = (DateTimeOffset?)sixMonthsAgo.AddDays(14),
                CompletedAt = (DateTimeOffset?)sixMonthsAgo.AddDays(12),
                CompletionNote = "Designs approved by stakeholders. Moving to implementation.",
                CreatedAt = sixMonthsAgo,
                UpdatedAt = sixMonthsAgo.AddDays(12),
                IsDeleted = false,
                IsArchived = false,
                ArchivedAt = (DateTimeOffset?)null
            },
            new
            {
                Id = task2Id,
                ProjectId = project1Id,
                Title = "Implement responsive layout",
                Description = "Update CSS grid and flexbox for mobile and tablet breakpoints.",
                Status = TaskItemStatus.InProgress,
                Priority = Priority.Critical,
                AssignedTo = "Joris Claes",
                DueDate = (DateTimeOffset?)new DateTimeOffset(2026, 6, 15, 10, 0, 0, TimeSpan.Zero),
                CompletedAt = (DateTimeOffset?)null,
                CompletionNote = (string?)null,
                CreatedAt = sixMonthsAgo.AddDays(15),
                UpdatedAt = baseTimestamp,
                IsDeleted = false,
                IsArchived = false,
                ArchivedAt = (DateTimeOffset?)null
            },
            new
            {
                Id = task3Id,
                ProjectId = project1Id,
                Title = "Add accessibility features",
                Description = "Ensure WCAG 2.1 AA compliance for screen readers and keyboard navigation.",
                Status = TaskItemStatus.Todo,
                Priority = Priority.Medium,
                AssignedTo = "Lena De Smedt",
                DueDate = (DateTimeOffset?)new DateTimeOffset(2026, 7, 1, 10, 0, 0, TimeSpan.Zero),
                CompletedAt = (DateTimeOffset?)null,
                CompletionNote = (string?)null,
                CreatedAt = sixMonthsAgo.AddDays(20),
                UpdatedAt = sixMonthsAgo.AddDays(20),
                IsDeleted = false,
                IsArchived = false,
                ArchivedAt = (DateTimeOffset?)null
            },
            new
            {
                Id = task4Id,
                ProjectId = project1Id,
                Title = "Performance optimization",
                Description = "Reduce page load time by optimizing images and lazy loading components.",
                Status = TaskItemStatus.Todo,
                Priority = Priority.Low,
                AssignedTo = (string?)null,
                DueDate = (DateTimeOffset?)new DateTimeOffset(2026, 8, 1, 10, 0, 0, TimeSpan.Zero),
                CompletedAt = (DateTimeOffset?)null,
                CompletionNote = (string?)null,
                CreatedAt = baseTimestamp,
                UpdatedAt = baseTimestamp,
                IsDeleted = false,
                IsArchived = false,
                ArchivedAt = (DateTimeOffset?)null
            }
        );

        // Seed TaskItems for Project 2 (Draft)
        modelBuilder.Entity<TaskItem>().HasData(
            new
            {
                Id = task5Id,
                ProjectId = project2Id,
                Title = "Define employee data model",
                Description = "Create database schema for employee profiles, roles, and permissions.",
                Status = TaskItemStatus.Todo,
                Priority = Priority.High,
                AssignedTo = "Joris Claes",
                DueDate = (DateTimeOffset?)new DateTimeOffset(2026, 6, 10, 10, 0, 0, TimeSpan.Zero),
                CompletedAt = (DateTimeOffset?)null,
                CompletionNote = (string?)null,
                CreatedAt = baseTimestamp,
                UpdatedAt = baseTimestamp,
                IsDeleted = false,
                IsArchived = false,
                ArchivedAt = (DateTimeOffset?)null
            },
            new
            {
                Id = task6Id,
                ProjectId = project2Id,
                Title = "Build onboarding workflow",
                Description = "Implement multi-step form for new employee registration and document upload.",
                Status = TaskItemStatus.InProgress,
                Priority = Priority.Medium,
                AssignedTo = "Lena De Smedt",
                DueDate = (DateTimeOffset?)new DateTimeOffset(2026, 6, 20, 10, 0, 0, TimeSpan.Zero),
                CompletedAt = (DateTimeOffset?)null,
                CompletionNote = (string?)null,
                CreatedAt = baseTimestamp.AddDays(2),
                UpdatedAt = baseTimestamp.AddDays(10),
                IsDeleted = false,
                IsArchived = false,
                ArchivedAt = (DateTimeOffset?)null
            },
            new
            {
                Id = task7Id,
                ProjectId = project2Id,
                Title = "Integrate with payroll system",
                Description = "Connect HR system to existing payroll API for salary data sync.",
                Status = TaskItemStatus.Todo,
                Priority = Priority.Low,
                AssignedTo = (string?)null,
                DueDate = (DateTimeOffset?)new DateTimeOffset(2026, 7, 15, 10, 0, 0, TimeSpan.Zero),
                CompletedAt = (DateTimeOffset?)null,
                CompletionNote = (string?)null,
                CreatedAt = baseTimestamp.AddDays(5),
                UpdatedAt = baseTimestamp.AddDays(5),
                IsDeleted = false,
                IsArchived = false,
                ArchivedAt = (DateTimeOffset?)null
            }
        );

        // Seed TaskItems for Project 3 (Completed)
        modelBuilder.Entity<TaskItem>().HasData(
            new
            {
                Id = task8Id,
                ProjectId = project3Id,
                Title = "Set up Stripe integration",
                Description = "Configure Stripe API keys and implement payment intent flow.",
                Status = TaskItemStatus.Done,
                Priority = Priority.Critical,
                AssignedTo = "Joris Claes",
                DueDate = (DateTimeOffset?)twelveMonthsAgo.AddDays(30),
                CompletedAt = (DateTimeOffset?)twelveMonthsAgo.AddDays(28),
                CompletionNote = "Tested with sandbox environment. Ready for production.",
                CreatedAt = twelveMonthsAgo,
                UpdatedAt = twelveMonthsAgo.AddDays(28),
                IsDeleted = false,
                IsArchived = false,
                ArchivedAt = (DateTimeOffset?)null
            },
            new
            {
                Id = task9Id,
                ProjectId = project3Id,
                Title = "Implement PayPal checkout",
                Description = "Add PayPal SDK and create checkout button with order capture.",
                Status = TaskItemStatus.Done,
                Priority = Priority.High,
                AssignedTo = "Lena De Smedt",
                DueDate = (DateTimeOffset?)twelveMonthsAgo.AddDays(45),
                CompletedAt = (DateTimeOffset?)twelveMonthsAgo.AddDays(42),
                CompletionNote = "All payment flows tested successfully.",
                CreatedAt = twelveMonthsAgo.AddDays(10),
                UpdatedAt = twelveMonthsAgo.AddDays(42),
                IsDeleted = false,
                IsArchived = false,
                ArchivedAt = (DateTimeOffset?)null
            },
            new
            {
                Id = task10Id,
                ProjectId = project3Id,
                Title = "Add payment failure handling",
                Description = "Implement retry logic and user notifications for failed transactions.",
                Status = TaskItemStatus.Done,
                Priority = Priority.Medium,
                AssignedTo = "Joris Claes",
                DueDate = (DateTimeOffset?)twelveMonthsAgo.AddDays(60),
                CompletedAt = (DateTimeOffset?)twelveMonthsAgo.AddDays(55),
                CompletionNote = "Error handling complete. Monitoring in place.",
                CreatedAt = twelveMonthsAgo.AddDays(20),
                UpdatedAt = twelveMonthsAgo.AddDays(55),
                IsDeleted = false,
                IsArchived = false,
                ArchivedAt = (DateTimeOffset?)null
            }
        );

        // Comment IDs
        var comment1Id = new Guid("c0000001-0000-0000-0000-000000000001");
        var comment2Id = new Guid("c0000002-0000-0000-0000-000000000002");
        var comment3Id = new Guid("c0000003-0000-0000-0000-000000000003");
        var comment4Id = new Guid("c0000004-0000-0000-0000-000000000004");
        var comment5Id = new Guid("c0000005-0000-0000-0000-000000000005");
        var comment6Id = new Guid("c0000006-0000-0000-0000-000000000006");

        // Seed Comments (on tasks in Project 1)
        modelBuilder.Entity<Comment>().HasData(
            new
            {
                Id = comment1Id,
                TaskItemId = task1Id,
                Author = "Lena De Smedt",
                Content = "I reviewed the wireframes — the nav bar needs to be sticky on scroll. See Figma comment #12.",
                CreatedAt = sixMonthsAgo.AddDays(8)
            },
            new
            {
                Id = comment2Id,
                TaskItemId = task1Id,
                Author = "Joris Claes",
                Content = "Agreed. I'll update the mockups to reflect that change.",
                CreatedAt = sixMonthsAgo.AddDays(9)
            },
            new
            {
                Id = comment3Id,
                TaskItemId = task2Id,
                Author = "Lena De Smedt",
                Content = "The tablet breakpoint looks off on iPad Pro. Can you double-check the media query?",
                CreatedAt = baseTimestamp.AddDays(-5)
            },
            new
            {
                Id = comment4Id,
                TaskItemId = task2Id,
                Author = "Joris Claes",
                Content = "Fixed. It was using min-width instead of max-width. Pushed to dev.",
                CreatedAt = baseTimestamp.AddDays(-4)
            },
            new
            {
                Id = comment5Id,
                TaskItemId = task3Id,
                Author = "Joris Claes",
                Content = "Do we need to support IE11 for this? That might complicate the screen reader implementation.",
                CreatedAt = sixMonthsAgo.AddDays(22)
            },
            new
            {
                Id = comment6Id,
                TaskItemId = task3Id,
                Author = "Lena De Smedt",
                Content = "No, IE11 is officially deprecated. We're targeting modern browsers only.",
                CreatedAt = sixMonthsAgo.AddDays(23)
            }
        );
    }
}
