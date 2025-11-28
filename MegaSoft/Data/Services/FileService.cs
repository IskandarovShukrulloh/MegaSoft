
namespace MegaSoft.Data.Services
{
    public class FileService : IFileService
    {
        IWebHostEnvironment environment;

        public FileService(IWebHostEnvironment env)
        {
            environment = env;
        }

        public Tuple<int, string> SaveImage(IFormFile imageFile)
        {
            try
            {
                var wwwPath = environment.WebRootPath;
                var path = Path.Combine(wwwPath, "uploads");

                // Проверяем и создаём папку uploads, если её нет
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                // Проверка допустимых расширений
                var ext = Path.GetExtension(imageFile.FileName);
                var allowedExts = new[] { ".jpg", ".jpeg", ".png" };

                if (!allowedExts.Contains(ext.ToLower()))
                    return new Tuple<int, string>(0, "Only .jpg, .jpeg, .png files are allowed.");

                // Генерируем уникальное имя
                string uniqueFileName = Guid.NewGuid().ToString() + ext;

                // Путь до файла на диске
                var filePath = Path.Combine(path, uniqueFileName);

                // Сохраняем файл
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                // Возвращаем только имя файла — путь добавим позже в контроллере
                return new Tuple<int, string>(1, uniqueFileName);
            }
            catch (Exception ex)
            {
                return new Tuple<int, string>(0, $"Error has occurred: {ex.Message}");
            }
        }


        public bool DeleteImage(string imageFileName)
        {
            try
            {
                var filePath = Path.Combine(environment.WebRootPath, "images", imageFileName);
                if (File.Exists(filePath))
                    File.Delete(filePath);
                
                return true;
            }
            catch
            {
                return false;
            }
        }


    }
}
