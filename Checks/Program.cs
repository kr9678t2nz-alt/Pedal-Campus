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
var key = Pedal.Models.SafetyQuiz.NewRound().ToDictionary(q => q.Prompt, q => q.Correct);
async Task TakeQuiz(int score)
{
    vm.StartQuizCommand.Execute(null);
    var questions = new HashSet<string>();
    for (int i = 0; i < 10; i++)
    {
        Check(vm.Choosing && questions.Add(vm.Question));
        bool chooseA = (vm.First == key[vm.Question]) == (i < score);
        vm.AnswerCommand.Execute(chooseA ? "A" : "B");
        vm.AnswerCommand.Execute("B");
        Check(vm.Answered && !vm.Choosing && vm.Feedback.Length > 0);
        await vm.NextCommand.ExecuteAsync(null);
    }
    Check(vm.Report.Contains($"{score*10}%") && !vm.InQuiz);
}
await TakeQuiz(7); Check(vm.Balance==100);
await TakeQuiz(8); Check(vm.Balance==125);
await TakeQuiz(10); Check(vm.Balance==125);
var saved = await store.ResultsAsync(vm.User);
Check(saved.Count==3 && saved.Sum(a=>a.Credit)==25);
await store.SaveQuizAsync(vm.User,saved[0].Token,10);
Check((await store.ResultsAsync(vm.User)).Count==3);
vm.StartQuizCommand.Execute(null);
vm.LogoutCommand.Execute(null);
Check(vm.Results=="" && !vm.InQuiz);
await Login("2020000001");
Check(vm.Results=="No attempts yet.");
await TakeQuiz(10); Check(vm.Balance==180);
await new SQLite.SQLiteAsyncConnection(path).CloseAsync();
vm=new CampusViewModel(new RideStore(path));
await Login("2020000002");
Check(vm.Balance==125 && vm.Results.Contains("Attempts: 3"));
Console.WriteLine("PASS: rentals, profiles, scores, single reward, retry, persistence");
