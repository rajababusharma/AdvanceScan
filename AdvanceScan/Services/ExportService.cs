using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvanceScan.Services
{
    public class ExportService
    {
        private readonly DatabaseService _databaseService;
        public ExportService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task<string> ExportToCsvAsync()
        {
            var scans = await _databaseService.GetScansAsync();

            var sb = new StringBuilder();
            //sb.AppendLine("Id,Barcode,ScanTime");
            sb.AppendLine("Barcode");

            foreach (var item in scans)
            {
                //sb.AppendLine($"{item.Id},{item.Barcode},{item.ScanTime:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine(item.Barcode);
            }
          string fileName = await SecureStorageService.GetAsync<string>(Constants.AppConstants.Output_file_name);
          //  string fileName = $"Scans_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            string filePath = Path.Combine(FileSystem.CacheDirectory, fileName+".csv");

            File.WriteAllText(filePath, sb.ToString());

            return filePath;
        }

        public async Task<string> ExportToTxtAsync()
        {
            var scans = await _databaseService.GetScansAsync();

            var sb = new StringBuilder();

            foreach (var item in scans)
            {
                //sb.AppendLine($"ID: {item.Id}");
                //sb.AppendLine($"Barcode: {item.Barcode}");
                //sb.AppendLine($"Time: {item.ScanTime}");
                //sb.AppendLine("---------------------------");
                sb.AppendLine(item.Barcode);
            }
            string fileName = await SecureStorageService.GetAsync<string>(Constants.AppConstants.Output_file_name);
          //  string fileName = $"Scans_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            string filePath = Path.Combine(FileSystem.CacheDirectory, fileName + ".txt");

            File.WriteAllText(filePath, sb.ToString());

            return filePath;
        }

        public async Task<string> GenerateCsvContentAsync()
        {
            var scans = await _databaseService.GetScansAsync();

            var sb = new StringBuilder();
            //sb.AppendLine("Id,Barcode,ScanTime");
            sb.AppendLine("Barcode");
            foreach (var item in scans)
                //sb.AppendLine($"{item.Id},{item.Barcode},{item.ScanTime:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine(item.Barcode);
            return sb.ToString();
        }

        public async Task<string> GenerateTxtContentAsync()
        {
            var scans = await _databaseService.GetScansAsync();

            var sb = new StringBuilder();

            foreach (var item in scans)
            {
                //sb.AppendLine($"ID: {item.Id}");
                //sb.AppendLine($"Barcode: {item.Barcode}");
                //sb.AppendLine($"Time: {item.ScanTime}");
                //sb.AppendLine("---------------------------");
                sb.AppendLine(item.Barcode);
            }

            return sb.ToString();
        }
    }
}
