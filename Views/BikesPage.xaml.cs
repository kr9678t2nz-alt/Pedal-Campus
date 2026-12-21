using Pedal.ViewModels;
namespace Pedal.Views;

public partial class BikesPage : ContentPage
{
    public CampusViewModel VM { get; }
    public BikesPage(CampusViewModel vm)
    {
        VM = vm;
        InitializeComponent();
        BindingContext = vm;
    }
}
