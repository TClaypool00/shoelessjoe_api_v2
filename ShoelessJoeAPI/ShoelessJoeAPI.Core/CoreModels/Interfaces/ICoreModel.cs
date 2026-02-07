namespace ShoelessJoeAPI.Core.CoreModels.Interfaces
{
    public interface ICoreModel
    {
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
