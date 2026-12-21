using Pedal.Models;
using SQLite;
namespace Pedal.Services;

public interface IRideStore
{
    Task<List<QuizAttempt>> ResultsAsync(string number);
    Task SaveQuizAsync(string number, string token, int score);
    Task<Student> AccountAsync(string number, bool topUp = false);
    Task<List<Ride>> ReadAsync();
    Task<List<Parking>> ParkingAsync();
    Task StartAsync(Bike bike, string number);
    Task FinishAsync(int id, string station, string number);
    Task DeleteAsync(int id, string number);
}

public sealed class RideStore(string path) : IRideStore
{
    private SQLiteAsyncConnection? connection;
    private async Task<SQLiteAsyncConnection> OpenAsync()
    {
        var db = connection ??= new SQLiteAsyncConnection(path);
        await db.CreateTableAsync<Ride>();
        await db.CreateTableAsync<Parking>();
        await db.CreateTableAsync<Student>();
        await db.CreateTableAsync<QuizAttempt>();
        return db;
    }

    public async Task<Student> AccountAsync(string number, bool topUp = false)
    {
        var db = await OpenAsync();
        await db.RunInTransactionAsync(tx =>
        {
            var account = tx.Find<Student>(number) ?? new Student { Number = number };
            if (topUp) account.Balance += 100;
            tx.InsertOrReplace(account);
        });
        return await db.GetAsync<Student>(number);
    }

    public async Task<List<Ride>> ReadAsync() =>
        await (await OpenAsync()).Table<Ride>().OrderByDescending(r => r.Id).ToListAsync();

    public async Task<List<Parking>> ParkingAsync() =>
        await (await OpenAsync()).Table<Parking>().ToListAsync();

    public async Task StartAsync(Bike bike, string number)
    {
        var db = await OpenAsync();
        await db.RunInTransactionAsync(tx =>
        {
            if (tx.Table<Ride>().Where(r => r.End == null && (r.Owner == number || r.BikeCode == bike.Code)).Count() > 0)
                throw new InvalidOperationException("Return your current bike first.");
            if (tx.Get<Student>(number).Balance < bike.Rate)
                throw new InvalidOperationException("Insufficient credit.");
            tx.Insert(new Ride { Owner = number, BikeCode = bike.Code, Origin = bike.Station,
                Rate = bike.Rate, Start = DateTimeOffset.UtcNow.ToUnixTimeSeconds() });
        });
    }

    public async Task FinishAsync(int id, string station, string number)
    {
        var db = await OpenAsync();
        await db.RunInTransactionAsync(tx =>
        {
            var ride = tx.Get<Ride>(id);
            if (ride.Owner != number || ride.End != null) throw new InvalidOperationException("Already returned.");
            ride.End = Math.Max(ride.Start, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            ride.Destination = station;
            var account = tx.Get<Student>(number);
            account.Balance -= ride.Cost(ride.End.Value);
            tx.Update(account);
            tx.Update(ride);
            tx.InsertOrReplace(new Parking { BikeCode = ride.BikeCode, Station = station });
        });
    }

    public async Task DeleteAsync(int id, string number)
    {
        var db = await OpenAsync();
        await db.ExecuteAsync("DELETE FROM Ride WHERE Id = ? AND [End] IS NOT NULL AND Owner = ?", id, number);
    }

    public async Task<List<QuizAttempt>> ResultsAsync(string number) =>
        await (await OpenAsync()).Table<QuizAttempt>().Where(a => a.Owner == number)
            .OrderByDescending(a => a.Completed).ToListAsync();

    public async Task SaveQuizAsync(string number, string token, int score)
    {
        if (score is < 0 or > 10) throw new ArgumentOutOfRangeException(nameof(score));
        var db = await OpenAsync();
        // A repeated save after a lost response must not create another attempt.
        await db.RunInTransactionAsync(tx =>
        {
            if (tx.Find<QuizAttempt>(token) != null) return;
            var account = tx.Get<Student>(number);
            bool alreadyPaid = tx.Table<QuizAttempt>()
                .Where(a => a.Owner == number && a.Credit > 0).Count() > 0;
            int bonus = score >= SafetyQuiz.Pass && !alreadyPaid ? SafetyQuiz.Bonus : 0;
            if (bonus > 0)
            {
                account.Balance += bonus;
                tx.Update(account);
            }
            tx.Insert(new QuizAttempt { Owner = number, Token = token, Score = score,
                Credit = bonus, Completed = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() });
        });
    }
}
