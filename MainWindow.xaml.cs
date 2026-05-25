// Views/MainWindow.xaml.cs
using System.Windows;
using AuraStore.Models;
using AuraStore.ViewModels;

namespace AuraStore.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(User user)
        {
            InitializeComponent();
            DataContext = new MainViewModel(user);
        }
    }
}