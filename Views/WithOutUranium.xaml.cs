using MyUraniumDemo.ViewModels;
using CommunityToolkit.Maui.Views;


namespace MyUraniumDemo.Views;

public partial class WithOutUranium : ContentPage
{
    public WithOutUranium(WithOutUraniumViewModel model)
	{
		InitializeComponent();
		BindingContext = model;
    }
}