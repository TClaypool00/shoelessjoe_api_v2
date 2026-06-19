namespace ShoelessJoeAPI.App.APIModels.PagesModels
{
    public class ViewModelAndPagesViewModel<T> where T : class
    {
        #region Constructors
        public ViewModelAndPagesViewModel()
        {
            
        }

        public ViewModelAndPagesViewModel(List<T> viewModels, List<int> pages)
        {
            ViewModels = viewModels;
            Pages = pages;
        }
        #endregion

        #region Public Properties
        public List<T> ViewModels { get; set; }
        public List<int> Pages { get; set; }
        #endregion
    }
}
