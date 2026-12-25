using codArd.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Topic> Topics { get; set; }
    public DbSet<Theory> Theories { get; set; }

    public DbSet<codArd.Models.Task> Tasks { get; set; }
    public DbSet<TaskToStudent> TaskToStudents { get; set; }
    public DbSet<TopicToStudent> TopicToStudents { get; set; }
    public DbSet<StudyGroup> StudyGroups { get; set; }
}