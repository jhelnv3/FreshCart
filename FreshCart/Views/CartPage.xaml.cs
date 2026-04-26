using FreshCart.ViewModels;

namespace FreshCart.Views;

public partial class CartPage : ContentPage
{
    private CartViewModel _viewModel;

    public CartPage()
    {
        InitializeComponent();
        _viewModel = new CartViewModel();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.Refresh();
    }
}