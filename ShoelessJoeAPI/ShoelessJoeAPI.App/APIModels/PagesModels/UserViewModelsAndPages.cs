namespace ShoelessJoeAPI.App.APIModels.PagesModels
{
    public class UserViewModelsAndPages(List<UserViewModel> userViewModels, List<int> pages): ViewModelAndPagesViewModel<UserViewModel>(userViewModels, pages)
    {
    }
}
