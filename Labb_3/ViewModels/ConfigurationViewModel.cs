using Labb_3.Command;
using Labb_3.Models;

namespace Labb_3.ViewModels;

internal class ConfigurationViewModel : ViewModelBase
{
    private readonly MainWindowViewModel? _mainWindowViewModel;
    public QuestionPackViewModel? ActiveQuestionPack { get => _mainWindowViewModel.ActiveQuestionPack; }

    private bool _canDeleteQuestion;
    public bool CanDeleteQuestion
    {
        get => _canDeleteQuestion;
        set
        {
            _canDeleteQuestion = value;
            RaisePropertyChanged();
        }
    }

    private bool _isConfigurationModeVisible;
    public bool IsConfigurationModeVisible
    {
        get => _isConfigurationModeVisible;
        set
        {
            _isConfigurationModeVisible = value;
            RaisePropertyChanged();
        }
    }

    private Question? _selectedQuestion;
    public Question? SelectedQuestion
    {
        get => _selectedQuestion;
        set
        {
            _selectedQuestion = value;
            DeleteQuestionCommand.RaiseCanExecuteChanged();
            RaisePropertyChanged();
            ChangeTextVisibility();
        }
    }

    private bool _textVisibility;
    public bool TextVisibility
    {
        get => _textVisibility;
        set
        {
            _textVisibility = value;
            RaisePropertyChanged();
        }
    }

    public event EventHandler EditPackOptionsRequested;

    public DelegateCommand AddQuestionCommand { get; }
    public DelegateCommand DeleteQuestionCommand { get; }
    public DelegateCommand EditPackOptionsCommand { get; }
    public DelegateCommand SwitchToConfigurationModeCommand { get; }

    public ConfigurationViewModel(MainWindowViewModel? mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        CanDeleteQuestion = false;
        IsConfigurationModeVisible = true;

        AddQuestionCommand = new DelegateCommand(AddQuestion, IsAddQuestionEnable);
        DeleteQuestionCommand = new DelegateCommand(DeleteQuestion, IsDeleteQuestionEnable);
        EditPackOptionsCommand = new DelegateCommand(EditPackOptions, IsEditPackOptionsEnable);
        SwitchToConfigurationModeCommand = new DelegateCommand(StartConfigurationMode, IsStartConfigurationModeEnable);

        SelectedQuestion = ActiveQuestionPack?.Questions.FirstOrDefault();
        TextVisibility = ActiveQuestionPack?.Questions.Count > 0;
    }

    private void AddQuestion(object? obj)
    {
        ActiveQuestionPack?.Questions.Add(new Question("New Question", string.Empty, string.Empty, string.Empty, string.Empty));

        SelectedQuestion = (ActiveQuestionPack?.Questions.Count > 0)
            ? ActiveQuestionPack?.Questions.Last()
            : ActiveQuestionPack?.Questions.FirstOrDefault();

        UpdateCommandStates();
        ChangeTextVisibility();
        _mainWindowViewModel.SaveToJsonAsync();
    }
    private bool IsAddQuestionEnable(object? obj) => IsConfigurationModeVisible;
    private void DeleteQuestion(object? obj)
    {
        ActiveQuestionPack?.Questions.Remove(SelectedQuestion);
        UpdateCommandStates();
        ChangeTextVisibility();
        _mainWindowViewModel.SaveToJsonAsync();
    }
    private bool IsDeleteQuestionEnable(object? obj)
        => IsConfigurationModeVisible && SelectedQuestion != null && (CanDeleteQuestion = (ActiveQuestionPack != null && ActiveQuestionPack?.Questions.Count > 0));
    private void EditPackOptions(object? obj)
    {
        EditPackOptionsRequested.Invoke(this, EventArgs.Empty);
        _mainWindowViewModel.SaveToJsonAsync();
    }
    private bool IsEditPackOptionsEnable(object? obj) => IsConfigurationModeVisible;
    private void ChangeTextVisibility()
        => TextVisibility = ActiveQuestionPack?.Questions.Count > 0 && SelectedQuestion != null;

    private void StartConfigurationMode(object? obj)
    {
        _mainWindowViewModel.PlayerViewModel._timer.Stop();

        IsConfigurationModeVisible = true;
        _mainWindowViewModel.PlayerViewModel.IsPlayerModeVisible = false;
        _mainWindowViewModel.PlayerViewModel.IsResultModeVisible = false;
        UpdateCommandStates();
    }

    private bool IsStartConfigurationModeEnable(object? obj) => IsConfigurationModeVisible ? false : true;

    private void UpdateCommandStates()
    {
        AddQuestionCommand.RaiseCanExecuteChanged();
        DeleteQuestionCommand.RaiseCanExecuteChanged();
        EditPackOptionsCommand.RaiseCanExecuteChanged();
        _mainWindowViewModel.PlayerViewModel.SwitchToPlayModeCommand.RaiseCanExecuteChanged();
    }
}
