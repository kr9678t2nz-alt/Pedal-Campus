using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pedal.Models;
using Pedal.Services;
using System.Collections.ObjectModel;

namespace Pedal.ViewModels;

public partial class CampusViewModel(IRideStore store) : ObservableObject
{
    public string[] Stations { get; } = ["Güney", "Kuzey", "Hisar", "Uçaksavar"];
    private readonly Bike[] fleet = [
        new("P01", "City", "Güney", 20), new("P02", "Hybrid", "Kuzey", 30),
        new("P03", "City", "Hisar", 20), new("P04", "Hybrid", "Uçaksavar", 30),
        new("P05", "Electric", "Kuzey", 45), new("P06", "City", "Güney", 20)];
    public ObservableCollection<Bike> Bikes { get; } = new();
    public ObservableCollection<Ride> History { get; } = new();
    [ObservableProperty] private string search = "";
    [ObservableProperty] private string destination = "Güney";
    [ObservableProperty] private string message = "";
    [ObservableProperty] private string summary = "";
    [ObservableProperty] private string activeText = "";
    [ObservableProperty] private bool busy;
    [ObservableProperty] private bool ready;
    [ObservableProperty] private bool riding;
    [ObservableProperty] private Ride? selectedRide;
    private Ride? current;
    private HashSet<string> occupied = new();
    [ObservableProperty] private string numberInput = "";
    [ObservableProperty] private string user = "";
    [ObservableProperty] private int balance;
    [ObservableProperty] private bool signedIn;
    [ObservableProperty] private string duration = "00:00:00";
    [ObservableProperty] private string estimate = "";
    [ObservableProperty] private string availability = "";

    public void Tick()
    {
        if (current == null) return;
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long seconds = Math.Max(0, now - current.Start);
        Duration = $"{seconds/3600:00}:{seconds/60%60:00}:{seconds%60:00}";
        int cost = current.Cost(now);
        Estimate = $"Current fee   {cost} TL   ·   After return   {Balance-cost} TL";
    }

    [RelayCommand] private Task LoginAsync()
    {
        if (Busy || SignedIn) return Task.CompletedTask;
        var input = NumberInput?.Trim() ?? "";
        if (input.Length != 10 || !input.All(char.IsAsciiDigit))
        {
            Message = "Enter 10 digits, e.g. 2020000001.";
            return Task.CompletedTask;
        }
        User = input;
        return RunAsync(null, "Profile loaded. Choose a bike in Bikes.");
    }

    [RelayCommand] private void Logout()
    {
        if (Busy) return;
        ResetQuiz(); 
        User = NumberInput = Message = Search = "";
        current = null;
        SignedIn = Riding = Ready = false;
        Balance = 0;
        History.Clear();
        SelectedRide = null;
        Summary = "";
        ActiveText = "Open Profile to sign in.";
        Filter();
    }

    [RelayCommand] private Task TopUpAsync() => SignedIn && Ready
        ? RunAsync(() => store.AccountAsync(User, true), "100 demo TL added.")
        : Task.CompletedTask;

    partial void OnSearchChanged(string value) => Filter();
    private void Filter()
    {
        Bikes.Clear();
        foreach (var bike in fleet.Where(b => !occupied.Contains(b.Code)))
        {
            if ((bike.Title + " " + bike.Station).Contains(Search?.Trim() ?? "", StringComparison.OrdinalIgnoreCase))
                Bikes.Add(bike);
        }
        Availability = $"{Bikes.Count} available   ·   Each started hour is billed in full.";
    }

    private async Task RunAsync(Func<Task>? action, string success)
    {
        if (Busy) return;
        Busy = true;
        Ready = false;
        try
        {
            if (action != null) await action();
            var all = await store.ReadAsync();
            occupied = all.Where(r => r.End == null).Select(r => r.BikeCode).ToHashSet();
            var rows = all.Where(r => r.Owner == User).ToList();
            if (User.Length > 0)
            {
                Balance = (await store.AccountAsync(User)).Balance;
                await LoadScoresAsync();
                SignedIn = true;
            }
            foreach (var parking in await store.ParkingAsync())
            {
                int index = Array.FindIndex(fleet, b => b.Code == parking.BikeCode);
                if (index >= 0) fleet[index] = fleet[index] with { Station = parking.Station };
            }
            current = rows.FirstOrDefault(r => r.End == null);
            Riding = current != null;
            Tick();
            ActiveText = current == null ? "No active rental" :
                $"{current.Title}\nFrom {current.Origin} · {current.Rate} TL per started hour";
            SelectedRide = null;
            History.Clear();
            foreach (var row in rows.Where(r => r.End != null)) History.Add(row);
            Summary = $"{History.Count} completed   /   {History.Sum(r => r.Cost(r.End!.Value))} TL";
            Filter();
            Message = SignedIn ? success : "Use Profile to sign in before renting.";
            Ready = true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            Message = "Could not verify saved rides. Refresh before retrying.";
        }
        finally { Busy = false; }
    }

    [RelayCommand] private Task RefreshAsync() => RunAsync(null, "");
    [RelayCommand] private Task RentAsync(Bike? bike)
    {
        if (!Ready || bike == null || Riding || !Bikes.Contains(bike)) return Task.CompletedTask;
        if (!SignedIn || Balance < bike.Rate)
        {
            Message = SignedIn ? "Add demo credit in Profile first." : "Sign in on Profile first.";
            return Task.CompletedTask;
        }
        Destination = bike.Station;
        return RunAsync(() => store.StartAsync(bike, User), $"Bike {bike.Code} rented. Open My ride to return it.");
    }
    [RelayCommand] private Task ReturnBikeAsync()
    {
        if (!Ready || current is not Ride ride || !Stations.Contains(Destination)) return Task.CompletedTask;
        return RunAsync(() => store.FinishAsync(ride.Id, Destination, User), "Returned. See History for the final fee.");
    }
    [RelayCommand] private Task DeleteAsync()
    {
        if (!Ready || SelectedRide is not Ride ride) return Task.CompletedTask;
        return RunAsync(() => store.DeleteAsync(ride.Id, User), "Removed from local history.");
    }

}
