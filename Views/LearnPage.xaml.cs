using Pedal.ViewModels;
namespace Pedal.Views;

public partial class LearnPage : ContentPage
{
    public CampusViewModel VM { get; }
    public LearnPage(CampusViewModel vm)
    {
        VM = vm;
        InitializeComponent();
        BindingContext = vm;
    }
}
