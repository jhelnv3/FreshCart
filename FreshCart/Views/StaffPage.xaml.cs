using FreshCart.ViewModels;

namespace FreshCart.Views;

public partial class StaffPage : ContentPage
{
    private StaffViewModel _viewModel;

    public StaffPage()
    {
        InitializeComponent();
        _viewModel = new StaffViewModel();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.Refresh();
    }
}