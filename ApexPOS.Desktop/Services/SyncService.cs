using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using ApexPOS.Desktop.Data;
using ApexPOS.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace ApexPOS.Desktop.Services
{
    public class SyncService : BackgroundService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _baseUrl = "https://localhost:7123/api/sync/";

        public SyncService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await PerformSync();
                }
                catch (Exception ex)
                {
                    // Log error
                    Console.WriteLine($"Sync failed: {ex.Message}");
                }

                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        private async Task PerformSync()
        {
            using var context = new LocalDbContext();
            var unsyncedLogs = await context.SyncLogs
                .Where(l => !l.IsSynced)
                .ToListAsync();

            if (unsyncedLogs.Any())
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.PostAsJsonAsync(_baseUrl + "push", unsyncedLogs);

                if (response.IsSuccessStatusCode)
                {
                    foreach (var log in unsyncedLogs)
                    {
                        log.IsSynced = true;
                    }
                    await context.SaveChangesAsync();
                }
            }

            // Pull latest products
            var latestProductsResponse = await _httpClientFactory.CreateClient().GetAsync(_baseUrl + "pull");
            if (latestProductsResponse.IsSuccessStatusCode)
            {
                var products = await latestProductsResponse.Content.ReadFromJsonAsync<System.Collections.Generic.List<Product>>();
                if (products != null)
                {
                    // Merge logic here
                }
            }
        }
    }
}
