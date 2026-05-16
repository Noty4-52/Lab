using Lab1.Model;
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
using Lab1.ViewModel;
using Lab1.View;
using Lab1.Helper;
using System.Collections.ObjectModel;
using Lab1.Properties;
using System.Net.NetworkInformation;
using System.Data;


namespace Lab1.View
{
    /// <summary>
    /// Interaction logic for WindowRole.xaml
    /// </summary>
    public partial class WindowRole : Window
    {
        private RoleViewModel vmRole;

        public WindowRole()
        {
            InitializeComponent();
            DataContext = new RoleViewModel();
        }
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            WindowNewRole wnRole = new WindowNewRole
            {
                Title = "Новая должность",
                Owner = this
            };

            int maxIdRole = vmRole.MaxId() + 1;
            Role role = new Role { Id = maxIdRole };
            wnRole.DataContext = role;

            if (wnRole.ShowDialog() == true)
            {
                vmRole.ListRole.Add(role);
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            WindowNewRole wnRole = new WindowNewRole
            {
                Title = "Редактирование должности",
                Owner = this
            };

            Role role = (Role)lvRole.SelectedItem;

            if (role != null)
            {
                Role tempRole = role.ShallowCopy();
                wnRole.DataContext = tempRole;

                if (wnRole.ShowDialog() == true)
                {
                    role.NameRole = tempRole.NameRole;
                    lvRole.ItemsSource = null;
                    lvRole.ItemsSource = vmRole.ListRole;
                }
            }
            else
            {
                MessageBox.Show("Необходимо выбрать должность для редактирования",
                                "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            Role role = (Role)lvRole.SelectedItem;

            if (role != null)
            {
                MessageBoxResult result = MessageBox.Show(
                    "Удалить данные по должности: " + role.NameRole,
                    "Предупреждение",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.OK)
                {
                    vmRole.ListRole.Remove(role);
                }
            }
            else
            {
                MessageBox.Show("Необходимо выбрать должность для удаления",
                                "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

    }

}
