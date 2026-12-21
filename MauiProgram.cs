using Pedal.Services;
using Pedal.ViewModels;
using Pedal.Views;
namespace Pedal;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder().UseMauiApp<App>();
        builder.Services.AddSingleton<IRideStore>(_ =>
            new RideStore(Path.Combine(FileSystem.AppDataDirectory, "campus_v2.db3")));
        builder.Services.AddSingleton<CampusViewModel>();
        return builder.Build();
    }
}

public class App(CampusViewModel vm) : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        UserAppTheme = AppTheme.Light;
        var tabs = new TabbedPage
        {
            BarBackgroundColor = Color.FromArgb("#12483F"),
            SelectedTabColor = Color.FromArgb("#E1FF89"),
            UnselectedTabColor = Colors.White,
            Children = { new ProfilePage(vm), new BikesPage(vm), new RidePage(vm), new HistoryPage(vm), new LearnPage(vm) }
        };
        tabs.Appearing += async (_, _) => await vm.RefreshCommand.ExecuteAsync(null);
        return new Window(tabs);
    }
}
