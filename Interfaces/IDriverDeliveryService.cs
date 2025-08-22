using System.Threading.Tasks;
using System.Collections.Generic;

namespace FixoraBackend.Interfaces
{
    public interface IDriverDeliveryService
    {
        Task<DeliveryJob> CreateJobAsync(DeliveryJobRequest req);
        Task AssignDriverAsync(System.Guid jobId, System.Guid driverId);
        Task MarkPickedUpAsync(System.Guid jobId);
        Task MarkDeliveredAsync(System.Guid jobId);
        Task<List<DeliveryJob>> GetDriverJobs(System.Guid driverId);
    }
}
