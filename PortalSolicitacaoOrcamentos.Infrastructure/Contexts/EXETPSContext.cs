using Microsoft.EntityFrameworkCore;
using PortalSolicitacaoOrcamentos.Domain.Models.TIDSCI.EXETPS;
using PortalSolicitacaoOrcamentos.Infrastructure.Classes;

namespace PortalSolicitacaoOrcamentos.Infrastructure.Contexts
{
    public class EXETPSContext : DbContext
    {
        public EXETPSContext(DbContextOptions<EXETPSContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
            .Entity<ContrAcesso>()
            .HasKey(CON1 => new { CON1.Matricula, CON1.CodigoSistema });

            modelBuilder
            .Entity<MenuMensagensSistema>()
            .HasKey(MMS => new { MMS.CodigoUsuario, MMS.Sequencia });

            #region TabelasVirtuais
            modelBuilder.Entity<EmpresasListVirtual>().HasNoKey();
            #endregion

        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<DateTime>().HavePrecision(0);
            configurationBuilder.Properties<decimal>().HavePrecision(18, 6);
            configurationBuilder.Conventions.Add(_ => new BlankTriggerAddingConvention());
        }

        #region Tabelas Clarion
        public DbSet<UsuariosPortalWeb> UsuarioPortalWeb => Set<UsuariosPortalWeb>();
        public DbSet<Empresas> Empresas => Set<Empresas>();
        public DbSet<ContrAcesso> ContrAcesso => Set<ContrAcesso>();
        public DbSet<Usuario> Usuario => Set<Usuario>();
        public DbSet<CadastroCampanhas> CadastroCampanhas => Set<CadastroCampanhas>();
        public DbSet<CadastroTecnicosCampanhas> CadastroTecnicosCampanhas => Set<CadastroTecnicosCampanhas>();
        public DbSet<MenuMensagensSistema> MenuMensagensSistema => Set<MenuMensagensSistema>();

        #endregion
        #region Tabelas Virtuais     
        public virtual DbSet<EmpresasListVirtual> EmpresasListVirtual => Set<EmpresasListVirtual>();
        #endregion
    }
}
