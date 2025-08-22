using System.Threading.Tasks;
using System.Collections.Generic;

namespace FixoraBackend.Interfaces
{
    public interface IWalletService
    {
        Task<Wallet> GetWalletAsync(System.Guid userId, string system);
        Task<bool> AddTransactionAsync(System.Guid userId, string system, double amount, string type);
    }
}
