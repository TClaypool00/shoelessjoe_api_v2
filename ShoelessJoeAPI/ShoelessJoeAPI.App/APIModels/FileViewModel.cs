namespace ShoelessJoeAPI.App.APIModels
{
    public class FileViewModel
    {
        public int FileId { get; set; }
        public IFormFile File { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public bool IsPrimaryPhoto { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
