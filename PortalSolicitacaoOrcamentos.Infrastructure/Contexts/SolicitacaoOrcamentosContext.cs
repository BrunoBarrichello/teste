using Microsoft.EntityFrameworkCore;
using PortalSolicitacaoOrcamentos.Domain.Models.SolicitacaoOrcamentos;
using PortalSolicitacaoOrcamentos.Infrastructure.Classes;

namespace PortalSolicitacaoOrcamentos.Infrastructure.Contexts;

public class SolicitacaoOrcamentosContext : DbContext
{
    public SolicitacaoOrcamentosContext(DbContextOptions<SolicitacaoOrcamentosContext> options) : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
    public DbSet<Orcamentos> Orcamentos => Set<Orcamentos>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HavePrecision(0);
        configurationBuilder.Properties<decimal>().HavePrecision(18, 6);
        configurationBuilder.Conventions.Add(_ => new BlankTriggerAddingConvention());
    }

    public class SolicitacaoOrcamentosContextInitialiser
    {
        private readonly SolicitacaoOrcamentosContext _db;
        public SolicitacaoOrcamentosContextInitialiser(SolicitacaoOrcamentosContext db)
        {
            _db = db;
        }

        public async Task InitialiseAsync()
        {
            await _db.Database.MigrateAsync();
        }
    }
}