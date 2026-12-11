using EventPlanner.Services.DocumentStorage.Interface;

namespace EventPlanner.Services.DocumentStorage.Implementations
{
    public class NoSaveDocumentStorage : IDocumentStorage
    {
        public string UploadDocument(byte[] data, string fileName)
        {
            ArgumentNullException.ThrowIfNull(data);

            return Convert.ToBase64String(data);
        }
    }
}
