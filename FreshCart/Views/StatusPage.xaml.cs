using FreshCart.ViewModels;

namespace FreshCart.Views;

public partial class StatusPage : ContentPage
{
    private StatusViewModel _viewModel;

    public StatusPage()
    {
        InitializeComponent();
        _viewModel = new StatusViewModel();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.Refresh();
    }
}