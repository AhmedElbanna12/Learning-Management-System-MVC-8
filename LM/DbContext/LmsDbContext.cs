using LM.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LM.Context
{
    public class LmsDbContext : IdentityDbContext<User>
    {
        public LmsDbContext(DbContextOptions<LmsDbContext> options) : base(options)
        {
        }

        public DbSet<Grade> Grades { get; set; }
        public DbSet<StudyGroup> StudyGroups { get; set; }
        public DbSet<GroupStudent> GroupStudents { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<Quiz> Quizzes { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<QuestionOption> QuestionOptions { get; set; }
        public DbSet<QuizResult> QuizResults { get; set; }
        public DbSet<QuizAnswer> QuizAnswers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ========================
            // GroupStudent Relations
            // ========================

            modelBuilder.Entity<GroupStudent>()
                        .HasOne(gs => gs.Student)
                        .WithMany() // أو إذا عايز: .WithMany(u => u.GroupStudents)
                        .HasForeignKey(gs => gs.StudentId)
                        .OnDelete(DeleteBehavior.Restrict);


            // NO CASCADE

            modelBuilder.Entity<GroupStudent>()
                .HasOne(gs => gs.Group)
                .WithMany(g => g.GroupStudents)
                .HasForeignKey(gs => gs.GroupId)
                .OnDelete(DeleteBehavior.Restrict); // NO CASCADE

            // ========================
            // QuizAnswer -> QuizResult
            // ========================
            modelBuilder.Entity<QuizAnswer>()
                .HasOne(qa => qa.Result)
                .WithMany(qr => qr.Answers)
                .HasForeignKey(qa => qa.ResultId)
                .OnDelete(DeleteBehavior.Restrict); // NO CASCADE

            // ========================
            // QuestionOption -> Question
            // ========================
            modelBuilder.Entity<QuestionOption>()
                .HasOne(qo => qo.Question)
                .WithMany(q => q.Options)
                .HasForeignKey(qo => qo.QuestionId)
                .OnDelete(DeleteBehavior.Cascade); // مسموح CASCADE هنا

            // ========================
            // Question -> Quiz
            // ========================
            modelBuilder.Entity<Question>()
                .HasOne(q => q.Quiz)
                .WithMany(qz => qz.Questions)
                .HasForeignKey(q => q.QuizId)
                .OnDelete(DeleteBehavior.Cascade);

            // ========================
            // QuizResult -> Quiz
            // ========================
            modelBuilder.Entity<QuizResult>()
                .HasOne(qr => qr.Quiz)
                .WithMany(qz => qz.QuizResults)
                .HasForeignKey(qr => qr.QuizId)
                .OnDelete(DeleteBehavior.Restrict); // NO CASCADE

            // ========================
            // QuizResult -> Student
            // ========================
            modelBuilder.Entity<QuizResult>()
                .HasOne(qr => qr.Student)
                .WithMany(s => s.QuizResults)
                .HasForeignKey(qr => qr.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}
