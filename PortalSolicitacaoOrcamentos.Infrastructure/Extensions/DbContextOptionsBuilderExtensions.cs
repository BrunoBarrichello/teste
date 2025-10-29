using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using PortalSolicitacaoOrcamentos.Infrastructure.Extensions.Relational;

namespace PortalSolicitacaoOrcamentos.Infrastructure.Extensions
{
    public static class DbContextOptionsBuilderExtensions
    {
        public static DbContextOptionsBuilder AddCodigoEmpresaExtension(this DbContextOptionsBuilder optionsBuilder, int codigoEmpresa)
        {
            if (optionsBuilder is not IDbContextOptionsBuilderInfrastructure optionsBuilderInfra)
                return optionsBuilder;

            optionsBuilderInfra.AddOrUpdateExtension(new CodigoEmpresaRelationalOptionsExtension(codigoEmpresa));
            return optionsBuilder;
        }
    }
}
