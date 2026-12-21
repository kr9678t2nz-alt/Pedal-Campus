using Pedal.Services;
using Pedal.ViewModels;
var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid()+".db");
var store = new RideStore(path);
var vm = new CampusViewModel(store);
void Check(bool ok) { if (!ok) throw new Exception(vm.Message); }
async Task Login(string number)
{
    vm.NumberInput = number;
    await vm.LoginCommand.ExecuteAsync(null);
}
await Login("ab");
Check(!vm.SignedIn);
await Login("2020000001");
Check(vm.Balance==100 && vm.Bikes.Count==6);
vm.Search="electric";
var bike = vm.Bikes.Single();
await vm.RentCommand.ExecuteAsync(bike);
Check(vm.Riding);
vm.Tick(); Check(vm.Estimate.Contains("45 TL"));
try { await store.StartAsync(bike,vm.User); throw new Exception(); } catch(InvalidOperationException){}
vm.LogoutCommand.Execute(null);
await Login("2020000002");
Check(vm.Bikes.Count==5 && !vm.Riding);
try { await store.StartAsync(bike,vm.User); throw new Exception(); } catch(InvalidOperationException){}
await new SQLite.SQLiteAsyncConnection(path).CloseAsync();
vm = new CampusViewModel(new RideStore(path));
await Login("2020000001");
Check(vm.Riding && vm.Bikes.Count==5);
vm.Destination="Hisar";
await vm.ReturnBikeCommand.ExecuteAsync(null);
var ride=vm.History.Single();
Check(!vm.Riding && ride.Total=="45 TL" && vm.Balance==55);
ride.End=null;
Check(ride.Cost(ride.Start+3600)==45 && ride.Cost(ride.Start+3601)==90);
vm.SelectedRide=ride;
await vm.DeleteCommand.ExecuteAsync(null);
Check(vm.History.Count==0 && vm.Balance==55);
Check(vm.Bikes.Single(b=>b.Code==bike.Code).Station=="Hisar");
await vm.TopUpCommand.ExecuteAsync(null);
Check(vm.Balance==155);
vm.LogoutCommand.Execute(null); await Login("2020000002"); Check(vm.Balance==100 && vm.History.Count==0);
vm.AnswerCommand.Execute("B"); vm.AnswerCommand.Execute("A");
Check(vm.Feedback.StartsWith("2/2"));
Console.WriteLine("PASS");
