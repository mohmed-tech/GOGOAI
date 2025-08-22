using System.Threading.Tasks;

namespace FixoraBackend.Interfaces
{
    public interface IFCMService
    {
        Task<bool> SendPushNotificationAsync(string deviceToken, string title, string body);
    }
}
