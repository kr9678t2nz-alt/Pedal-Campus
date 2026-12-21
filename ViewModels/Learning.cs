using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pedal.Models;

namespace Pedal.ViewModels;

public partial class CampusViewModel
{
    [ObservableProperty] private string feedback = "";
    [ObservableProperty] private string question = "";
    [ObservableProperty] private string first = "";
    [ObservableProperty] private string second = "";
    [ObservableProperty] private string stepText = "";
    [ObservableProperty] private string nextText = "";
    [ObservableProperty] private string report = "";
    [ObservableProperty] private string results = "";
    [ObservableProperty] private string reward = "";
    [ObservableProperty] private double progress;
    [ObservableProperty] private bool inQuiz;
    [ObservableProperty] private bool choosing;
    [ObservableProperty] private bool answered;
    [ObservableProperty] private bool showStart = true;
    private SafetyQuestion[] round = [];
    private int index, points;
    private string token = "";

    private void ResetQuiz()
    {
        round = [];
        InQuiz = Choosing = Answered = false;
        ShowStart = true;
        Report = Results = Feedback = Reward = "";
    }

    private async Task LoadScoresAsync()
    {
        var scores = await store.ResultsAsync(User);
        Results = scores.Count == 0 ? "No attempts yet." :
            $"Best: {scores.Max(a => a.Score)*10}%   ·   Attempts: {scores.Count}\n" +
            string.Join("\n", scores.Take(5).Select(a => a.Summary));
        Reward = scores.Any(a => a.Credit > 0) ? "Reward claimed. Practice as often as you like." :
            "Score 8/10 to earn 25 demo TL once per profile.";
    }

    [RelayCommand] private void StartQuiz()
    {
        if (!SignedIn || Busy || InQuiz) return;
        token = Guid.NewGuid().ToString();
        round = SafetyQuiz.NewRound();
        index = points = 0;
        Report = "";
        ShowStart = false;
        InQuiz = true;
        Present();
    }

    private void Present()
    {
        var q = round[index];
        Question = q.Prompt;
        bool swap = Random.Shared.Next(2) == 1;
        First = swap ? q.Other : q.Correct;
        Second = swap ? q.Correct : q.Other;
        StepText = $"Question {index+1} of {round.Length}    ·    {points} correct";
        Progress = (double)index / round.Length;
        Feedback = "";
        Answered = false;
        Choosing = true;
    }

    [RelayCommand] private void Answer(string choice)
    {
        if (!Choosing || choice is not ("A" or "B")) return;
        Choosing = false;
        var q = round[index];
        bool right = (choice == "A" ? First : Second) == q.Correct;
        if (right) points++;
        Feedback = (right ? "Correct. " : $"Answer: {q.Correct}. ") + q.Why;
        Progress = (index+1d) / round.Length;
        StepText = $"Question {index+1} of {round.Length}    ·    {points} correct";
        NextText = index+1 == round.Length ? "Save result" : "Next question";
        Answered = true;
    }

    [RelayCommand] private async Task NextAsync()
    {
        if (!Answered || Busy || !SignedIn) return;
        if (index+1 < round.Length)
        {
            index++;
            Present();
            return;
        }
        Busy = true;
        try
        {
            await store.SaveQuizAsync(User, token, points);
            Balance = (await store.AccountAsync(User)).Balance;
            var saved = (await store.ResultsAsync(User)).Single(a => a.Token == token);
            await LoadScoresAsync();
            Report = $"{points}/10   ·   {points*10}%   ·   " +
                (points < SafetyQuiz.Pass ? "Try again" : "Passed") +
                (saved.Credit > 0 ? $"\n+25 demo TL   ·   Balance {Balance} TL" : "");
            InQuiz = Answered = false;
            ShowStart = true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            Feedback = "Could not confirm your result. Tap Save result again.";
        }
        finally { Busy = false; }
    }
}
