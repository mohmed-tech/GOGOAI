using System.Threading.Tasks;
using System.Collections.Generic;

namespace FixoraBackend.Interfaces
{
    public interface IGeoValidationService
    {
        Task<bool> ValidateCoordinatesAsync(double latitude, double longitude);
    }
}
