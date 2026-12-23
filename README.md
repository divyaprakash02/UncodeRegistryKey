VS 2022 License Key Reader

A .NET console app that reads the Visual Studio 2022 license value from the registry, decrypts it with Windows DPAPI and prints the applied product key, if the data contains one.

This relies on an undocumented storage format and may stop working in a later update. Use it only for licenses you are entitled to manage.

Requirements
Windows, on the same machine where the key was applied
.NET 5 SDK or later
Visual Studio 2022 with a product key applied
Setup
bat
dotnet new console -n VsKeyReader
cd VsKeyReader
dotnet add package System.Security.Cryptography.ProtectedData

Replace Program.cs with the code below, then run dotnet run.

Product codes
Edition	MPC
Professional	09662
Enterprise		09660

The default path targets Professional:

HKCR\Licenses\1299B4B9-DFCC-476D-98F0-F65A2B46C96D\09662

Sample output
XXXXX-XXXXX-XXXXX-XXXXX-XXXXX

Troubleshooting
Problem					Likely cause
Registry key not found	Wrong edition, MPC or machine
Decryption failed		Value was copied from another machine
No product key found	No key stored in the data

Applying the key

Use File > Account Settings > Unlock with a Product Key, or run this from an elevated prompt:

Never commit a real product key to source control or share it in chats or tickets. Store it in a password manager.