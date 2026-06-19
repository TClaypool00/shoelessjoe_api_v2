namespace ShoelessJoeAPI.App.APIModels.PagesModels
{
    public class PurchaseViewModelsAndPages(List<PurchaseViewModel> purchaseViewModels, List<int> pages): ViewModelAndPagesViewModel<PurchaseViewModel>(purchaseViewModels, pages)
    {
    }
}
