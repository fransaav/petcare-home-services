using System;
using System.IO;
using System.Threading.Tasks;
using PetCare.Core.Interfaces;

namespace PetCare.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _uploadDirectory;

    public LocalFileStorageService()
    {
        // For a functional monolith, we save files in the wwwroot/uploads directory 
        // of the running host (PetCare.Api)
        _uploadDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        
        if (!Directory.Exists(_uploadDirectory))
        {
            Directory.CreateDirectory(_uploadDirectory);
        }
    }

    public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType)
    {
        // Generate a unique filename to avoid collisions
        var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(fileName)}";
        var filePath = Path.Combine(_uploadDirectory, uniqueFileName);

        using (var fileStreamOutput = new FileStream(filePath, FileMode.Create))
        {
            await fileStream.CopyToAsync(fileStreamOutput);
        }

        // Return the relative URL that can be used to serve the file statically
        return $"/uploads/{uniqueFileName}";
    }
}
