using APIprac.Models;
using System.Security.Cryptography;

namespace APIprac.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Employees.Any())
            {
                return;
            }

            // 1. Создаем роли
            var roles = new[]
            {
                new Role { Name = "Admin", Description = "System Administrator" },
                new Role { Name = "ProjectManager", Description = "Project Manager" },
                new Role { Name = "Developer", Description = "Software Developer" }
            };
            context.Roles.AddRange(roles);
            context.SaveChanges();

            var adminRole = context.Roles.First(r => r.Name == "Admin");
            var pmRole = context.Roles.First(r => r.Name == "ProjectManager");
            var devRole = context.Roles.First(r => r.Name == "Developer");

            // 2. Создаем сотрудников
            var employees = new[]
            {
                new Employee { FirstName = "Admin", LastName = "User", Email = "admin@company.com", Position = "System Administrator", RoleId = adminRole.Id },
                new Employee { FirstName = "Иван", LastName = "Петров", Email = "ivan.petrov@company.com", Position = "Project Manager", RoleId = pmRole.Id },
                new Employee { FirstName = "Мария", LastName = "Сидорова", Email = "maria.sidorova@company.com", Position = "Senior Developer", RoleId = devRole.Id },
                new Employee { FirstName = "Алексей", LastName = "Козлов", Email = "alexey.kozlov@company.com", Position = "Developer", RoleId = devRole.Id }
            };
            context.Employees.AddRange(employees);
            context.SaveChanges();

            // 3. Создаем логины для сотрудников
            var userLogins = new List<UserLogin>();
            foreach (var employee in employees)
            {
                var salt = GenerateSalt();
                userLogins.Add(new UserLogin
                {
                    Username = employee.Email.Split('@')[0],
                    PasswordHash = HashPassword("123456", salt),
                    Salt = salt,
                    EmployeeId = employee.Id
                });
            }
            context.UserLogins.AddRange(userLogins);
            context.SaveChanges();

            // 4. Создаем проекты
            var projects = new[]
            {
                new Project { Name = "Разработка веб-портала", Description = "Создание корпоративного портала", StartDate = DateTime.UtcNow.AddDays(-30), Deadline = DateTime.UtcNow.AddDays(60), Status = "Active" },
                new Project { Name = "Мобильное приложение", Description = "Разработка iOS/Android приложения", StartDate = DateTime.UtcNow.AddDays(-15), Deadline = DateTime.UtcNow.AddDays(90), Status = "Active" },
                new Project { Name = "API интеграция", Description = "Интеграция с внешними сервисами", StartDate = DateTime.UtcNow.AddDays(-7), Deadline = DateTime.UtcNow.AddDays(45), Status = "Planning" }
            };
            context.Projects.AddRange(projects);
            context.SaveChanges();

            // 5. Создаем задачи
            var tasks = new[]
            {
                new ProjectTask { Title = "Дизайн главной страницы", Description = "Создать макет главной страницы", Priority = "High", Status = "InProgress", ProjectId = 1, AssignedToId = 3, Deadline = DateTime.UtcNow.AddDays(15) },
                new ProjectTask { Title = "База данных", Description = "Спроектировать схему БД", Priority = "High", Status = "Completed", ProjectId = 1, AssignedToId = 4, Deadline = DateTime.UtcNow.AddDays(-5) },
                new ProjectTask { Title = "API аутентификации", Description = "Реализовать JWT аутентификацию", Priority = "Medium", Status = "InProgress", ProjectId = 3, AssignedToId = 3, Deadline = DateTime.UtcNow.AddDays(20) },
                new ProjectTask { Title = "UI компоненты", Description = "Создать библиотеку компонентов", Priority = "Medium", Status = "New", ProjectId = 2, AssignedToId = 4, Deadline = DateTime.UtcNow.AddDays(30) }
            };
            context.Tasks.AddRange(tasks);
            context.SaveChanges();

            // 6. Создаем комментарии
            var comments = new[]
            {
                new Comment { Content = "Начал работу над дизайном", TaskId = 1, AuthorId = 3 },
                new Comment { Content = "База данных готова, нужно протестировать", TaskId = 2, AuthorId = 4 },
                new Comment { Content = "Есть вопросы по требованиям к API", TaskId = 3, AuthorId = 3 },
                new Comment { Content = "Жду утверждения дизайна", TaskId = 1, AuthorId = 3 }
            };
            context.Comments.AddRange(comments);
            context.SaveChanges();
        }

        private static string GenerateSalt()
        {
            var salt = new byte[16];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(salt);
            return Convert.ToBase64String(salt);
        }

        private static string HashPassword(string password, string salt)
        {
            using var deriveBytes = new Rfc2898DeriveBytes(
                password,
                Convert.FromBase64String(salt),
                10000,
                HashAlgorithmName.SHA256);
            return Convert.ToBase64String(deriveBytes.GetBytes(32));
        }
    }
}