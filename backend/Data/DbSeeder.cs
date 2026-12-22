using backend.Models;
using Microsoft.AspNetCore.Identity;

namespace backend.Data;

public static class DbSeeder
{
    public const string TrainingPassword = "Passw0rd!";

    private static readonly string[] DefaultPostNames =
    [
        "Аналитик",
        "Разработчик",
        "Тестировщик",
        "DevOps-инженер",
        "Менеджер проекта"
    ];

    public static void Seed(AppDbContext db, IPasswordHasher<User> hasher)
    {
        EnsureStatuses(db);

        if (!db.Roles.Any())
        {
            db.Roles.Add(new Role { Code = "DepartmentHead", Name = "Руководитель подразделения" });
            db.SaveChanges();
            db.Roles.Add(new Role { Code = "HRHead", Name = "Руководитель HR-отдела" });
            db.SaveChanges();
            db.Roles.Add(new Role { Code = "HRSpecialist", Name = "HR-специалист" });
            db.SaveChanges();
            db.Roles.Add(new Role { Code = "TechSpecialist", Name = "Технический специалист" });
            db.SaveChanges();

            db.Departments.Add(new Department { Name = "Ланит-bpm" });
            db.SaveChanges();
            db.Departments.Add(new Department { Name = "Отдел HR" });
            db.SaveChanges();
        }

        EnsurePosts(db);

        EnsureUser(db, hasher, "ivanova", "Иванова Анна", 1, 1);
        EnsureUser(db, hasher, "petrova", "Петрова Мария", 2, 2);
        EnsureUser(db, hasher, "sidorov", "Сидоров Павел", 3, 2);
        EnsureUser(db, hasher, "kozlov", "Козлов Илья", 4, 1);
        EnsureUser(db, hasher, "orlov", "Орлов Сергей", 3, 2);
    }

    private static void EnsureStatuses(AppDbContext db)
    {
        EnsureStatus(db, "New", "Новый");
        EnsureStatus(db, "InProgress", "В работе");
        EnsureStatus(db, "Closed", "Закрыт");
        EnsureStatus(db, "Cancelled", "Отменен");
    }

    private static void EnsureStatus(AppDbContext db, string code, string name)
    {
        if (db.ApplicationStatuses.Any(status => status.Code == code))
        {
            return;
        }

        db.ApplicationStatuses.Add(new ApplicationStatus { Code = code, Name = name });
        db.SaveChanges();
    }

    private static void EnsurePosts(AppDbContext db)
    {
        foreach (var name in DefaultPostNames)
        {
            if (db.Posts.Any(post => post.Name == name))
            {
                continue;
            }

            db.Posts.Add(new Post { Name = name });
            db.SaveChanges();
        }
    }

    private static void EnsureUser(
        AppDbContext db,
        IPasswordHasher<User> hasher,
        string login,
        string fullName,
        int roleId,
        int departmentId)
    {
        var user = db.Users.FirstOrDefault(item => item.Login == login);
        if (user is null)
        {
            user = new User
            {
                Login = login,
                FullName = fullName,
                RoleId = roleId,
                DepartmentId = departmentId,
                PasswordHash = "pending"
            };
            user.PasswordHash = hasher.HashPassword(user, TrainingPassword);
            db.Users.Add(user);
            db.SaveChanges();
            return;
        }

        var needsHash = true;
        try
        {
            needsHash = hasher.VerifyHashedPassword(user, user.PasswordHash, TrainingPassword)
                == PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            needsHash = true;
        }

        if (needsHash)
        {
            user.PasswordHash = hasher.HashPassword(user, TrainingPassword);
            db.SaveChanges();
        }
    }
}
