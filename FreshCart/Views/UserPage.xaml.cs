using FreshCart.ViewModels;

namespace FreshCart.Views;

public partial class UserPage : ContentPage
{
    private UserViewModel _viewModel;

    public UserPage()
    {
        InitializeComponent();
        _viewModel = new UserViewModel();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.Refresh();
    }
}