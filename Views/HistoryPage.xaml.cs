using Pedal.ViewModels;
namespace Pedal.Views;

public partial class HistoryPage : ContentPage
{
    public CampusViewModel VM { get; }
    public HistoryPage(CampusViewModel vm)
    {
        VM = vm;
        InitializeComponent();
        BindingContext = vm;
    }
}
