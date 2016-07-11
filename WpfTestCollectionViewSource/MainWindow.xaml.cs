using System.Windows;
using System.Windows.Data;

namespace WpfTestCollectionViewSource
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        CatalogViewModel catalogViewModel;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            FillList();
        }

        private void FillList()
        {
            catalogViewModel = new CatalogViewModel();
            catalogViewModel.RefreshUriList();
            DataContext = catalogViewModel;
        }

        private void btRefresh_Click(object sender, RoutedEventArgs e)
        {
            FillList();
        }

        private void btNext_Click(object sender, RoutedEventArgs e)
        {
            catalogViewModel.Next();
        }

        private void btPrevious_Click(object sender, RoutedEventArgs e)
        {
            catalogViewModel.Previous();
        }

        private void btFirst_Click(object sender, RoutedEventArgs e)
        {
            catalogViewModel.First();
        }

        private void btLast_Click(object sender, RoutedEventArgs e)
        {
            catalogViewModel.Last();
        }

        private void btNew_Click(object sender, RoutedEventArgs e)
        {
            catalogViewModel.AddNew();
            //uriListDataGrid.Col
            uriListDataGrid.BeginEdit();
            //TODO: GRID DEVE IR PARA O NOVO
        }

        private void btDelete_Click(object sender, RoutedEventArgs e)
        {
            catalogViewModel.Delete();
        }
    }
}
