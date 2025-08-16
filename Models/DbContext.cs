using System.Data.Entity;

namespace WebApplication13.Models
{
    public class DbContext : System.Data.Entity.DbContext
    {
        public DbContext() : base("DefaultConnection")
        {
        }

        // Add DbSet properties here
        public DbSet<Attendance> Attendances { get; set; }

        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Supervisor> Supervisors { get; set; }
        public DbSet<Admin> Admins { get; set; }

        public DbSet<Task> Tasks { get; set; }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Judge> Judges { get; set; }
        public DbSet<Jury> juries { get; set; }

        public DbSet<Proposal> Proposals { get; set; }

        public DbSet<JudgeReview> judgeReviews { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Group>()
                .HasMany(g => g.Students)
                .WithRequired(s => s.Group)
                .HasForeignKey(s => s.GroupId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Attendance>()
                .HasRequired(a => a.Group)
                .WithMany()
                .HasForeignKey(a => a.GroupId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Attendance>()
                .HasRequired(a => a.Supervisor)
                .WithMany()
                .HasForeignKey(a => a.SupervisorId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Group>()
                 .HasRequired(g => g.Supervisor) // Group must have one Supervisor
                  .WithMany(s => s.Groups) // Supervisor can have many Groups
                 .HasForeignKey(g => g.SupervisorId); // Foreign key in Group table

            //modelBuilder.Entity<Supervisor>()
            //.HasRequired(s => s.Groups)
            //.WithMany(g => g.Supervisors)
            //.HasForeignKey(s => s.GroupId);

            //    modelBuilder.Entity<Supervisor>()
            //.HasMany(s => s.Groups)   // Supervisor has many Groups
            //.WithMany(g => g.Supervisors)   // Group has many Supervisors
            //.Map(m =>
            //{
            //    m.ToTable("SupervisorGroups"); // Join table for many-to-many
            //    m.MapLeftKey("SupervisorId"); // Foreign Key for Supervisor
            //    m.MapRightKey("GroupId"); // Foreign Key for Group
            //});

            //    base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Proposal>()
        .HasMany(p => p.JudgeReviews)
        .WithRequired(jr => jr.Proposal)
        .HasForeignKey(jr => jr.ProposalId);

            modelBuilder.Entity<JudgeReview>()
                .HasRequired(jr => jr.Judge)
                .WithMany(j => j.JudgeReviews)
                .HasForeignKey(jr => jr.JudgeId);

        }
    }
}
