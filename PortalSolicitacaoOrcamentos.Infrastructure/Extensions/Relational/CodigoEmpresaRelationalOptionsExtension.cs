using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace PortalSolicitacaoOrcamentos.Infrastructure.Extensions.Relational
{
    public class CodigoEmpresaRelationalOptionsExtension(int codigoEmpresa) : IDbContextOptionsExtension
    {
        public int CodigoEmpresa { get; } = codigoEmpresa;

        public DbContextOptionsExtensionInfo Info => new CodigoEmpresaRelationalOptionsExtensionInfo(this);

        public void ApplyServices(IServiceCollection services)
        {

        }

        public void Validate(IDbContextOptions options)
        {

        }

        protected class CodigoEmpresaRelationalOptionsExtensionInfo : DbContextOptionsExtensionInfo
        {
            public CodigoEmpresaRelationalOptionsExtensionInfo(IDbContextOptionsExtension extension) : base(extension)

            {
            }

            public override bool IsDatabaseProvider => false;

            public override string LogFragment => "CodigoEmpresaRelationalOptionsExtension";

            public override int GetServiceProviderHashCode() => 0;

            public override void PopulateDebugInfo(IDictionary<string, string> debugInfo)
            {

            }

            public override bool ShouldUseSameServiceProvider(DbContextOptionsExtensionInfo other)
            {
                return string.Equals(other.LogFragment, LogFragment, StringComparison.Ordinal);
            }
        }

    }
}
