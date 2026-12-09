namespace MVC02.Services.Interfaces
{
    public interface IAttachmentService
    {
        //uploud
        Task<string?> UploadAsync(Stream fileStreamtream, string folderName, string fileName, CancellationToken ct = default!);

        //delete
        bool Delete(string folderName, string fileName);

        //Get File
        (Stream FileStream, string ContentType)? GetFile(string folderName, string fileName);
    }
}
