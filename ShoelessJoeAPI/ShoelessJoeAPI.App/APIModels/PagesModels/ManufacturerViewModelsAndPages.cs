namespace ShoelessJoeAPI.App.APIModels.PagesModels
{
    public class ManufacturerViewModelsAndPages(List<ManufacturerViewModel> manufacturerViewModels, List<int> pages): ViewModelAndPagesViewModel<ManufacturerViewModel>(manufacturerViewModels, pages)
    {
    }
}
