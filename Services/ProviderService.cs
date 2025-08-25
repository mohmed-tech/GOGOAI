using System;
using System.Threading.Tasks;
using FixoraBackend.Interfaces;
using FixoraBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace FixoraBackend.Services
{
    public class ProviderService : IProviderService
    {
        private readonly MainDbContext _context;

        public ProviderService(MainDbContext context)
        {
            _context = context;
        }

public async Task<Provider> RegisterProviderAsync(Provider provider, string supervisorCode)
        {
            if (!string.IsNullOrEmpty(supervisorCode))
            {
                var supervisor = await _context.Supervisors.FirstOrDefaultAsync(s => s.Code == supervisorCode);
                if (supervisor != null)
                {
                    provider.SupervisorId = supervisor.Id;
                }
            }

            _context.Providers.Add(provider);
            await _context.SaveChangesAsync();

            return provider;
        }


    }
}
