namespace Obae.Features.Features.ImportOsuDirectory;

public interface IImportOsuDirectoryHandler
{
    Task<bool> ValidateOsuDirectory(string filePath);
}