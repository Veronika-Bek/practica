using System.Linq;
using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using QuestHouse.Data;

namespace VeronikaApp.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();

        using (var db = new AppDbContext())
        {
            db.Database.EnsureCreated();
            DbSeed.Seed(db);
        }

        LoadQuests();
        LoadTeams();
        LoadSessions();
    }

    private void LoadQuests()
    {
        using var db = new AppDbContext();
        QuestsList.ItemsSource = db.Quests.ToList();
    }

    private void LoadTeams()
    {
        using var db = new AppDbContext();
        TeamsList.ItemsSource = db.Teams.ToList();
    }

    private void LoadSessions()
    {
        using var db = new AppDbContext();
        SessionsList.ItemsSource = db.Sessions
            .Include(s => s.Quest)
            .Include(s => s.Team)
            .ToList();
    }

    private void TeamsList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (TeamsList.SelectedItem is not Team team)
            return;

        using var db = new AppDbContext();
        TeamSessionsList.ItemsSource = db.Sessions
            .Include(s => s.Quest)
            .Include(s => s.Team)
            .Where(s => s.TeamId == team.Id)
            .ToList();
    }
}