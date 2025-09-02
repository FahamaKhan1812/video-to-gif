using MediaJobs.Domain.IRepositories;
using Microsoft.AspNetCore.Mvc;

namespace MediaJobs.Api.Controllers;

[Route(ApiRoutes.BaseRoute)]
[ApiController]
public class MediaController(IMediaFileRepository mediaFileRepository) : BaseController
{
    private readonly IMediaFileRepository _mediaFileRepository = mediaFileRepository;
    
    [HttpPost("uploads")]
    public async Task<IActionResult> UploadFile(IFormFile file, CancellationToken token)
    {
        Console.WriteLine($"Received file: {file?.FileName}, Size: {file?.Length}");

        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded");

        try
        {
            Console.WriteLine("Calling repository...");
            var result = await _mediaFileRepository.AddAsync(file, token);
            Console.WriteLine("Repository call completed");

            return result.IsError ? HandleErrorResponse(result.Errors) : Ok(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception in upload: {ex}");
            return StatusCode(500, $"Error: {ex.Message}");
        }
    }



}


public class ImageUploadServiceOnServer // : IImageUploadService
{
    private readonly IWebHostEnvironment _webHostEnvironment;

    public ImageUploadServiceOnServer(IWebHostEnvironment webHostEnvironment)
    {
        _webHostEnvironment = webHostEnvironment;
    }

    public async Task<string> UploadImageAsync(IFormFile imageFile, string folderName)
    {
        if (imageFile == null || imageFile.Length == 0)
            throw new ArgumentException("No image file provided");

        if (!imageFile.ContentType.StartsWith("image/"))
            throw new ArgumentException("File must be an image");

        var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(imageFile.FileName)}";

        var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", folderName);

        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var fileStream = new FileStream(filePath, FileMode.Create);

        await imageFile.CopyToAsync(fileStream);

        return $"/uploads/{folderName}/{fileName}";
    }

    public async Task DeleteImageAsync(string imagePath)
    {
        if (string.IsNullOrEmpty(imagePath)) return;

        var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, imagePath.TrimStart('/'));
        if (File.Exists(fullPath))
        {
            await Task.Run(() => File.Delete(fullPath));
        }
    }
}


