using CMA_CSV.Models;

namespace CMA_CSV.ViewModels
{
    public class FileUploadViewModel : FileCreation
    {
        public byte[] FileData { get; set; }

        public List<FileCreation> SystemFiles { get; set; }
    }
}


