using CommunityToolkit.Mvvm.ComponentModel;

namespace Stage.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    private bool _isReadOnly;

    protected ViewModelBase(string title, string description)
    {
        Title = title;
        Description = description;
    }

    public string Title { get; }

    public string Description { get; }

    public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

    public bool IsReadOnly
    {
        get => _isReadOnly;
        set
        {
            if (SetProperty(ref _isReadOnly, value))
            {
                OnPropertyChanged(nameof(IsInteractive));
            }
        }
    }

    public virtual bool IsInteractive => !IsReadOnly;
}
