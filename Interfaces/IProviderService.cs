using FixoraBackend.Models;
using System.Threading.Tasks;

namespace FixoraBackend.Interfaces
{
    public interface IProviderService
    {
        Task<Provider> RegisterProviderAsync(Provider provider, string supervisorCode);
    }
}
