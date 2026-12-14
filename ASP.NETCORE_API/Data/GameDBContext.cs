using ASP.NETCORE_API.Models;
using Microsoft.EntityFrameworkCore;

namespace ASP.NETCORE_API.Data
{
    public class GameDBContext : DbContext
    {
        public GameDBContext(DbContextOptions<GameDBContext> options) : base(options)
        {

        }

        // Tables
        public DbSet<Player> Players { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<PlayerSkill> PlayerSkills { get; set; }
        public DbSet<PlayerSkillHistory> PlayerSkillHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PlayerSkill>()
                .HasOne(ps => ps.Player)
                .WithMany(player => player.PlayerSkills)
                .HasForeignKey(ps => ps.PlayerId);

            modelBuilder.Entity<PlayerSkill>()
                .HasOne(ps => ps.Skill)
                .WithMany()
                .HasForeignKey(ps => ps.SkillId);

            modelBuilder.Entity<PlayerSkill>()
                .HasMany(ps => ps.PlayerSkillHistories)
                .WithOne(history => history.PlayerSkill)
                .HasForeignKey(history => history.PlayerSkillId)
                .IsRequired();
        }

    }
}
