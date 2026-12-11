using EventPlanner.Services.DocumentStorage.Interface;
using Microsoft.AspNetCore.Hosting;

namespace EventPlanner.Services.DocumentStorage.Implementations
{
    public class HostedDocumentStorage : IDocumentStorage
    {
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly string _subFolder = "documents";

        public HostedDocumentStorage(IWebHostEnvironment hostEnvironment)
        {
            _hostEnvironment = hostEnvironment;
        }

        public string UploadDocument(byte[] data, string fileName)
        {
            ArgumentNullException.ThrowIfNull(data);
            ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

            string fullPath = Path.Combine(_hostEnvironment.WebRootPath, _subFolder, fileName);
            File.WriteAllBytes(fullPath, data);

            return $"/{_subFolder}/{fileName}";
        }
    }
}