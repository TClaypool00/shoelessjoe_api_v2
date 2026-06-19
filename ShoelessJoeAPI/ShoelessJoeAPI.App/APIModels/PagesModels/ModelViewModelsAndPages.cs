namespace ShoelessJoeAPI.App.APIModels.PagesModels
{
    public class ModelViewModelsAndPages(List<ModelViewModel> modelViewModels, List<int> pages): ViewModelAndPagesViewModel<ModelViewModel>(modelViewModels, pages)
    {
    }
}
