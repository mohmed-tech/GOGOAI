using System.Threading.Tasks;

namespace FixoraBackend.Interfaces
{
    public interface ISettingService
    {
        Task<string> GetSettingAsync(string key);
        Task SaveSettingAsync(string key, string value);
    }
}
