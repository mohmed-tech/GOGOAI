using System.Threading.Tasks;

namespace FixoraBackend.Interfaces
{
    public interface IAuthService
    {
        Task<string> LoginAsync(LoginRequest req);
    }
}
