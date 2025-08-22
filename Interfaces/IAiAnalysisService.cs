using System.Threading.Tasks;

namespace FixoraBackend.Interfaces
{
    public interface IAiAnalysisService
    {
        Task CalculateWeeklyRanks();
        Task<string> GetCurrentRank(System.Guid providerId);
    }
}
