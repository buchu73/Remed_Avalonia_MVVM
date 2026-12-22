using AvaloniaApplication_mvvm_template.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AvaloniaApplication_mvvm_template.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public MainViewModel()
    {
        MySetting = 42;
        ChangeGreetingCommand = new RelayCommand(ChangeGreeting, CanChangeGreeting);
        Items = new ObservableCollection<string>
        {
            "Item 1",
            "Item 2",
            "Item 3"
        };
    }

    // Bindable property using MVVM Toolkit
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    // Bindable property with raw dotnet property changed event
    // Datatype handling using MVVM Toolkit
    private int _mySetting;
    public int MySetting
    {
        get { return _mySetting; }
        set 
        {
            SetProperty(ref _mySetting, value);
            // This is the equivalent of the above line using raw dotnet property changed event
            //if (_mySetting != value)
            //{
            //    _mySetting = value;
            //    OnPropertyChanged("MySetting");
            //}
        }
    }

    // Command using MVVM Toolkit
    [RelayCommand(CanExecute = nameof(CanIncrementSetting))]
    public void IncrementSetting()  // Command method
    {
        MySetting++;
    }

    private bool CanIncrementSetting() //Can execute command
    {
        return MySetting < 50;
    }

    // Command with raw dotnet property changed event
    public RelayCommand ChangeGreetingCommand { get; private set; }

    private void ChangeGreeting()
    {
        Greeting = "Hello from Avalonia!";
    }

    private bool CanChangeGreeting()
    {
        return Greeting != "Hello from Avalonia!";
    }

    // How to bind a collection to a control using MVVM Toolkit
    // simple example of a collection property
    public ObservableCollection<string> Items { get; }

    [RelayCommand]
    public void AddItem()
    {
        Items.Add("New Item");
    }

    // complex example with DataTemplate
    public ObservableCollection<Person> People { get; } = new ObservableCollection<Person>
    {
        new Person { Name = "Alice", Age = 30 },
        new Person { Name = "Bob", Age = 25 },
        new Person { Name = "Charlie", Age = 35 }
    };
}
