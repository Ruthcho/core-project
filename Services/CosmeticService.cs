using System.Collections.Generic;
using dotnet.Interfaces;
using dotnet.Models;
using System.Linq;
using dotnet.Services;

namespace dotnet.Services
{
    public class CosmeticService : ICosmeticService
    {
        private readonly ICosmeticRepository repository;
        private readonly int activeUserId;

        public CosmeticService(ICosmeticRepository repository, IActiveUser activeUser)
        {
            this.repository = repository;
              activeUserId = activeUser.ActiveUser?.Id
                ?? throw new System.InvalidOperationException("Active user is required");
        }

        public List<Cosmetic> GetAll()
            => repository
                .GetAll()
                .Where(p => p.UserId == activeUserId)
                .ToList();

        public Cosmetic? Get(int id)
        {
            var cosmetic = repository.Get(id);
            return cosmetic?.UserId == activeUserId ? cosmetic : null;
        }

        public void Add(Cosmetic cosmetic)
        {
            cosmetic.UserId = activeUserId;
            repository.Add(cosmetic);
        }

        public void Delete(int id)
        {
            var cosmetic = Get(id);
            if (cosmetic is null)
                return;

            if (cosmetic.UserId != activeUserId)
                return;

            repository.Delete(id);
        }

        public void Update(Cosmetic cosmetic)
        {
            if (cosmetic.UserId != activeUserId)
                return;

            var existing = repository.Get(cosmetic.Id);
            if (existing?.UserId != activeUserId)
                return;

            repository.Update(cosmetic);
        }

        public int Count => GetAll().Count;
        
       
    }
    public static partial class CosmeticExtensions
        {
            public static IServiceCollection addCosmetic(this IServiceCollection services)
            {
                services.AddSingleton<ICosmeticRepository, CosmeticRepository>();
                services.AddScoped<ICosmeticService, CosmeticService>();
                return services;
            }
        }
    
}