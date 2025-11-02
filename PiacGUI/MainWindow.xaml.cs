using Microsoft.Data.Sqlite;
using Microsoft.Win32;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PiacGUI;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private string connectionString = $"Filename=piacok.db";
    private SqliteConnection connection;
    private List<Piac> dataList = [];

    public MainWindow()
    {

        InitializeComponent();
        connection = new(connectionString);
        connection.Open();
    }
    private void importButton_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new();
        dialog.Filter = "*.csv (CSV fájlok)|*.csv|*.* (Minden fájl)|*.*";
        dialog.RestoreDirectory = true;

        if (dialog.ShowDialog() == true)
        {
            string createText = "CREATE TABLE tipus(id INTEGER PRIMARY KEY AUTOINCREMENT, tipusNev VARCHAR(100))";
            SqliteCommand command = new(createText, connection);
            command.ExecuteNonQuery();

            createText = "CREATE TABLE piac(id INTEGER PRIMARY KEY, nev VARCHAR(200), tipusId INTEGER, telepules VARCHAR(100), irsz CHAR(4), cim VARCHAR(200), FOREIGN KEY(tipusId) REFERENCES tipus(id))";
            command = new(createText, connection);
            command.ExecuteNonQuery();

            Dictionary<string, int> tipusok = [];
            int idCount = 1;
            foreach (var line in File.ReadAllLines(dialog.FileName, Encoding.UTF8).Skip(1))
            {
                string[] parts = line.Split(";");
                string tipusNev = parts[2];
                if (!tipusok.ContainsKey(tipusNev))
                {
                    tipusok.Add(tipusNev, idCount);
                    idCount++;
                    string insertText = $"INSERT INTO tipus(tipusNev) VALUES ('{tipusNev}')";
                    command = new(insertText, connection);
                    command.ExecuteNonQuery();
                }
            }

            foreach (var line in File.ReadAllLines(dialog.FileName, Encoding.UTF8).Skip(1))
            {
                string[] parts = line.Split(";");
                string cim = parts[5] == "" ? "NULL" : $"\"{parts[5]}\"";
                string insertText = $"INSERT INTO piac(id, nev, tipusId, telepules, irsz, cim) VALUES (\"{parts[0]}\",\"{parts[1]}\",\"{tipusok[parts[2]]}\",\"{parts[3]}\",\"{parts[4]}\",{cim})";
                command = new(insertText, connection);
                command.ExecuteNonQuery();
            }

            MessageBox.Show("Adatok sikeresen beolvasva és adatbázis létrehozva!");
        }
    }

    private void ReadFromDatabase()
    {
        string queryText = "SELECT piac.id, nev, tipusNev, telepules, irsz, cim FROM tipus INNER JOIN piac ON tipus.id=piac.tipusId";
        dataList = [];
        SqliteCommand command = new(queryText, connection);
        SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string nev = reader.GetString(1);
            string tipus = reader.GetString(2);
            string telepules = reader.GetString(3);
            string irsz = reader.GetString(4);
            string cim = reader.IsDBNull(5) ? "" : reader.GetString(5);
            dataList.Add(new(id, nev, tipus, telepules, irsz, cim));
        }
        reader.Close();
        resultTable.ItemsSource = dataList;
    }

    private void showTable_Click(object sender, RoutedEventArgs e)
    {
        ReadFromDatabase();
    }

    private void telepulesButton_Click(object sender, RoutedEventArgs e)
    {
        if (telepulesCombo.SelectedItem != null)
        {
            string telepules = telepulesCombo.SelectedItem.ToString();
            var result = dataList.Where(x => x.Telepules == telepules);
            resultTable.ItemsSource = result;
        }
    }

    private void nevButton_Click(object sender, RoutedEventArgs e)
    {
        var result = dataList.Where(x => x.Nev.ToLower().Contains(nevText.Text.ToLower()));
        resultTable.ItemsSource = result;
    }

    private void tipusButton_Click(object sender, RoutedEventArgs e)
    {
        List<Stat> statok = [];
        foreach (var group in dataList.GroupBy(x => x.Tipus))
        {
            statok.Add(new(group.Key, group.Count()));
        }
        resultTable.ItemsSource = statok;
    }

    private void resetButton_Click(object sender, RoutedEventArgs e)
    {
        ReadFromDatabase();
    }

    private void deleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (resultTable.SelectedItem is Piac selected)
        {
            string deleteText = $"DELETE FROM piac WHERE id={selected.Id}";
            SqliteCommand command = new(deleteText, connection);
            command.ExecuteNonQuery();
            MessageBox.Show($"{selected.Nev} törölve az adatbázisból!");
            ReadFromDatabase();
        }
    }

    private void fillTelepulesCombo_Click(object sender, RoutedEventArgs e)
    {
        telepulesCombo.Items.Clear();
        var telepulesek = dataList.Select(x => x.Telepules).Distinct().OrderBy(x => x);
        foreach (var t in telepulesek)
        {
            telepulesCombo.Items.Add(t);
        }
    }

    class Stat
    {
        public Stat(string tipus, int db)
        {
            Tipus = tipus;
            Darab = db;
        }

        public string Tipus { get; set; }
        public int Darab { get; set; }
    }
}
