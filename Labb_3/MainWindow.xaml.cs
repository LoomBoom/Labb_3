using Labb_3.Dialogs;
using Labb_3.ViewModels;
using System.Windows;

namespace Labb_3;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _mainWindowViewModel;
    private Window _currentDialog;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _mainWindowViewModel = new MainWindowViewModel();

        _mainWindowViewModel.DialogClosed += HandleCloseDialogRequested;
        _mainWindowViewModel.ConfigurationViewModel.EditPackOptionsRequested += HandleShowOptionsDialogRequested;
        _mainWindowViewModel.QuestionPackDeleted += HandleDeleteQuestionPackRequested;
        _mainWindowViewModel.ExitRequested += HandleExitRequested;
        _mainWindowViewModel.OpenNewQuestionPackDialog += HandleShowNewQuestionPackDialogRequested;
        _mainWindowViewModel.ToggleFullScreen += HandleToggleFullScreenRequested;
    }

    //UI
    public void HandleExitRequested(object? obj, bool canExit)
    {
        if (canExit) Close();
    }
    public void HandleToggleFullScreenRequested(object? sender, bool isFullscreen)
    {
        WindowState = isFullscreen ? WindowState.Maximized : WindowState.Normal;
    }
    //QuestionPack
    public void HandleDeleteQuestionPackRequested(object? sender, EventArgs args)
    {
        MessageBoxResult result = MessageBox.Show($"Are you sure you want to delete \"{_mainWindowViewModel.ActiveQuestionPack.Name}\"?",
           "Delete Question Pack?", MessageBoxButton.YesNo, MessageBoxImage.Warning);

        if (result == MessageBoxResult.Yes)
        {
            _mainWindowViewModel.DeleteQuestionPack();
        }
    }
    //Dialogs
    public void HandleCloseDialogRequested(object? sender, EventArgs args)
    {
        _currentDialog?.Close();
        _currentDialog = null;
    }
    public void HandleShowOptionsDialogRequested(object? sender, EventArgs args)
    {
        var dialog = new PackOptionsDialog();
        ShowDialog(dialog);
    }
    public void HandleShowNewQuestionPackDialogRequested(object? sender, EventArgs args)
    {
        var dialog = new CreateNewPackDialog();
        ShowDialog(dialog);
    }
    public void ShowDialog(Window dialog)
    {
        try
        {
            dialog.DataContext = _mainWindowViewModel;
            dialog.Owner = this;
            _currentDialog = dialog;
            dialog.ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred while opening the dialog box: {ex.Message}");
        }
    }
}