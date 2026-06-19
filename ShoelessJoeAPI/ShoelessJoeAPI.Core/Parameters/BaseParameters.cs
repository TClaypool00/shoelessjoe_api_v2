namespace ShoelessJoeAPI.Core.Parameters
{
    public class BaseParameters
    {
        #region Public Properties
        public int? Index { get; set; }
        public string Search { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? DateCreated { get; set; }
        public bool? IncludeIndexes { get; set; } = true;
        #endregion

    }
}
