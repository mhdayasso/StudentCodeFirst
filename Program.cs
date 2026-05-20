using System;
using System.Data.Entity;

namespace StudentCodeFirst
{
    public class Student
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; }
    }

    public class StudentContext : DbContext
    {
        public StudentContext() : base("StudentContext")
        {
        }

        public DbSet<Student> Students { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            using (var ctx = new StudentContext())
            {
                var student = new Student()
                {
                    StudentName = "Mohamad Ayasso"
                };

                ctx.Students.Add(student);
                ctx.SaveChanges();
            }

            Console.WriteLine("One student was added to the database.");
            Console.ReadLine();
        }
    }
}