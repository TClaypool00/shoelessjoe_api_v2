namespace ShoelessJoeAPI.App.APIModels.PagesModels
{
    public class ShoeCollectionViewModelsAndPages(List<ShoeCollectionViewModel> shoeCollectionViewModels, List<int> pages): ViewModelAndPagesViewModel<ShoeCollectionViewModel>(shoeCollectionViewModels, pages)
    {
    }
}
