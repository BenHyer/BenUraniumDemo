using MyUraniumDemo.ViewModels;

namespace MyUraniumDemo.Views;

public partial class WithUranium : ContentPage
{
    public WithUranium(WithUraniumViewModel model)
    {
        InitializeComponent();
        BindingContext = model;
    }
}
