using Pedal.ViewModels;
namespace Pedal.Views;

public partial class RidePage : ContentPage
{
    public CampusViewModel VM { get; }
    public RidePage(CampusViewModel vm)
    {
        VM = vm;
        InitializeComponent();
        BindingContext = vm;
    }

    private Microsoft.Maui.Dispatching.IDispatcherTimer? timer;
    protected override void OnAppearing()
    {
        base.OnAppearing();
        VM.Tick();
        if (timer == null)
        {
            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (_, _) => VM.Tick();
        }
        timer.Start();
    }

    protected override void OnDisappearing()
    {
        timer?.Stop();
        base.OnDisappearing();
    }
}
