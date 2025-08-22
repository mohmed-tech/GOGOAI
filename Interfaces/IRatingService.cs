using System.Threading.Tasks;
using System.Collections.Generic;

namespace FixoraBackend.Interfaces
{
    public interface IRatingService
    {
        Task SubmitRatingAsync(RatingRequest request);
        Task<double> GetAverageRating(System.Guid userId, string role);
    }
}
