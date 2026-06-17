using ReviewPlatform.Models;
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
using Microsoft.EntityFrameworkCore;
using ReviewPlatform.Data;
using ReviewPlatform.Windows;
using System.Linq;

namespace ReviewPlatform
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        AppDbContext db = new AppDbContext();

        User currentUser;

        public MainWindow(User user)
        {
            InitializeComponent();

            currentUser = user;

            tbCurrentUser.Text = "Пользователь: " + currentUser.FullName;

            cbFilter.Items.Add("Все");
            cbFilter.Items.Add("Телефоны");
            cbFilter.Items.Add("Ноутбуки");
            cbFilter.Items.Add("Кафе");
            cbFilter.Items.Add("Рестораны");
            cbFilter.SelectedIndex = 0;

            LoadData();

            CheckRole();
        }

        private void LoadData()
        {
            dgPlaces.ItemsSource = null;

            dgPlaces.ItemsSource = db.PlacesProducts.ToList();

            tbProductsCount.Text = db.PlacesProducts.Count().ToString();

            tbReviewsCount.Text = db.Reviews
                .Where(x => x.Status == "Опубликован")
                .Count()
                .ToString();

            tbUsersCount.Text = db.Users.Count().ToString();

            var reviews = db.Reviews
                .Where(x => x.Status == "Опубликован");

            if (reviews.Any())
            {
                tbAverageRating.Text =
                    reviews.Average(x => x.Rating).ToString("0.0");
            }
            else
            {
                tbAverageRating.Text = "0";
            }

            tbStatus.Text = "Готово";
        }

        private void CheckRole()
        {
            if (currentUser.RoleId == 2)
            {
                btnAddPlace.Visibility = Visibility.Collapsed;
                btnEditPlace.Visibility = Visibility.Collapsed;
                btnDeletePlace.Visibility = Visibility.Collapsed;
            }
        }

        private void UpdateRating(int placeId)
        {
            var ratings = db.Reviews
                .Where(x => x.PlaceProductId == placeId &&
                            x.Status == "Опубликован")
                .ToList();

            if (!ratings.Any())
                return;

            double average = ratings.Average(x => x.Rating);

            PlaceProduct place = db.PlacesProducts
                .FirstOrDefault(x => x.Id == placeId);

            if (place != null)
            {
                place.AverageRating = average;

                db.SaveChanges();
            }
        }

        private void tbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            dgPlaces.ItemsSource = db.PlacesProducts
                .Where(x => x.Name.Contains(tbSearch.Text))
                .ToList();
        }

        private void cbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbFilter.SelectedItem == null)
                return;

            string category = cbFilter.SelectedItem.ToString();

            if (category == "Все")
            {
                dgPlaces.ItemsSource = db.PlacesProducts.ToList();
            }
            else
            {
                dgPlaces.ItemsSource = db.PlacesProducts
                    .Where(x => x.Category == category)
                    .ToList();
            }
        }

        private void btnAddPlace_Click(object sender, RoutedEventArgs e)
        {
            AddPlaceWindow window = new AddPlaceWindow();

            window.ShowDialog();

            LoadData();
        }

        private void btnEditPlace_Click(object sender, RoutedEventArgs e)
        {
            PlaceProduct selectedPlace = dgPlaces.SelectedItem as PlaceProduct;

            if (selectedPlace == null)
            {
                MessageBox.Show("Выберите объект");

                return;
            }

            AddPlaceWindow window = new AddPlaceWindow(selectedPlace);

            window.ShowDialog();

            LoadData();
        }
        private void btnDeletePlace_Click(object sender, RoutedEventArgs e)
        {
            PlaceProduct selectedPlace = dgPlaces.SelectedItem as PlaceProduct;

            if (selectedPlace == null)
            {
                MessageBox.Show("Выберите объект");

                return;
            }

            db.PlacesProducts.Remove(selectedPlace);

            db.SaveChanges();

            LoadData();
        }

        private void btnAddReview_Click(object sender, RoutedEventArgs e)
        {
            AddReviewWindow window =
                new AddReviewWindow(currentUser);

            window.ShowDialog();

            LoadData();
        }

        private void btnDeleteReview_Click(object sender, RoutedEventArgs e)
        {
            Review review = dgReviews.SelectedItem as Review;

            if (review == null)
            {
                MessageBox.Show("Выберите отзыв");

                return;
            }

            db.Reviews.Remove(review);

            db.SaveChanges();

            UpdateRating(review.PlaceProductId);

            LoadData();
        }

        private void btnApprove_Click(object sender, RoutedEventArgs e)
        {
            Review selectedReview = dgModeration.SelectedItem as Review;

            if (selectedReview == null)
            {
                MessageBox.Show("Выберите отзыв");

                return;
            }

            selectedReview.Status = "Опубликован";

            db.Reviews.Update(selectedReview);

            db.SaveChanges();

            UpdateRating(selectedReview.PlaceProductId);

            LoadData();
        }

        private void btnReject_Click(object sender, RoutedEventArgs e)
        {
            Review selectedReview = dgModeration.SelectedItem as Review;

            if (selectedReview == null)
            {
                MessageBox.Show("Выберите отзыв");

                return;
            }

            selectedReview.Status = "Отклонен";

            db.Reviews.Update(selectedReview);

            db.SaveChanges();

            LoadData();
        }
    }
}