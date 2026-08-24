using ShoelessJoeAPI.App.APIModels.Interfaces;
using ShoelessJoeAPI.App.App_Code.DataValidations;

namespace ShoelessJoeAPI.App.APIModels
{
    public class InPurchaseViewModel : IInPurchase
    {
        [ShoelessJoeRequired]
        public bool InPurchase { get; set; }
    }
}
