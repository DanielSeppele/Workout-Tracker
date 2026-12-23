using WorkOutTracker.Models;
using WorkOutTracker.PageModels;

namespace WorkOutTracker.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}