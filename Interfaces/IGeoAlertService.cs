using System.Threading.Tasks;

namespace FixoraBackend.Interfaces
{
    public interface IGeoAlertService
    {
        Task CheckProviderProximityAsync(int orderId, double providerLat, double providerLng);
    }
}
