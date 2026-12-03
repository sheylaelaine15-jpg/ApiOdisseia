using Microsoft.EntityFrameworkCore;
using ProjetoFinalDSIICrud.Models;

namespace ProjetoFinalDSIICrud.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<Partida> TB_PARTIDAS { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Partida>().ToTable("TB_PARTIDAS");
            modelBuilder.Entity<Partida>().HasKey(p => p.IdPartida);
            modelBuilder.Entity<Partida>().Property(p => p.IdCampeonato).IsRequired();
            modelBuilder.Entity<Partida>().Property(p => p.IdEquipe1).IsRequired();
            modelBuilder.Entity<Partida>().Property(p => p.IdEquipe2).IsRequired();
            modelBuilder.Entity<Partida>().Property(p => p.Rodada).IsRequired();
            modelBuilder.Entity<Partida>().Property(p => p.Status).IsRequired().HasMaxLength(20);
            modelBuilder.Entity<Partida>().Property(p => p.DataHora).IsRequired();
        }
    }
}
