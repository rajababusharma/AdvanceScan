using AdvanceScan.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvanceScan.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;
        public DatabaseService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "scans.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<ScanItem>().Wait();
        }
        public async Task<int> SaveScanAsync(ScanItem item)
        {

            var existingItem = await GetAsync(item.Barcode);

            if (existingItem != null)
            {
                // Already exists → do not insert
                return 0;
            }

            // Insert new record
            return await _database.InsertAsync(item);

        }

        public async Task<ScanItem> GetAsync(string barcode)
        {
            return await _database.Table<ScanItem>()
                            .Where(x => x.Barcode == barcode)
                            .FirstOrDefaultAsync();
        }

        public async Task<List<ScanItem>> GetScansAsync()
        {
            //return _database.Table<ScanItem>()
            //                .OrderByDescending(x => x.ScanTime)
            //                .ToListAsync();
            return await _database.Table<ScanItem>().ToListAsync();
        }

        public async Task<int> DeleteAllAsync()
        {
            return await _database.DeleteAllAsync<ScanItem>();
        }
    }
}
