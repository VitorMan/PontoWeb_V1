using Microsoft.EntityFrameworkCore;
using PontoWeb.Models;

namespace PontoWeb.Data
{
    public class AppDbContext : DbContext
    {


        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<EmpresasModel> Empresas { get; set; }
        public DbSet<HorariosModel> Horarios {  get; set; }
        public DbSet<CargoModel> Cargo {  get; set; }
        public DbSet<DepartamentoModel> Departamento{ get; set; }
        public DbSet<FuncionariosModel> Funcionarios { get; set; }
        public DbSet<RegistrosModel> Registros { get; set; }
        public DbSet<CartaoPontoModel> CartaoPonto { get; set; }
        public DbSet<RegistrosRejeitadosModel> Rejeitados { get; set; }
        public DbSet<CalculosModel> Calculos { get; set;  }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CalculosModel>()
                .Property(p => p.Extras)
                .HasColumnType("time(0)"); // O (0) remove os milissegundos, deixando HH:mm:ss
            modelBuilder.Entity<CalculosModel>()
                .Property(p => p.Faltas)
                .HasColumnType("time(0)");
            modelBuilder.Entity<CalculosModel>()
                    .Property(p => p.Normais)
                    .HasColumnType("time(0)");
            modelBuilder.Entity<CalculosModel>()
                    .Property(p => p.Carga)
                    .HasColumnType("time(0)");
            modelBuilder.Entity<CalculosModel>()
                    .Property(p => p.Noturno)
                    .HasColumnType("time(0)");
            modelBuilder.Entity<CalculosModel>()
                    .Property(p => p.Ajuste)
                    .HasColumnType("time(0)");
        }
    }
    }
