# Pedal Campus

Pedal Campus is a CET 301 project built with C# and .NET MAUI. Students can practice renting a campus bike and earn ride credit by completing a cycling safety quiz. The simulation includes six bikes and four stations named after Boğaziçi University campuses: Güney, Kuzey, Hisar and Uçaksavar.

## Run on Windows

1. Install the .NET 10 SDK and Visual Studio 2026 with the **.NET Multi-platform App UI development** workload.
2. Open `Pedal.csproj` in Visual Studio and wait for NuGet to restore the packages.
3. Select the Windows target (`net10.0-windows10.0.19041.0`) and press **Ctrl+F5**.

The project also targets Android. The app creates its SQLite database on first use. No database server is required.

## Try a ride

1. In **Profile**, enter a fictional ten-digit number such as `2020000001` and select **Open profile**. A new profile starts with 100 TL in demo credit.
2. In **Learn**, read the safety notes and take the ten-question quiz. Each answer comes with an explanation. Select **Save result** after the last question. The first score of 8/10 or higher earns 25 TL per profile. You can retake the quiz and review your best score and five most recent results.
3. In **Bikes**, search by station, bike type or code. Select **Rent** on an available bike.
4. In **My ride**, check the elapsed time and estimated fee. Choose a station and select **Confirm return**. Closing the app or switching profiles leaves the ride active.
5. In **History**, review the route and fee. Deleting a history entry leaves the balance and bike location unchanged.

Each started hour costs 20 TL for a city bike, 30 TL for a hybrid or 45 TL for an electric bike. For example, a new profile that earns the quiz reward and returns a city bike within the first hour has **105 TL** left.

## Implementation

- [Views](Views/) contains five XAML pages. They share a [view model](ViewModels/CampusViewModel.cs) that uses CommunityToolkit.Mvvm for property updates and commands.
- [Learning.cs](ViewModels/Learning.cs) manages quiz progress and feedback. [SafetyQuiz.cs](Models/SafetyQuiz.cs) contains the questions and scoring rules.
- [RideStore.cs](Services/RideStore.cs) stores profiles, rides, parking locations and quiz results in SQLite. It saves each quiz result and any credit award in one transaction.

Profiles are local to the device. Anyone who knows a profile number can open it, so use fictional numbers only. The app has no connection to university accounts, payment services or physical bike locks.

## Automated checks

Run this command from the repository root with the .NET 10 SDK:

```sh
dotnet run --project Checks/Check.csproj
```

The checks use a temporary database to test rentals, profile switching, billing, quiz scores, reward limits and persistence. They do not launch the MAUI interface.

## References

- [NHTSA bicycle safety guidance](https://www.nhtsa.gov/road-safety/bicycle-safety) informed the lesson and quiz.
- [AI assistance disclosure](AI-USAGE.md)
