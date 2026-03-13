using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace DisciplineTracker
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Discipline> _disciplines;
        private ObservableCollection<Discipline> _allDisciplines;
        private string _filePath = "disciplines.json";

        public MainWindow()
        {
            InitializeComponent();
            _allDisciplines = new ObservableCollection<Discipline>();
            _disciplines = new ObservableCollection<Discipline>();
            lstDisciplines.ItemsSource = _disciplines;

            LoadData();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDisciplineName.Text))
            {
                MessageBox.Show("Введите название дисциплины!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool status = cmbStatus.SelectedIndex == 1;

            var discipline = new Discipline
            {
                Name = txtDisciplineName.Text.Trim(),
                Status = status
            };

            _allDisciplines.Add(discipline);
            ApplyFilter();

            txtDisciplineName.Clear();
            cmbStatus.SelectedIndex = 0;

            SaveData();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (lstDisciplines.SelectedItem is Discipline selectedDiscipline)
            {
                _allDisciplines.Remove(selectedDiscipline);
                ApplyFilter();
                SaveData();
            }
            else
            {
                MessageBox.Show("Выберите дисциплину для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            if (lstDisciplines.SelectedItem is Discipline selectedDiscipline)
            {
                selectedDiscipline.Status = !selectedDiscipline.Status;
                SaveData();
            }
            else
            {
                MessageBox.Show("Выберите дисциплину для изменения статуса!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Filter_CheckedChanged(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_disciplines == null)
                return;

            _disciplines.Clear();

            var filteredData = rbAll.IsChecked == true
                ? _allDisciplines
                : rbPassed.IsChecked == true
                    ? _allDisciplines.Where(d => d.Status)
                    : _allDisciplines.Where(d => !d.Status);

            foreach (var discipline in filteredData)
            {
                _disciplines.Add(discipline);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveData();
            MessageBox.Show("Данные сохранены!", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnDisplay_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        private void SaveData()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_allDisciplines, options);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string json = File.ReadAllText(_filePath);
                    var loadedDisciplines = JsonSerializer.Deserialize<ObservableCollection<Discipline>>(json);

                    if (loadedDisciplines != null)
                    {
                        _allDisciplines = loadedDisciplines;
                        ApplyFilter();
                    }
                }
                else
                {
                    AddSampleData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                AddSampleData();
            }
        }

        private void AddSampleData()
        {
            _allDisciplines.Add(new Discipline { Name = "Прога", Status = false });
            _allDisciplines.Add(new Discipline { Name = "Матан", Status = true });
            _allDisciplines.Add(new Discipline { Name = "История", Status = false });
            _allDisciplines.Add(new Discipline { Name = "Физ-ра", Status = true });
            _allDisciplines.Add(new Discipline { Name = "Физика", Status = false });
            _allDisciplines.Add(new Discipline { Name = "Алгебра", Status = false });

            ApplyFilter();
            SaveData();
        }
    }
}