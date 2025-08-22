using System.Threading.Tasks;
using System.Collections.Generic;
using FixoraBackend.DTOs.DTOs;
using FixoraBackend.Models;

namespace FixoraBackend.Interfaces
{
    public interface IBusinessService
    {
        Task<BusinessClient> CreateClientAsync(BusinessClientRequest request);
        Task<BusinessSite> AddSiteAsync(BusinessSiteRequest request);
        Task<BusinessOrder> CreateOrderAsync(BusinessOrderRequest request);
        Task<List<BusinessOrder>> GetClientOrders(System.Guid businessClientId);
    }
}
