namespace ShoelessJoeAPI.App.APIModels.PagesModels
{
    public class PurchaseShoeViewModelsAndPages(List<PurchaseShoeViewModel> purchaseShoeViewModels, List<int> pages): ViewModelAndPagesViewModel<PurchaseShoeViewModel>(purchaseShoeViewModels, pages)
    {
    }
}
