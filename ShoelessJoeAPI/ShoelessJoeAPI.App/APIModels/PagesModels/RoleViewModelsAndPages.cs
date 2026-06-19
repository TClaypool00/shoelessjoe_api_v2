namespace ShoelessJoeAPI.App.APIModels.PagesModels
{
    public class RoleViewModelsAndPages(List<RoleViewModel> roleViewModels, List<int> pages): ViewModelAndPagesViewModel<RoleViewModel>(roleViewModels, pages)
    {
    }
}
