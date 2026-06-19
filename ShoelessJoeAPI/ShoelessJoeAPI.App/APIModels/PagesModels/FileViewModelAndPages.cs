namespace ShoelessJoeAPI.App.APIModels.PagesModels
{
    public class FileViewModelAndPages(List<FileViewModel> fileViewModels, List<int> pages) : ViewModelAndPagesViewModel<FileViewModel>(fileViewModels, pages)
    {
    }
}
