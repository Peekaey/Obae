namespace Obae.Features.Features.ImportOsuDirectory;

public class ImportOsuDirectoryHandlers : IImportOsuDirectoryHandler
{
    private const string RealmDbName = "client.realm";
    // We need the client.realm DB to be able to build the directory for indexing
    // Therefore we validate on the assumption this file exists
    public async Task<bool> ValidateOsuDirectory(string filePath)
    {
        if (Path.Exists(filePath))
        {
            if (File.Exists(RealmDbName))
            {
                return true;
            }
        }
        return false;
    }
}