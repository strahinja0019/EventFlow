namespace EventPlanner.Services.DocumentStorage.Interface
{
    //I would preferrably put this in common/interfaces but in the assignment it says to put it in the DocumentStorage folder so i did that.
    public interface IDocumentStorage
    {
        public string UploadDocument(byte[] data, string fileName);
    }
}
