namespace CinemaSpark.HelperMethods
{
    public class DocumentSettings
    {
        public static bool IsImageFile(IFormFile file)
        {
            if (file == null || file.Length == 0) return false;
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !allowedExtensions.Contains(extension)) return false;
            if (!file.ContentType.ToLowerInvariant().StartsWith("image/")) return false;
            return true;
        }

        public static string UploadFile(IFormFile File, string FileType)
        {

            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadedFiles", FileType);
            string fileName = $"{Guid.NewGuid()},{File.FileName}";
            string filePath = Path.Combine(folderPath, fileName);
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);           
            using var stream = new FileStream(filePath, FileMode.Create);
            File.CopyTo(stream);
            return fileName;
        }

        public static bool DeleteFile(string fileName, string fileType)
        {
            if (string.IsNullOrEmpty(fileName))
                return false;

            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadedFiles", fileType, fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }
            return false;
        }
    }
}
