using ReviewPlatform.Data;
using ReviewPlatform.Models;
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

namespace ReviewPlatform.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddReviewWindow.xaml
    /// </summary>
    public partial class AddReviewWindow : Window
    {
        AppDbContext db = new AppDbContext();

        User currentUser;

        public AddReviewWindow(User user)
        {
            InitializeComponent();

            currentUser = user;

            cbPlace.ItemsSource = db.PlacesProducts.ToList();

            cbPlace.DisplayMemberPath = "Name";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            PlaceProduct place = cbPlace.SelectedItem as PlaceProduct;

            if (place == null)
            {
                MessageBox.Show("Выберите объект");
                return;
            }

            int rating = 1;

            if (rb1.IsChecked == true)
                rating = 1;

            if (rb2.IsChecked == true)
                rating = 2;

            if (rb3.IsChecked == true)
                rating = 3;

            if (rb4.IsChecked == true)
                rating = 4;

            if (rb5.IsChecked == true)
                rating = 5;

            Review review = new Review()
            {
                UserId = currentUser.Id,
                PlaceProductId = place.Id,
                Rating = rating,
                ReviewText = tbReview.Text,
                ReviewDate = DateTime.Now,
                Status = "На модерации"
            };

            db.Reviews.Add(review);

            db.SaveChanges();

            MessageBox.Show("Отзыв отправлен на модерацию");

            Close();
        }
    }
}