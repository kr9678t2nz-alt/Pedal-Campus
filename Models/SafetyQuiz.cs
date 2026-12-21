using SQLite;
namespace Pedal.Models;

public class QuizAttempt
{
    [PrimaryKey] public string Token { get; set; } = "";
    [Indexed] public string Owner { get; set; } = "";
    public int Score { get; set; }
    public long Completed { get; set; }
    public int Credit { get; set; }
    [Ignore] public string Summary =>
        $"{DateTimeOffset.FromUnixTimeMilliseconds(Completed).LocalDateTime:dd MMM HH:mm}    ·    {Score}/10    ·    {Score*10}%" +
        (Credit > 0 ? $"    +{Credit} TL" : "");
}

public record SafetyQuestion(string Prompt, string Correct, string Other, string Why);

public static class SafetyQuiz
{
    public const int Pass = 8;
    public const int Bonus = 25;
    public static SafetyQuestion[] NewRound()
    {
        SafetyQuestion[] items = [
            new("A brake fails at the station. What should you do?", "Report the fault and choose another bike", "Rely on the remaining brake", "Both brakes must work before you start."),
            new("Your helmet slides over your eyes. What comes first?", "Adjust the fit before riding", "Tighten it at the next stop", "A helmet needs to stay securely in place without obscuring your view."),
            new("Two routes take about the same time. Which is preferable?", "A quiet bike path", "A busy road with fast traffic", "Less contact with motor traffic reduces exposure to collisions."),
            new("Which lights help drivers see you at night?", "White front and red rear", "Red front and white rear", "The direction of the lights helps others tell which way you are travelling."),
            new("A message arrives while riding. When should you read it?", "After stopping somewhere safe", "While coasting on a straight path", "Reading a screen draws attention away from hazards."),
            new("You need to turn. How can you make your plan clear?", "Check behind and signal before the turn", "Signal after starting the turn", "Advance signals give others time to respond. Check that the way is clear."),
            new("How should you carry a small bag?", "Secure it on the rear rack", "Hang it from one handlebar", "Loose loads on the handlebar can interfere with steering."),
            new("Your shoelace hangs near the chain. What should you do?", "Tie and tuck it before starting", "Keep the loose end on the outside", "Loose laces can catch in moving parts."),
            new("You approach a line of parked cars. What should you anticipate?", "A door may suddenly open", "All doors will stay closed", "Allow space so that an opening door does not block your path."),
            new("The bike feels too large to control. What is the best choice?", "Choose a bike that fits you", "Use it only for a short ride", "Proper fit helps you steer and stop safely even on short trips.")
        ];
        Random.Shared.Shuffle(items);
        return items;
    }
}
