namespace ShoelessJoeAPI.Core.Parameters
{
    public class ShoeCollectionParameters : BaseParameters
    {
        #region Public Properties
        public int? UserId { get; set; }
        public int? ModelId { get; set; }
        public bool? MatchOrNotMatchUserId { get; set; } = true;
        #endregion
    }
}
