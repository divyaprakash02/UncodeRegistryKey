using System.Text;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace UncodeRegistryKey
{
    public static class UncodingRegistry
    {
        public static async Task UncodeRegistryKey(string keyPath)
        {
            string Hex = await fetchRegistryKeyAsync(keyPath);

            var data = ProtectedData.Unprotect(Convert.FromHexString(Hex), null, DataProtectionScope.LocalMachine);

            foreach (var s in Encoding.Unicode.GetString(data).Split('\0', StringSplitOptions.RemoveEmptyEntries))
            {
                Console.WriteLine(s);
            }

        }

        private static async Task<string> fetchRegistryKeyAsync(string KeyPath)
        {
            var psi = new ProcessStartInfo("reg.exe", $"query \"{KeyPath}\" /ve /reg:64")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            using var process = Process.Start(psi)!;
            var stderr = process.StandardError.ReadToEndAsync(); // avoids pipe deadlock
            var stdout = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            if (process.ExitCode != 0)
                throw new InvalidOperationException(await stderr);

            var hex = Regex.Match(stdout, @"REG_BINARY\s+([0-9A-F]+)");
            if (!hex.Success)
                throw new InvalidOperationException("No REG_BINARY value found.");

            var data = ProtectedData.Unprotect(
                Convert.FromHexString(hex.Groups[1].Value), null, DataProtectionScope.LocalMachine);

            var keys = Regex.Matches(Encoding.Unicode.GetString(data),
                    @"[A-Z0-9]{5}(-[A-Z0-9]{5}){4}")
                .Select(m => m.Value)
                .Distinct()
                .ToList();
            
            return keys.Count > 0 ? hex.Groups[1].Value : throw new InvalidOperationException("No product key found.");
        }
    }
}

