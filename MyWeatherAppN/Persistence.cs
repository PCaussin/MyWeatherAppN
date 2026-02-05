using Avalonia.Platform.Storage;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MyWeatherAppN
{
    internal class Persistence
    {
        private const string FileName = "MyWeatherApp.ini";
        private static readonly string[] Empty = ["User = ", "Token = ", "RefreshToken = ", "Config = "];
        private static IStorageFolder? documentsFolder;
        private static string InitFilePath = "";
        internal static bool Initialized { get; private set; }
        internal static Dictionary<string, string> Settings = [];
        internal static void Initialize(IStorageProvider? storageProvider)
        {
            if (storageProvider == null) return;
            Task<IStorageFolder?> folder = storageProvider.TryGetWellKnownFolderAsync(WellKnownFolder.Documents);
            documentsFolder = folder.Result;
            try
            {
                if (documentsFolder == null) return;
                {
                    string dir = documentsFolder.Path.LocalPath;
                    InitFilePath = dir + "/";
                    if (!Directory.Exists(dir))
                        Directory.CreateDirectory(dir);
                    if (!File.Exists(InitFilePath + FileName))
                    {
                        File.WriteAllLines(InitFilePath + FileName, Empty);
                    }
                    Initialized = true;
                }
            }
            catch (Exception)
            {
                return;     // ignore for now
            }
        }

        internal static bool ReadIniFile()
        {
            try
            {
                if (!Initialized) return false;
                string[] temp = File.ReadAllLines(InitFilePath + FileName);
                foreach (string line in temp)
                {
                    string[] parts = line.Split('=', 2);
                    if (parts.Length == 2)
                    {
                        Settings[parts[0].Trim()] = parts[1].Trim();
                    }
                }
            }
            catch (Exception)
            {       // ignore for now
                return false;
            }
            return true;
        }

        internal static void SaveIniFile()
        {
            if (!Initialized) return;
            try
            {
                File.WriteAllLines(InitFilePath + FileName, Settings.Select(kv => $"{kv.Key} = {kv.Value}"));
            }
            catch (Exception)
            {       // ignore for now
            }
        }
    }
}
