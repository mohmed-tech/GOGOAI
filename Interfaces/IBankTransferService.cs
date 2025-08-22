using System.Threading.Tasks;

namespace FixoraBackend.Interfaces
{
    public interface IBankTransferService
    {
        Task<string> GenerateBankTransferFileAsync(string accountNumber, decimal amount, string beneficiaryName, string reference);
        Task<bool> SendBankTransferAsync(string accountNumber, decimal amount, string beneficiaryName, string reference);
        Task<bool> UpdatePayoutStatusAsync(int payoutId, string status);
    }
}
