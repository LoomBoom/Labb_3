using Labb_3.Command;
using Labb_3.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using Path = System.IO.Path;

namespace Labb_3.ViewModels;

internal class MainWindowViewModel : ViewModelBase
{

    //Public properties
    public ObservableCollection<QuestionPackViewModel> QuestionPacks { get; set; } = new();
    public PlayerViewModel? PlayerViewModel { get; }
    public ConfigurationViewModel? ConfigurationViewModel { get; }
    public string JsonSavedDataPath { get; set; }

    //Fields and properties with notify
    private bool _canExit;
    public bool CanExit
    {
        get => _canExit;
        set
        {
            _canExit = value;
            RaisePropertyChanged();
        }
    }

    private bool _canDeleteQuestionPack;
    public bool CanDeleteQuestionPack
    {
        get => _canDeleteQuestionPack;
        set
        {
            _canDeleteQuestionPack = value;
            RaisePropertyChanged();
        }
    }

    private bool _isFullscreen;
    public bool IsFullscreen
    {
        get => _isFullscreen;
        set
        {
            _isFullscreen = value;
            RaisePropertyChanged();
        }
    }

    private QuestionPackViewModel? _activeQuestionPack;
    public QuestionPackViewModel? ActiveQuestionPack
    {
        get => _activeQuestionPack;
        set
        {
            _activeQuestionPack = value;
            RaisePropertyChanged();
            ConfigurationViewModel?.RaisePropertyChanged();
        }
    }

    private QuestionPackViewModel? _newQuestionPack;
    public QuestionPackViewModel? NewQuestionPack
    {
        get => _newQuestionPack;
        set
        {
            _newQuestionPack = value;
            RaisePropertyChanged();
        }
    }

    private QuestionPackViewModel? _selectedQuestionPack;
    public QuestionPackViewModel? SelectedQuestionPack
    {
        get => _selectedQuestionPack;
        set
        {
            _selectedQuestionPack = value;
            RaisePropertyChanged();
        }
    }

    //Events and Commands
    public event EventHandler DialogClosed;
    public event EventHandler QuestionPackDeleted;
    public event EventHandler<bool> ExitRequested;
    public event EventHandler OpenNewQuestionPackDialog;
    public event EventHandler<bool> ToggleFullScreen;

    public DelegateCommand CloseDialogCommand { get; }
    public DelegateCommand CreateNewQuestionPackCommand { get; }
    public DelegateCommand DeleteQuestionPackCommand { get; }
    public DelegateCommand ExitCommand { get; }
    public DelegateCommand OpenDialogCommand { get; }
    public DelegateCommand SaveOnShortcutCommand { get; }
    public DelegateCommand SelectActiveQuestionPackCommand { get; }
    public DelegateCommand ToggleFullScreenCommand { get; }


    public MainWindowViewModel()
    {
        CanExit = false;
        CanDeleteQuestionPack = true;
        IsFullscreen = false;
        JsonSavedDataPath = GetFilePath();
        InitializeDataAsync();

        ExitCommand = new DelegateCommand(ExitGame);
        ToggleFullScreenCommand = new DelegateCommand(FullScreenToggle);
        ConfigurationViewModel = new ConfigurationViewModel(this);
        PlayerViewModel = new PlayerViewModel(this);
        CloseDialogCommand = new DelegateCommand(CloseQuestionPackDialog);
        OpenDialogCommand = new DelegateCommand(OpenQuestionPackDialog);
        CreateNewQuestionPackCommand = new DelegateCommand(CreateNewQuestionPack);
        DeleteQuestionPackCommand = new DelegateCommand(RequestDeleteQuestionPack, IsDeleteQuestionPackEnable);
        SaveOnShortcutCommand = new DelegateCommand(SaveOnShortcut);
        SelectActiveQuestionPackCommand = new DelegateCommand(SelectActiveQuestionPack);
    }

    //UI Functions
    private async void ExitGame(object? obj)
    {
        await SaveToJsonAsync();

        CanExit = true;
        ExitRequested?.Invoke(this, _canExit);
    }

    private void FullScreenToggle(object? obj)
    {
        IsFullscreen = !IsFullscreen;
        ToggleFullScreen?.Invoke(this, _isFullscreen);
    }

    //Dialog and Question Pack Functions
    private void OpenQuestionPackDialog(object? obj)
    {
        NewQuestionPack = new QuestionPackViewModel(new QuestionPack("Name"));
        OpenNewQuestionPackDialog.Invoke(this, EventArgs.Empty);
    }

    private void CloseQuestionPackDialog(object? obj)
    {
        DialogClosed.Invoke(this, EventArgs.Empty);
    }

    private void CreateNewQuestionPack(object? obj)
    {
        if (NewQuestionPack != null)
        {
            QuestionPacks.Add(NewQuestionPack);
            ActiveQuestionPack = NewQuestionPack;

            ConfigurationViewModel.DeleteQuestionCommand.RaiseCanExecuteChanged();
            DeleteQuestionPackCommand.RaiseCanExecuteChanged();
            SaveToJsonAsync();
        }

        DialogClosed.Invoke(this, EventArgs.Empty);
    }

    private void RequestDeleteQuestionPack(object? obj) => QuestionPackDeleted?.Invoke(this, EventArgs.Empty);

    public void DeleteQuestionPack()
    {
        QuestionPacks.Remove(ActiveQuestionPack);
        DeleteQuestionPackCommand.RaiseCanExecuteChanged();

        if (QuestionPacks.Count > 0)
        {
            ActiveQuestionPack = QuestionPacks.FirstOrDefault();
        }
        SaveToJsonAsync();
    }

    private bool IsDeleteQuestionPackEnable(object? obj) => QuestionPacks != null && QuestionPacks.Count > 1;

    private void SelectActiveQuestionPack(object? obj)
    {
        if (obj is QuestionPackViewModel selectedPack)
        {
            SelectedQuestionPack = selectedPack;
            ActiveQuestionPack = SelectedQuestionPack;
            SaveToJsonAsync();
        }
    }

    private string GetFilePath()
    {
        string filePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string directoryFilePath = Path.Combine(filePath, "Labb_3_QuestionPacks");

        if (!Directory.Exists(directoryFilePath))
        {
            Directory.CreateDirectory(directoryFilePath);
        }
        return Path.Combine(directoryFilePath, "Labb_3_QuestionPacks.json");
    }

    private async Task InitializeDataAsync()
    {
        QuestionPacks = new ObservableCollection<QuestionPackViewModel>();

        if (Path.Exists(JsonSavedDataPath))
        {
            await ReadFromJsonAsync();
            ActiveQuestionPack = QuestionPacks?.FirstOrDefault();
        }
        else
        {
            ActiveQuestionPack = new QuestionPackViewModel(new QuestionPack("Default Question Pack"));
            QuestionPacks.Add(ActiveQuestionPack);
        }
    }

    public async Task SaveToJsonAsync()
    {
        var options = new JsonSerializerOptions()
        {
            IncludeFields = true,
            IgnoreReadOnlyProperties = false,
        };

        string jsonString = JsonSerializer.Serialize(QuestionPacks, options);
        await File.WriteAllTextAsync(JsonSavedDataPath, jsonString);
    }

    private async Task ReadFromJsonAsync()
    {
        string jsonString = await File.ReadAllTextAsync(JsonSavedDataPath);
        var questionPack = JsonSerializer.Deserialize<QuestionPack[]>(jsonString);

        foreach (var pack in questionPack)
        {
            QuestionPacks.Add(new QuestionPackViewModel(pack));
        }
    }

    private void SaveOnShortcut(object? obj) => SaveToJsonAsync();
}