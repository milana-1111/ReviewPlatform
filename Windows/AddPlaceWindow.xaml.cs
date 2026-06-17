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
    /// Логика взаимодействия для AddPlaceWindow.xaml
    /// </summary>
    public partial class AddPlaceWindow : Window
    {
        AppDbContext db = new AppDbContext();
        PlaceProduct currentPlace;
        public AddPlaceWindow(PlaceProduct place = null)
        {
            InitializeComponent();

            currentPlace = place;

            if (currentPlace != null)
            {
                tbName.Text = currentPlace.Name;
                tbDescription.Text = currentPlace.Description;
            }
        }


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (currentPlace == null)
            {
                PlaceProduct place = new PlaceProduct()
                {
                    Name = tbName.Text,
                    Description = tbDescription.Text,
                    AverageRating = 0
                };

                db.PlacesProducts.Add(place);
            }
            else
            {
                currentPlace.Name = tbName.Text;
                currentPlace.Description = tbDescription.Text;

                db.PlacesProducts.Update(currentPlace);
            }

            db.SaveChanges();

            Close();
        }
    }
}
