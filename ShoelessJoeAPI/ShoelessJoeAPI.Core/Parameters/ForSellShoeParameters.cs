namespace ShoelessJoeAPI.Core.Parameters
{
    public class ForSellShoeParameters
    {
        public int? Index { get; set; }
        public string Search { get; set; }
        public bool? IncludeIndexes { get; set; } = true;
        public int? UserId { get; set; }
    }
}
