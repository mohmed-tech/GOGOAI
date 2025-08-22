using System.Threading.Tasks;

namespace FixoraBackend.Interfaces
{
    public interface IPricingService
    {
        double CalculateEstimate(PricingRequest input);
    }
}
