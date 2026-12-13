using backend.Models;

namespace backend.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Roles.Any())
        {
            return;
        }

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

        db.Posts.Add(new Post { Name = "Аналитик" });
        db.SaveChanges();
        db.Posts.Add(new Post { Name = "Разработчик" });
        db.SaveChanges();

        db.Users.Add(new User
        {
            Login = "ivanova",
            PasswordHash = "dev-hash",
            FullName = "Иванова Анна",
            RoleId = 1,
            DepartmentId = 1
        });
        db.SaveChanges();
        db.Users.Add(new User
        {
            Login = "petrova",
            PasswordHash = "dev-hash",
            FullName = "Петрова Мария",
            RoleId = 2,
            DepartmentId = 2
        });
        db.SaveChanges();
        db.Users.Add(new User
        {
            Login = "sidorov",
            PasswordHash = "dev-hash",
            FullName = "Сидоров Павел",
            RoleId = 3,
            DepartmentId = 2
        });
        db.SaveChanges();
        db.Users.Add(new User
        {
            Login = "kozlov",
            PasswordHash = "dev-hash",
            FullName = "Козлов Илья",
            RoleId = 4,
            DepartmentId = 1
        });
        db.SaveChanges();
        db.Users.Add(new User
        {
            Login = "orlov",
            PasswordHash = "dev-hash",
            FullName = "Орлов Сергей",
            RoleId = 3,
            DepartmentId = 2
        });
        db.SaveChanges();
    }
}
