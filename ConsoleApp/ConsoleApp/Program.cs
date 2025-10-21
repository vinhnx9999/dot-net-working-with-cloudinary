using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using System.Configuration;

namespace ConsoleApp;

internal class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        string cloudName = ConfigurationManager.AppSettings.Get("CLOUDINARY_CLOUD_NAME") ?? "";
        string cloudApiKey = ConfigurationManager.AppSettings.Get("CLOUDINARY_API_KEY") ?? "";
        string cloudApiSecret = ConfigurationManager.AppSettings.Get("CLOUDINARY_API_SECRET") ?? "";

        Account account = new(cloudName, cloudApiKey, cloudApiSecret);

        var cloudinary = new Cloudinary(account);

        string image = "./images/aldebaran-s-uXchDIKs4qI-unsplash.jpg";
        var uploadParameters = new ImageUploadParams()
        {
            File = new FileDescription(image)
        };

        var uploadResult = await cloudinary.UploadAsync(uploadParameters);
        Console.WriteLine($"Successfully uploaded {image}");
        Console.WriteLine($"> Result: {uploadResult.SecureUrl}");

        Console.ReadLine();
    }
}
