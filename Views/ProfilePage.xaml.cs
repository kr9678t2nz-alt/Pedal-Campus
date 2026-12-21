using Pedal.ViewModels;
namespace Pedal.Views;

public partial class ProfilePage : ContentPage
{
    public CampusViewModel VM { get; }
    public ProfilePage(CampusViewModel vm)
    {
        VM = vm;
        InitializeComponent();
        BindingContext = vm;
    }
}
