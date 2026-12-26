using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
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

        RefreshAll();
    }

    private void RefreshAll()
    {
        using var db = new AppDbContext();
        var quests = db.Quests.ToList();
        var teams = db.Teams.ToList();
        var sessions = db.Sessions
            .Include(s => s.Quest)
            .Include(s => s.Team)
            .ToList();

        QuestsList.ItemsSource = quests;
        TeamsList.ItemsSource = teams;
        SessionsList.ItemsSource = sessions;

        SessionQuestCombo.ItemsSource = quests;
        SessionTeamCombo.ItemsSource = teams;

        if (TeamsList.SelectedItem is Team selectedTeam)
        {
            TeamSessionsList.ItemsSource = sessions
                .Where(s => s.TeamId == selectedTeam.Id)
                .ToList();
        }
        else
        {
            TeamSessionsList.ItemsSource = null;
        }
    }

    // ================= КВЕСТЫ =================

    private void QuestsList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (QuestsList.SelectedItem is not Quest q)
        {
            QuestsMessageText.Text = "";
            return;
        }

        QuestTitleBox.Text = q.Title;
        QuestFearBox.Text = q.FearLevel.ToString();
        QuestDurationBox.Text = q.DurationMinutes.ToString();
        QuestActiveCheck.IsChecked = q.IsActive;
    }

    private void AddQuest_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(QuestTitleBox.Text))
        {
            QuestsMessageText.Text = "Ошибка: введите название квеста.";
            return;
        }
        if (!int.TryParse(QuestFearBox.Text, out var fear) || fear < 1 || fear > 5)
        {
            QuestsMessageText.Text = "Ошибка: уровень страха должен быть числом от 1 до 5.";
            return;
        }
        if (!int.TryParse(QuestDurationBox.Text, out var duration) || duration <= 0)
        {
            QuestsMessageText.Text = "Ошибка: длительность должна быть положительным числом.";
            return;
        }

        try
        {
            using var db = new AppDbContext();
            db.Quests.Add(new Quest
            {
                Title = QuestTitleBox.Text.Trim(),
                FearLevel = fear,
                DurationMinutes = duration,
                IsActive = QuestActiveCheck.IsChecked == true
            });
            db.SaveChanges();
            QuestsMessageText.Text = "Квест добавлен.";
            RefreshAll();
        }
        catch (Exception ex)
        {
            QuestsMessageText.Text = "Ошибка БД: " + ex.Message;
        }
    }

    private void SaveQuest_Click(object? sender, RoutedEventArgs e)
    {
        if (QuestsList.SelectedItem is not Quest selected)
        {
            QuestsMessageText.Text = "Ошибка: выберите квест в списке.";
            return;
        }
        if (string.IsNullOrWhiteSpace(QuestTitleBox.Text))
        {
            QuestsMessageText.Text = "Ошибка: введите название квеста.";
            return;
        }
        if (!int.TryParse(QuestFearBox.Text, out var fear) || fear < 1 || fear > 5)
        {
            QuestsMessageText.Text = "Ошибка: уровень страха должен быть числом от 1 до 5.";
            return;
        }
        if (!int.TryParse(QuestDurationBox.Text, out var duration) || duration <= 0)
        {
            QuestsMessageText.Text = "Ошибка: длительность должна быть положительным числом.";
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var entity = db.Quests.Find(selected.Id);
            if (entity == null)
            {
                QuestsMessageText.Text = "Ошибка: квест не найден в базе.";
                return;
            }

            entity.Title = QuestTitleBox.Text.Trim();
            entity.FearLevel = fear;
            entity.DurationMinutes = duration;
            entity.IsActive = QuestActiveCheck.IsChecked == true;
            db.SaveChanges();
            QuestsMessageText.Text = "Изменения сохранены.";
            RefreshAll();
        }
        catch (Exception ex)
        {
            QuestsMessageText.Text = "Ошибка БД: " + ex.Message;
        }
    }

    private void DeleteQuest_Click(object? sender, RoutedEventArgs e)
    {
        if (QuestsList.SelectedItem is not Quest selected)
        {
            QuestsMessageText.Text = "Ошибка: выберите квест для удаления.";
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var entity = db.Quests.Find(selected.Id);
            if (entity != null)
            {
                db.Quests.Remove(entity);
                db.SaveChanges();
            }

            QuestsMessageText.Text = "Квест удалён (вместе с его сеансами).";
            RefreshAll();
        }
        catch (Exception ex)
        {
            QuestsMessageText.Text = "Ошибка БД: " + ex.Message;
        }
    }

    // ================= КОМАНДЫ =================

    private void TeamsList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (TeamsList.SelectedItem is not Team team)
        {
            TeamSessionsList.ItemsSource = null;
            TeamsMessageText.Text = "";
            return;
        }

        TeamCaptainBox.Text = team.CaptainName;
        TeamPhoneBox.Text = team.Phone ?? "";
        TeamMembersBox.Text = team.MembersCount.ToString();
        TeamVeteranCheck.IsChecked = team.IsVeteran;

        using var db = new AppDbContext();
        TeamSessionsList.ItemsSource = db.Sessions
            .Include(s => s.Quest)
            .Include(s => s.Team)
            .Where(s => s.TeamId == team.Id)
            .ToList();
    }

    private void AddTeam_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TeamCaptainBox.Text))
        {
            TeamsMessageText.Text = "Ошибка: введите имя капитана.";
            return;
        }
        if (!int.TryParse(TeamMembersBox.Text, out var members) || members <= 0)
        {
            TeamsMessageText.Text = "Ошибка: количество участников должно быть положительным числом.";
            return;
        }

        try
        {
            using var db = new AppDbContext();
            db.Teams.Add(new Team
            {
                CaptainName = TeamCaptainBox.Text.Trim(),
                Phone = string.IsNullOrWhiteSpace(TeamPhoneBox.Text) ? null : TeamPhoneBox.Text.Trim(),
                MembersCount = members,
                IsVeteran = TeamVeteranCheck.IsChecked == true
            });
            db.SaveChanges();
            TeamsMessageText.Text = "Команда добавлена.";
            RefreshAll();
        }
        catch (Exception ex)
        {
            TeamsMessageText.Text = "Ошибка БД: " + ex.Message;
        }
    }

    private void SaveTeam_Click(object? sender, RoutedEventArgs e)
    {
        if (TeamsList.SelectedItem is not Team selected)
        {
            TeamsMessageText.Text = "Ошибка: выберите команду в списке.";
            return;
        }
        if (string.IsNullOrWhiteSpace(TeamCaptainBox.Text))
        {
            TeamsMessageText.Text = "Ошибка: введите имя капитана.";
            return;
        }
        if (!int.TryParse(TeamMembersBox.Text, out var members) || members <= 0)
        {
            TeamsMessageText.Text = "Ошибка: количество участников должно быть положительным числом.";
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var entity = db.Teams.Find(selected.Id);
            if (entity == null)
            {
                TeamsMessageText.Text = "Ошибка: команда не найдена в базе.";
                return;
            }

            entity.CaptainName = TeamCaptainBox.Text.Trim();
            entity.Phone = string.IsNullOrWhiteSpace(TeamPhoneBox.Text) ? null : TeamPhoneBox.Text.Trim();
            entity.MembersCount = members;
            entity.IsVeteran = TeamVeteranCheck.IsChecked == true;
            db.SaveChanges();
            TeamsMessageText.Text = "Изменения сохранены.";
            RefreshAll();
        }
        catch (Exception ex)
        {
            TeamsMessageText.Text = "Ошибка БД: " + ex.Message;
        }
    }

    private void DeleteTeam_Click(object? sender, RoutedEventArgs e)
    {
        if (TeamsList.SelectedItem is not Team selected)
        {
            TeamsMessageText.Text = "Ошибка: выберите команду для удаления.";
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var entity = db.Teams.Find(selected.Id);
            if (entity != null)
            {
                db.Teams.Remove(entity);
                db.SaveChanges();
            }

            TeamsMessageText.Text = "Команда удалена (вместе с её сеансами).";
            RefreshAll();
        }
        catch (Exception ex)
        {
            TeamsMessageText.Text = "Ошибка БД: " + ex.Message;
        }
    }

    // ================= СЕАНСЫ =================

    private void SessionsList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (SessionsList.SelectedItem is not Session s)
        {
            SessionsMessageText.Text = "";
            return;
        }

        SessionQuestCombo.SelectedItem = (SessionQuestCombo.ItemsSource as System.Collections.IEnumerable)?
            .OfType<Quest>()
            .FirstOrDefault(q => q.Id == s.QuestId);

        SessionTeamCombo.SelectedItem = (SessionTeamCombo.ItemsSource as System.Collections.IEnumerable)?
            .OfType<Team>()
            .FirstOrDefault(t => t.Id == s.TeamId);

        SessionDatePicker.SelectedDate = s.StartDate;
        SessionPriceBox.Text = s.TotalPrice.ToString();
        SessionCompletedCheck.IsChecked = s.IsCompleted;
    }

    private void AddSession_Click(object? sender, RoutedEventArgs e)
    {
        if (SessionQuestCombo.SelectedItem is not Quest quest)
        {
            SessionsMessageText.Text = "Ошибка: выберите квест.";
            return;
        }
        if (SessionTeamCombo.SelectedItem is not Team team)
        {
            SessionsMessageText.Text = "Ошибка: выберите команду.";
            return;
        }
        if (SessionDatePicker.SelectedDate is null)
        {
            SessionsMessageText.Text = "Ошибка: выберите дату начала.";
            return;
        }
        if (!int.TryParse(SessionPriceBox.Text, out var price) || price <= 0)
        {
            SessionsMessageText.Text = "Ошибка: стоимость должна быть положительным числом.";
            return;
        }

        try
        {
            using var db = new AppDbContext();
            db.Sessions.Add(new Session
            {
                QuestId = quest.Id,
                TeamId = team.Id,
                StartDate = SessionDatePicker.SelectedDate.Value.Date,
                TotalPrice = price,
                IsCompleted = SessionCompletedCheck.IsChecked == true
            });
            db.SaveChanges();
            SessionsMessageText.Text = "Сеанс добавлен.";
            RefreshAll();
        }
        catch (Exception ex)
        {
            SessionsMessageText.Text = "Ошибка БД: " + ex.Message;
        }
    }

    private void SaveSession_Click(object? sender, RoutedEventArgs e)
    {
        if (SessionsList.SelectedItem is not Session selected)
        {
            SessionsMessageText.Text = "Ошибка: выберите сеанс в списке.";
            return;
        }
        if (SessionQuestCombo.SelectedItem is not Quest quest)
        {
            SessionsMessageText.Text = "Ошибка: выберите квест.";
            return;
        }
        if (SessionTeamCombo.SelectedItem is not Team team)
        {
            SessionsMessageText.Text = "Ошибка: выберите команду.";
            return;
        }
        if (SessionDatePicker.SelectedDate is null)
        {
            SessionsMessageText.Text = "Ошибка: выберите дату начала.";
            return;
        }
        if (!int.TryParse(SessionPriceBox.Text, out var price) || price <= 0)
        {
            SessionsMessageText.Text = "Ошибка: стоимость должна быть положительным числом.";
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var entity = db.Sessions.Find(selected.Id);
            if (entity == null)
            {
                SessionsMessageText.Text = "Ошибка: сеанс не найден в базе.";
                return;
            }

            entity.QuestId = quest.Id;
            entity.TeamId = team.Id;
            entity.StartDate = SessionDatePicker.SelectedDate.Value.Date;
            entity.TotalPrice = price;
            entity.IsCompleted = SessionCompletedCheck.IsChecked == true;
            db.SaveChanges();
            SessionsMessageText.Text = "Изменения сохранены.";
            RefreshAll();
        }
        catch (Exception ex)
        {
            SessionsMessageText.Text = "Ошибка БД: " + ex.Message;
        }
    }

    private void DeleteSession_Click(object? sender, RoutedEventArgs e)
    {
        if (SessionsList.SelectedItem is not Session selected)
        {
            SessionsMessageText.Text = "Ошибка: выберите сеанс для удаления.";
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var entity = db.Sessions.Find(selected.Id);
            if (entity != null)
            {
                db.Sessions.Remove(entity);
                db.SaveChanges();
            }

            SessionsMessageText.Text = "Сеанс удалён.";
            RefreshAll();
        }
        catch (Exception ex)
        {
            SessionsMessageText.Text = "Ошибка БД: " + ex.Message;
        }
    }
}