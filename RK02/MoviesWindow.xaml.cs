using MovieCatalogApp.Data;
using RK02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace RK02
{
    /// <summary>
    /// Логика взаимодействия для MoviesWindow.xaml
    /// </summary>
    public partial class MoviesWindow : Window
    {

        private readonly User _currentUser;
        private readonly FakeDatabase _db;

        public MoviesWindow(User user = null)
        {
            InitializeComponent();
            _currentUser = user;
            _db = FakeDatabase.GetContext();

            Loaded += MovieWindow_Loaded;
            LogoutButton.Click += LogoutButton_Click;
            SearchButton.Click += SearchButton_Click;
            AddButton.Click += AddButton_Click;
            GenreComboBox.SelectionChanged += GenreComboBox_SelectionChanged;
            SearchBox.TextChanged += SearchBox_TextChanged;
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshGrid();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            {
                if (_currentUser == null || _currentUser.Role == null || _currentUser.Role.Name != "Admin")
                {
                    MessageBox.Show("Только администратор может добавлять фильмы.");
                    return;
                }

                var movie = new Movie { Title = "Новый фильм", Year = 2025, GenreId = _db.Genres.First().Id, Rating = 0 };
                _db.Add(movie);
                _db.SaveChanges();
                RefreshGrid();
            }

        }

        private void GenreComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshGrid();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshGrid();
        }

        private void MovieWindow_Loaded(object sender, RoutedEventArgs e)
        {
            UserInfoText.Text = _currentUser != null ? _currentUser.Username : "Гость";

            var genres = _db.Genres.Select(g => g.Name).ToList();
            genres.Insert(0, "Все");
            GenreComboBox.ItemsSource = genres;
            GenreComboBox.SelectedIndex = 0;

            if (_currentUser == null || _currentUser.Role == null)
            {
                AddButton.Visibility = Visibility.Collapsed;
                SearchBox.IsEnabled = false;
                SearchButton.IsEnabled = false;
                GenreComboBox.IsEnabled = false;
            }
            else
            {
                SearchBox.IsEnabled = true;
                SearchButton.IsEnabled = true;
                GenreComboBox.IsEnabled = true;
                if (_currentUser.Role.Name != "Admin")
                {
                    AddButton.Visibility = Visibility.Collapsed;
                }
                else
                {
                    AddButton.Visibility = Visibility.Visible;
                }
            }

            var view = CollectionViewSource.GetDefaultView(_db.Movies);
            MoviesDataGrid.ItemsSource = view;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            IEnumerable<Movie> items = _db.Movies;

            if (GenreComboBox.SelectedIndex > 0)
            {
                var selectedGenre = GenreComboBox.SelectedItem as string;
                var genre = _db.Genres.FirstOrDefault(g => g.Name == selectedGenre);
                if (genre != null)
                    items = items.Where(m => m.GenreId == genre.Id);
            }

            var q = SearchBox.Text?.Trim();
            if (!string.IsNullOrEmpty(q) && (_currentUser != null && _currentUser.Role != null))
            {
                items = items.Where(m => m.Title.ToLower().Contains(q.ToLower()));
            }

            MoviesDataGrid.ItemsSource = items.ToList();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            Close();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var movie = MoviesDataGrid.SelectedItem as Movie;
            if (movie == null)
            {
                MessageBox.Show("Выберите фильм для удаления.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (_currentUser == null || _currentUser.Role == null || _currentUser.Role.Name != "Admin")
            {
                MessageBox.Show("У вас нет прав для удаления.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var res = MessageBox.Show($"Удалить фильм «{movie.Title}»?", "Подтвердите удаление", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res == MessageBoxResult.Yes)
            {
                _db.Remove(movie);
                _db.SaveChanges();
                RefreshGrid();
            }
        }
    }
}
    