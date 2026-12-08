Структура каталогу 


├── README.md # Відповіді на п. 1 і п. 2 + опис п. 3
└── ContactsApp/ # Код
    ├── ContactsApp.csproj
    ├── App.xaml
    ├── App.xaml.cs
    ├── MainWindow.xaml
    └── MainWindow.xaml.cs

1. CRUD це базова модель роботи з даними, яка об’єднує чотири фундаментальні операції: Create, Read, Update, Delete. Вона застосовуэться в SQL реляцiйнiй базi даних 

2. Причина проблеми Автоматична властивість public string Name { get; set; } не сповіщає систему прив’язок WPF (Binding) про те, що її значення змінилося з коду. Коли код у ViewModel або команді змінює Name, інтерфейс про це «не дізнається» і залишає старий текст у TextBox.

3. Виправлений фрагмент (з INotifyPropertyChanged)

using System.ComponentModel;
using System.Runtime.CompilerServices;

public class ContactViewModel : INotifyPropertyChanged
{
    private string _name = string.Empty;

    public string Name
    {
        get => _name;
        set
        {
            if (_name != value)
            {
                _name = value;
                OnPropertyChanged(); // Сповіщає WPF про зміну властивості Name
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

У XAML прив’язка має вказувати на цю властивість (для TextBox.Text режим TwoWay діє за замовчуванням):

<TextBox Text="{Binding Name, UpdateSourceTrigger=PropertyChanged}" />

3. 

початкові дані (string Name, string Phone) завантажуються у ListBox;

пошук за частиною імені виконується з ігноруванням регістру (StringComparison.OrdinalIgnoreCase);

при виборі контакту відображається телефон, а якщо вибір порожній (null) — Label очищується без помилок.

MainWindow.xaml

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ContactsApp;

public partial class MainWindow : Window
{
    private readonly List<(string Name, string Phone)> _allContacts;

    public MainWindow()
    {
        InitializeComponent();

        var contacts = new (string Name, string Phone)[]
        {
            ("Олена", "0501112233"),
            ("Ігор", "0671112233")
        };

        _allContacts = contacts.ToList();
        ApplyFilter(string.Empty);
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        string query = SearchTextBox.Text.Trim();
        ApplyFilter(query);
    }

    private void ApplyFilter(string query)
    {
        var filtered = string.IsNullOrEmpty(query)
            ? _allContacts
            : _allContacts
                .Where(c => c.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();

        ContactsListBox.ItemsSource = filtered;

        // Якщо поточний вибір більше не входить у відфільтрований список або порожній
        if (ContactsListBox.SelectedItem == null)
        {
            SelectedPhoneLabel.Content = string.Empty;
        }
    }

    private void ContactsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ContactsListBox.SelectedItem is (string _, string phone))
        {
            SelectedPhoneLabel.Content = phone;
        }
        else
        {
            SelectedPhoneLabel.Content = string.Empty;
        }
    }
}

MainWindow.xaml.cs

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ContactsApp;

public partial class MainWindow : Window
{
    private readonly List<(string Name, string Phone)> _allContacts;

    public MainWindow()
    {
        InitializeComponent();

        var contacts = new (string Name, string Phone)[]
        {
            ("Олена", "0501112233"),
            ("Ігор", "0671112233")
        };

        _allContacts = contacts.ToList();
        ApplyFilter(string.Empty);
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        string query = SearchTextBox.Text.Trim();
        ApplyFilter(query);
    }

    private void ApplyFilter(string query)
    {
        var filtered = string.IsNullOrEmpty(query)
            ? _allContacts
            : _allContacts
                .Where(c => c.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();

        ContactsListBox.ItemsSource = filtered;

        // Якщо поточний вибір більше не входить у відфільтрований список або порожній
        if (ContactsListBox.SelectedItem == null)
        {
            SelectedPhoneLabel.Content = string.Empty;
        }
    }

    private void ContactsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ContactsListBox.SelectedItem is (string _, string phone))
        {
            SelectedPhoneLabel.Content = phone;
        }
        else
        {
            SelectedPhoneLabel.Content = string.Empty;
        }
    }
}
