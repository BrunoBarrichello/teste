using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortalSolicitacaoOrcamentos.Domain.Interfaces.Services
{
    public interface IUsuarioService
    {
        public int CodigoUsuario { get; }
        public int CodigoEmpresa { get; }
        public int CodigoUsuarioTIDSCI { get; }
    }
}
