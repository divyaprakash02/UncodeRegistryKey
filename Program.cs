using UncodeRegistryKey;
using System.Text.RegularExpressions;

public class Program
{
    public static void Main()
    {
        string keyPath = "";

        const string DefaultPath = @"HKCR\Licenses\1299B4B9-DFCC-476D-98F0-F65A2B46C96D\09662";

        Console.WriteLine($"Enter registry path (Enter for default):\n[{DefaultPath}]");

        var pathFormat = new Regex(@"^(HKCR|HKEY_CLASSES_ROOT)\\Licenses\\[0-9A-F]{8}(-[0-9A-F]{4}){3}-[0-9A-F]{12}\\\d{5}$", RegexOptions.IgnoreCase);

        while (true)
        {
            var line = Console.ReadLine();

            if (line is null) // Ctrl+Z or closed input stream
            {
                Console.Error.WriteLine("No input received.");
                break;
            }

            var input = line.Trim().Trim('"', '[', ']').Trim();
            keyPath = input.Length == 0 ? DefaultPath : input;

            if (pathFormat.IsMatch(keyPath)) break;

            Console.Error.WriteLine(@"Invalid format. Expected HKCR\Licenses\<GUID>\<5-digit MPC>.");
        }

        using var _ = UncodingRegistry.UncodeRegistryKey(keyPath);
    }
}