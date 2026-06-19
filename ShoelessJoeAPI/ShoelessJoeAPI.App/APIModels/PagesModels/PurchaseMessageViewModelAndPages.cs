namespace ShoelessJoeAPI.App.APIModels.PagesModels
{
    public class PurchaseMessageViewModelAndPages(List<PurchaseMessageViewModel> purchaseMessageViewModels, List<int> pages): ViewModelAndPagesViewModel<PurchaseMessageViewModel>(purchaseMessageViewModels, pages)
    {
    }
}
