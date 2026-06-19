namespace ShoelessJoeAPI.App.APIModels.PagesModels
{
    public class ShoeViewModelsAndPages(List<ShoeViewModel> shoeViewModels, List<int> pages): ViewModelAndPagesViewModel<ShoeViewModel>(shoeViewModels, pages)
    {
    }
}
