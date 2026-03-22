using ExaminationSystem.Models;

namespace ExaminationSystem.Repositories
{
    public static class RepositoryData
    {
        public static Student[] GetStudents()
        {
            return new[]
            {
                new Student { Std_Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Std_Name = "Alice", Age = 20, Std_Phone = "01000000001" },
                new Student { Std_Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Std_Name = "Bob", Age = 22, Std_Phone = "01000000002" },
                new Student { Std_Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Std_Name = "Carol", Age = 21, Std_Phone = "01000000003" },
                new Student { Std_Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Std_Name = "David", Age = 23, Std_Phone = "01000000004" },
                new Student { Std_Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Std_Name = "Eve", Age = 24, Std_Phone = "01000000005" },
                new Student { Std_Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), Std_Name = "Frank", Age = 25, Std_Phone = "01000000006" },
                new Student { Std_Id = Guid.Parse("77777777-7777-7777-7777-777777777777"), Std_Name = "Grace", Age = 22, Std_Phone = "01000000007" },
                new Student { Std_Id = Guid.Parse("88888888-8888-8888-8888-888888888888"), Std_Name = "Heidi", Age = 20, Std_Phone = "01000000008" },
                new Student { Std_Id = Guid.Parse("99999999-9999-9999-9999-999999999999"), Std_Name = "Ivan", Age = 26, Std_Phone = "01000000009" },
                new Student { Std_Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Std_Name = "Judy", Age = 21, Std_Phone = "01000000010" }
            };
        }

        public static Instructor[] GetInstructors()
        {
            return new[]
            {
                new Instructor { Ins_Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Ins_Name = "Dr. Smith", Ins_Phone = "01100000001", Salary = 5000M }
            };
        }

        public static Course[] GetCourses()
        {
            return new[]
            {
                new Course { Crs_Id = Guid.Parse("c0000000-0000-0000-0000-000000000001"), Crs_Name = "C# Fundamentals", Crs_Description = "Core C# language and OOP concepts", ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000001") },
                new Course { Crs_Id = Guid.Parse("c0000000-0000-0000-0000-000000000002"), Crs_Name = "ASP.NET Core", Crs_Description = "Building web APIs and web apps with ASP.NET Core", ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000002") },
                new Course { Crs_Id = Guid.Parse("c0000000-0000-0000-0000-000000000003"), Crs_Name = "Entity Framework Core", Crs_Description = "ORM, migrations and data access with EF Core", ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000003") },
                new Course { Crs_Id = Guid.Parse("c0000000-0000-0000-0000-000000000004"), Crs_Name = "Blazor", Crs_Description = "Client and server web UI with Blazor", ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000004") },
                new Course { Crs_Id = Guid.Parse("c0000000-0000-0000-0000-000000000005"), Crs_Name = "JavaScript", Crs_Description = "Essential JavaScript knowledge for fullstack .NET developers", ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000005") }
            };
        }

        public static Exam[] GetExams()
        {
            return new[]
            {
                new Exam { Ex_Id = Guid.Parse("e0000000-0000-0000-0000-000000000001"), Title = "C# Fundamentals Exam", Date = DateTime.UtcNow.Date, Mark = 100, Duration = TimeSpan.FromHours(2), CourseId = Guid.Parse("c0000000-0000-0000-0000-000000000001") },
                new Exam { Ex_Id = Guid.Parse("e0000000-0000-0000-0000-000000000002"), Title = "ASP.NET Core Exam", Date = DateTime.UtcNow.Date.AddDays(1), Mark = 100, Duration = TimeSpan.FromHours(2), CourseId = Guid.Parse("c0000000-0000-0000-0000-000000000002") },
                new Exam { Ex_Id = Guid.Parse("e0000000-0000-0000-0000-000000000003"), Title = "EF Core Exam", Date = DateTime.UtcNow.Date.AddDays(2), Mark = 100, Duration = TimeSpan.FromHours(1.5), CourseId = Guid.Parse("c0000000-0000-0000-0000-000000000003") },
                new Exam { Ex_Id = Guid.Parse("e0000000-0000-0000-0000-000000000004"), Title = "Blazor Exam", Date = DateTime.UtcNow.Date.AddDays(3), Mark = 100, Duration = TimeSpan.FromHours(2), CourseId = Guid.Parse("c0000000-0000-0000-0000-000000000004") },
                new Exam { Ex_Id = Guid.Parse("e0000000-0000-0000-0000-000000000005"), Title = "JavaScript Exam", Date = DateTime.UtcNow.Date.AddDays(4), Mark = 100, Duration = TimeSpan.FromHours(1.5), CourseId = Guid.Parse("c0000000-0000-0000-0000-000000000005") }
            };
        }

        public static Question[] GetQuestions()
        {
            return new[]
            {
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000001"), Q_Text = "Which keyword is used to define a class in C#?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000001") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000002"), Q_Text = "What does OOP stand for?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000001") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000003"), Q_Text = "Which type is used for true/false values?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000001") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000004"), Q_Text = "How do you declare a nullable int?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000001") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000005"), Q_Text = "Which access modifier allows access only within the same class?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000001") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000006"), Q_Text = "Is C# a statically typed language?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000001") },

            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000011"), Q_Text = "Which middleware adds routing capabilities in ASP.NET Core?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000002") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000012"), Q_Text = "What is the file used to configure services and middleware in minimal hosting?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000002") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000013"), Q_Text = "Which protocol is commonly used by Web APIs?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000002") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000014"), Q_Text = "Is ASP.NET Core cross-platform?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000002") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000015"), Q_Text = "Which attribute is used to create an API controller?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000002") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000016"), Q_Text = "Does ASP.NET Core support dependency injection out of the box?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000002") },

            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000021"), Q_Text = "Which method applies pending migrations to the database?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000003") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000022"), Q_Text = "What is a DbContext?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000003") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000023"), Q_Text = "Does EF Core support LINQ queries?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000003") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000024"), Q_Text = "Which command creates a new migration?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000003") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000025"), Q_Text = "Is EF Core an ORM?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000003") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000026"), Q_Text = "Can EF Core track changes to entities?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000003") },

            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000031"), Q_Text = "Which hosting model runs Blazor on the server?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000004") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000032"), Q_Text = "What file extension do Blazor components use?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000004") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000033"), Q_Text = "Can Blazor share code with ASP.NET Core projects?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000004") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000034"), Q_Text = "Is Blazor WebAssembly run in the browser?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000004") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000035"), Q_Text = "Which directive injects a service into a component?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000004") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000036"), Q_Text = "Does Blazor support two-way binding?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000004") },

            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000041"), Q_Text = "Which keyword declares a block-scoped variable in JS?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000005") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000042"), Q_Text = "What does DOM stand for?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000005") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000043"), Q_Text = "Is JavaScript single-threaded?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000005") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000044"), Q_Text = "Which function converts a string to JSON object?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000005") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000045"), Q_Text = "Which operator is used for strict equality in JS?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000005") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000046"), Q_Text = "Can JS interoperate with Blazor using JS interop?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000005") }
            ,
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000007"), Q_Text = "Which keyword creates an immutable record type in C#?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000001") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000008"), Q_Text = "Which operator is used for string interpolation?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000001") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000009"), Q_Text = "Which keyword is used to inherit a class?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000001") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000010"), Q_Text = "Which collection type is index-based and resizable?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000001") },

            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000017"), Q_Text = "Which status code indicates success for an HTTP GET?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000002") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000018"), Q_Text = "Which attribute restricts access to authenticated users?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000002") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000019"), Q_Text = "Which service is commonly used for logging in ASP.NET Core?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000002") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000020"), Q_Text = "Which method is used to add services to DI container?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000002") },

            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000027"), Q_Text = "Which attribute maps a property to a database column?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000003") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000028"), Q_Text = "Which LINQ method filters a sequence?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000003") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000029"), Q_Text = "Which method persists changes made to the context?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000003") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000030"), Q_Text = "Which type represents a database table in EF Core?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000003") },

            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000037"), Q_Text = "Which lifecycle method runs after component has rendered?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000004") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000038"), Q_Text = "Which directive is used to reference a namespace in a component?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000004") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000039"), Q_Text = "Which tag is used to render raw HTML markup in Blazor?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000004") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000040"), Q_Text = "Which concept enables reusing UI in Blazor?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000004") },

            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000047"), Q_Text = "Which method adds an item to the end of an array?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000005") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000048"), Q_Text = "Which keyword defines an async function in JS?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000005") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000049"), Q_Text = "Which object provides browser storage that persists across sessions?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000005") },
            new Question { Q_Id = Guid.Parse("d0000000-0000-0000-0000-000000000050"), Q_Text = "Which method is used to send an HTTP request using Fetch API?", Point = 5, ExamId = Guid.Parse("e0000000-0000-0000-0000-000000000005") }
            };
        }

        public static Answer[] GetAnswers()
        {
            return new[]
            {
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000001"), Ans_Text = "class", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000001") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000002"), Ans_Text = "struct", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000001") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000003"), Ans_Text = "interface", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000001") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000004"), Ans_Text = "record", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000001") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000005"), Ans_Text = "Object Oriented Programming", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000002") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000006"), Ans_Text = "Open Onych Programming", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000002") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000007"), Ans_Text = "Objective Oriented Programming", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000002") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000008"), Ans_Text = "Only Procedural Programming", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000002") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000009"), Ans_Text = "bool", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000003") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000000a"), Ans_Text = "int", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000003") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000000b"), Ans_Text = "string", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000003") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000000c"), Ans_Text = "object", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000003") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000000d"), Ans_Text = "int?", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000004") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000000e"), Ans_Text = "Nullable<int>", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000004") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000000f"), Ans_Text = "?int", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000004") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000010"), Ans_Text = "nullable int", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000004") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000011"), Ans_Text = "private", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000005") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000012"), Ans_Text = "public", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000005") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000013"), Ans_Text = "protected", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000005") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000014"), Ans_Text = "internal", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000005") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000015"), Ans_Text = "True", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000006") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000016"), Ans_Text = "False", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000006") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000017"), Ans_Text = "Depends on configuration", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000006") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000018"), Ans_Text = "Only for .NET 6+", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000006") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000019"), Ans_Text = "UseRouting + UseEndpoints", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000011") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000001a"), Ans_Text = "UseMvc", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000011") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000001b"), Ans_Text = "MapControllers only", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000011") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000001c"), Ans_Text = "UseStaticFiles", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000011") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000001d"), Ans_Text = "Program.cs", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000012") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000001e"), Ans_Text = "appsettings.json", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000012") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000001f"), Ans_Text = "Startup.cs only", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000012") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000020"), Ans_Text = "launchSettings.json", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000012") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000021"), Ans_Text = "HTTP", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000013") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000022"), Ans_Text = "FTP", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000013") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000023"), Ans_Text = "SMTP", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000013") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000024"), Ans_Text = "SSH", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000013") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000025"), Ans_Text = "True", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000014") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000026"), Ans_Text = "False", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000014") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000027"), Ans_Text = "Only on Windows", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000014") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000028"), Ans_Text = "Only on Linux", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000014") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000029"), Ans_Text = "[ApiController]", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000015") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000002a"), Ans_Text = "[Controller]", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000015") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000002b"), Ans_Text = "[Route]", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000015") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000002c"), Ans_Text = "[HttpGet]", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000015") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000002d"), Ans_Text = "True", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000016") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000002e"), Ans_Text = "False", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000016") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000002f"), Ans_Text = "Only with third-party libs", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000016") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000030"), Ans_Text = "Only in .NET Framework", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000016") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000031"), Ans_Text = "Database.Migrate()", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000021") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000032"), Ans_Text = "DbContextOptions", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000021") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000033"), Ans_Text = "EnsureCreated() only", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000021") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000034"), Ans_Text = "SaveChanges()", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000021") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000035"), Ans_Text = "A class that manages entity objects and DB connection", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000022") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000036"), Ans_Text = "A POCO entity", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000022") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000037"), Ans_Text = "A DB table", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000022") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000038"), Ans_Text = "A SQL script", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000022") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000039"), Ans_Text = "True", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000023") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000003a"), Ans_Text = "False", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000023") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000003b"), Ans_Text = "Only with raw SQL", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000023") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000003c"), Ans_Text = "Only in EF6", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000023") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000003d"), Ans_Text = "dotnet ef migrations add <Name>", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000024") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000003e"), Ans_Text = "dotnet ef database update", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000024") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000003f"), Ans_Text = "ef migrations create", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000024") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000040"), Ans_Text = "migrations add", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000024") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000041"), Ans_Text = "True", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000025") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000042"), Ans_Text = "False", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000025") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000043"), Ans_Text = "Only a data mapper", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000025") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000044"), Ans_Text = "Only for NoSQL", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000025") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000045"), Ans_Text = "True", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000026") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000046"), Ans_Text = "False", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000026") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000047"), Ans_Text = "Only with tracking disabled", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000026") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000048"), Ans_Text = "Only in ChangeTracker package", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000026") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000049"), Ans_Text = "Blazor Server", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000031") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000004a"), Ans_Text = "Blazor Desktop", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000031") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000004b"), Ans_Text = "Blazor Native", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000031") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000004c"), Ans_Text = "Blazor WebView", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000031") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000004d"), Ans_Text = ".razor", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000032") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000004e"), Ans_Text = ".cshtml", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000032") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000004f"), Ans_Text = ".html", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000032") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000050"), Ans_Text = ".component", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000032") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000051"), Ans_Text = "True", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000033") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000052"), Ans_Text = "False", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000033") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000053"), Ans_Text = "Only with shared projects", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000033") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000054"), Ans_Text = "Only with MSBuild linking", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000033") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000055"), Ans_Text = "True", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000034") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000056"), Ans_Text = "False", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000034") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000057"), Ans_Text = "Only in Server model", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000034") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000058"), Ans_Text = "Only with WebAssembly plugin", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000034") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000059"), Ans_Text = "@inject", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000035") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000005a"), Ans_Text = "@using", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000035") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000005b"), Ans_Text = "[Inject]", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000035") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000005c"), Ans_Text = "@service", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000035") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000005d"), Ans_Text = "True", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000036") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000005e"), Ans_Text = "False", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000036") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000005f"), Ans_Text = "Only with bind attribute", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000036") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000060"), Ans_Text = "Only in WebAssembly", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000036") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000061"), Ans_Text = "let", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000041") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000062"), Ans_Text = "var", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000041") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000063"), Ans_Text = "const", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000041") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000064"), Ans_Text = "static", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000041") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000065"), Ans_Text = "Document Object Model", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000042") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000066"), Ans_Text = "Data Object Model", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000042") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000067"), Ans_Text = "Document Object Manager", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000042") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000068"), Ans_Text = "Dynamic Object Model", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000042") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000069"), Ans_Text = "True", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000043") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000006a"), Ans_Text = "False", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000043") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000006b"), Ans_Text = "Only with Web Workers", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000043") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000006c"), Ans_Text = "Only in Node.js", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000043") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000006d"), Ans_Text = "JSON.parse", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000044") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000006e"), Ans_Text = "JSON.stringify", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000044") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000006f"), Ans_Text = "parseJSON", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000044") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000070"), Ans_Text = "toJSON", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000044") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000071"), Ans_Text = "===", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000045") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000072"), Ans_Text = "==", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000045") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000073"), Ans_Text = "=", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000045") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000074"), Ans_Text = "!==", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000045") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000075"), Ans_Text = "True", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000046") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000076"), Ans_Text = "False", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000046") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000077"), Ans_Text = "Only via plugins", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000046") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000078"), Ans_Text = "Only in Blazor Server", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000046") }
            ,
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000079"), Ans_Text = "record", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000007") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000007a"), Ans_Text = "struct", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000007") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000007b"), Ans_Text = "class", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000007") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000007c"), Ans_Text = "interface", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000007") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000007d"), Ans_Text = "$\"...\"", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000008") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000007e"), Ans_Text = "+ string concatenation", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000008") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000007f"), Ans_Text = "String.Format", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000008") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000080"), Ans_Text = "@string", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000008") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000081"), Ans_Text = ": ", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000009") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000082"), Ans_Text = "inherits", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000009") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000083"), Ans_Text = "extends", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000009") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000084"), Ans_Text = "implements", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000009") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000085"), Ans_Text = "List<T>", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000010") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000086"), Ans_Text = "Array", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000010") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000087"), Ans_Text = "Dictionary", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000010") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000088"), Ans_Text = "IEnumerable", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000010") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000089"), Ans_Text = "200 OK", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000017") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000008a"), Ans_Text = "404 Not Found", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000017") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000008b"), Ans_Text = "500 Internal Server Error", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000017") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000008c"), Ans_Text = "302 Redirect", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000017") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000008d"), Ans_Text = "[Authorize]", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000018") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000008e"), Ans_Text = "[AllowAnonymous]", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000018") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000008f"), Ans_Text = "[ValidateAntiForgeryToken]", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000018") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000090"), Ans_Text = "[HttpPost]", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000018") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000091"), Ans_Text = "ILogger", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000019") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000092"), Ans_Text = "IConfiguration", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000019") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000093"), Ans_Text = "IWebHostEnvironment", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000019") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000094"), Ans_Text = "IServiceProvider", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000019") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000095"), Ans_Text = "services.Add...()", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000020") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000096"), Ans_Text = "app.Use...()", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000020") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000097"), Ans_Text = "builder.Build()", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000020") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000098"), Ans_Text = "services.Configure()", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000020") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-000000000099"), Ans_Text = "[Column]", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000027") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000009a"), Ans_Text = "[Table]", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000027") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000009b"), Ans_Text = "[Key]", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000027") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000009c"), Ans_Text = "[NotMapped]", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000027") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000009d"), Ans_Text = "Where", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000028") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000009e"), Ans_Text = "Select", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000028") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-00000000009f"), Ans_Text = "Join", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000028") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000a0"), Ans_Text = "OrderBy", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000028") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000a1"), Ans_Text = "SaveChanges()", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000029") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000a2"), Ans_Text = "Save()", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000029") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000a3"), Ans_Text = "Commit()", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000029") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000a4"), Ans_Text = "ApplyChanges()", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000029") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000a5"), Ans_Text = "DbSet<T>", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000030") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000a6"), Ans_Text = "Entity", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000030") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000a7"), Ans_Text = "Context", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000030") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000a8"), Ans_Text = "Migration", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000030") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000a9"), Ans_Text = "OnAfterRender/OnAfterRenderAsync", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000037") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000aa"), Ans_Text = "OnInitialized", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000037") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000ab"), Ans_Text = "OnParametersSet", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000037") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000ac"), Ans_Text = "OnDispose", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000037") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000ad"), Ans_Text = "@using", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000038") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000ae"), Ans_Text = "@inject", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000038") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000af"), Ans_Text = "@page", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000038") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000b0"), Ans_Text = "@code", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000038") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000b1"), Ans_Text = "MarkupString", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000039") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000b2"), Ans_Text = "RawHtml", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000039") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000b3"), Ans_Text = "HtmlString", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000039") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000b4"), Ans_Text = "RenderFragmentRaw", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000039") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000b5"), Ans_Text = "Components", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000040") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000b6"), Ans_Text = "Services", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000040") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000b7"), Ans_Text = "Middleware", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000040") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000b8"), Ans_Text = "Layouts", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000040") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000b9"), Ans_Text = "push()", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000047") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000ba"), Ans_Text = "add()", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000047") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000bb"), Ans_Text = "append()", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000047") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000bc"), Ans_Text = "insert()", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000047") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000bd"), Ans_Text = "async function", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000048") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000be"), Ans_Text = "await function", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000048") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000bf"), Ans_Text = "defer function", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000048") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000c0"), Ans_Text = "promise function", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000048") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000c1"), Ans_Text = "localStorage", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000049") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000c2"), Ans_Text = "sessionStorage", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000049") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000c3"), Ans_Text = "cookieStorage", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000049") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000c4"), Ans_Text = "IndexedDB only", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000049") },

            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000c5"), Ans_Text = "fetch()", IsCorrect = true, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000050") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000c6"), Ans_Text = "send()", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000050") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000c7"), Ans_Text = "request()", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000050") },
            new Answer { Ans_Id = Guid.Parse("a0000000-0000-0000-0000-0000000000c8"), Ans_Text = "http()", IsCorrect = false, QuestionId = Guid.Parse("d0000000-0000-0000-0000-000000000050") }
            };
        }

        public static StudentCourse[] GetStudentCourses()
        {
            return new[]
            {
                new StudentCourse { StudentId = Guid.Parse("11111111-1111-1111-1111-111111111111"), CourseId = Guid.Parse("c0000000-0000-0000-0000-000000000001"), Grade = 90M },
                new StudentCourse { StudentId = Guid.Parse("22222222-2222-2222-2222-222222222222"), CourseId = Guid.Parse("c0000000-0000-0000-0000-000000000002"), Grade = 85M },
                new StudentCourse { StudentId = Guid.Parse("33333333-3333-3333-3333-333333333333"), CourseId = Guid.Parse("c0000000-0000-0000-0000-000000000003"), Grade = 88M },
                new StudentCourse { StudentId = Guid.Parse("44444444-4444-4444-4444-444444444444"), CourseId = Guid.Parse("c0000000-0000-0000-0000-000000000004"), Grade = 92M },
                new StudentCourse { StudentId = Guid.Parse("55555555-5555-5555-5555-555555555555"), CourseId = Guid.Parse("c0000000-0000-0000-0000-000000000005"), Grade = 80M }
            };
        }
    }
}
