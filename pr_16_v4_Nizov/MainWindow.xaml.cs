using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace StudentApp
{
    public partial class MainWindow : Window
    {
        private List<string> studentsList;

        public MainWindow()
        {
            InitializeComponent();
            studentsList = new List<string>();
        }

        // Добавление студента
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            string studentName = txtStudent.Text.Trim();

            if (!string.IsNullOrEmpty(studentName))
            {
                studentsList.Add(studentName);
                UpdateListBox();
                txtStudent.Clear();
                txtStudent.Focus();
            }
            else
            {
                MessageBox.Show("Введите фамилию студента!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Поиск и фильтрация (индивидуальное задание)
        private void txtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateListBox();
        }

        // Очистка списка
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            studentsList.Clear();
            txtSearch.Clear();
            UpdateListBox();
        }

        // Обновление ListBox с учетом поиска
        private void UpdateListBox()
        {
            lstStudents.Items.Clear();

            string searchText = txtSearch.Text.ToLower();

            var filteredList = studentsList;

            // Фильтрация по части строки
            if (!string.IsNullOrEmpty(searchText))
            {
                filteredList = studentsList.Where(s => s.ToLower().Contains(searchText)).ToList();
            }

            foreach (var student in filteredList)
            {
                lstStudents.Items.Add(student);
            }

            // Обновление статуса
            Title = $"Список студентов (Показано: {filteredList.Count} из {studentsList.Count})";
        }
    }
}