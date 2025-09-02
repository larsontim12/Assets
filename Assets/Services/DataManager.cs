using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Assets.Models;

namespace Assets.Services
{
    public class DataManager
    {
        private readonly string dataFilePath;
        private readonly JsonSerializerOptions jsonOptions;
        private readonly object fileLock = new object();

        public DataManager()
        {
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "AssetDistributionCalculator"
            );
            
            if (!Directory.Exists(appDataPath))
            {
                Directory.CreateDirectory(appDataPath);
            }
            
            dataFilePath = Path.Combine(appDataPath, "assetdata.json");
            
            jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        public DataManager(string customPath)
        {
            dataFilePath = customPath;
            
            string directory = Path.GetDirectoryName(dataFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            
            jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        public void SaveData(AssetData data)
        {
            try
            {
                lock (fileLock)
                {
                    data.LastModified = DateTime.Now;
                    string jsonString = JsonSerializer.Serialize(data, jsonOptions);
                    File.WriteAllText(dataFilePath, jsonString);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save data: {ex.Message}", ex);
            }
        }

        public AssetData LoadData()
        {
            try
            {
                lock (fileLock)
                {
                    if (!File.Exists(dataFilePath))
                    {
                        return new AssetData();
                    }

                    string jsonString = File.ReadAllText(dataFilePath);
                    
                    if (string.IsNullOrWhiteSpace(jsonString))
                    {
                        return new AssetData();
                    }

                    var data = JsonSerializer.Deserialize<AssetData>(jsonString, jsonOptions);
                    return data ?? new AssetData();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load data: {ex.Message}");
                return new AssetData();
            }
        }

        public bool DataFileExists()
        {
            return File.Exists(dataFilePath);
        }

        public string GetDataFilePath()
        {
            return dataFilePath;
        }

        public void BackupData()
        {
            try
            {
                if (File.Exists(dataFilePath))
                {
                    string backupPath = dataFilePath.Replace(".json", $"_backup_{DateTime.Now:yyyyMMdd_HHmmss}.json");
                    File.Copy(dataFilePath, backupPath, true);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to backup data: {ex.Message}");
            }
        }
    }
}