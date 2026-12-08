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
