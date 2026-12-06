using CommunityToolkit.Mvvm.ComponentModel;

namespace Stage.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    protected ViewModelBase(string title, string description)
    {
        Title = title;
        Description = description;
    }

    public string Title { get; }

    public string Description { get; }

    public bool HasDescription => !string.IsNullOrWhiteSpace(Description);
}
