using MauiApp14.Models;
using MauiApp14.PageModels;

namespace MauiApp14.Pages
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