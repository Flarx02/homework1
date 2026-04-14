using System.Text;
using System.Text.Json;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1.Model;

namespace WpfApp1;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        //var personJson = File.ReadAllText("Some path");
        //var person = JsonSerializer.Deserialize<Person>(personJson);

        //FirstName.Text = person.FirstName;
        //LastName.Text = person.LastName;
        //Patronymic.Text = person.Patronymic;
    }

    private void Button_Click_SaveData(object sender, RoutedEventArgs e)
    {
        ErrorFN.Text = string.Empty;
        ErrorLN.Text = string.Empty;
        ErrorP.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(FirstName.Text))
        {
            ErrorFN.Text = "Некорректное имя";
            return;
        }

        if (string.IsNullOrWhiteSpace(LastName.Text))
        {
            ErrorLN.Text = "Некорректная фамилия";
            return;
        }

        var patronymic = Patronymic.Text.Trim();
        if (Patronymic.Text == string.Empty || patronymic.Length > 0)
        {
            //var person = new Person
            //{
            //    FirstName = FirstName.Text,
            //    LastName = LastName.Text,
            //    Patronymic = Patronymic.Text,
            //};

            //File.WriteAllText("Some path", JsonSerializer.Serialize(person));

            //Сохраняю данные
        }
        else if (patronymic == string.Empty)
        {
            ErrorP.Text = "Некорректное отчество";
            return;
        }
    }

    private void CheckBox_Checked(object sender, RoutedEventArgs e)
    {
        if (sender is CheckBox checkBox)
        {
            Patronymic.IsEnabled = true;
        }
    }

    private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
    {
        if (sender is CheckBox checkBox)
        {
            Patronymic.IsEnabled = false;
            Patronymic.Text = string.Empty;
        }
    }
}