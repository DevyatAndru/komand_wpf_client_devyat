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
using System.Windows.Threading;

namespace komand_wpf_client_devyat
{



    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int ClientIndex = -1;
        public DispatcherTimer SlideshowTimer;
        public int background_num = 1;

        public List<Service_in> displayService;
        public MainWindow()
        {
            InitializeComponent();
            Grid.SetRow(loginGrid, 1);
            Grid.SetColumn(loginGrid, 3);
            Grid.SetRowSpan(loginGrid, 8);
            Grid.SetColumnSpan(loginGrid, 4);

            accOptionsGrid.Visibility = Visibility.Hidden;
            registerGrid.Visibility = Visibility.Hidden;

            //testFillServices(420);

            Loaded += (s, e) => UpdateItemHeight();
            service_listbox.SizeChanged += (s, e) => UpdateItemHeight();
            HideInterface();



            //ЗАКОММЕНТИТЬ ЭТО ПОСЛЕ ТОГО, КАК loadListsFromServer() РЕАЛИЗОВАНО!!
            //=============================================
            displayService = services.Skip(1).ToList();
            service_listbox.ItemsSource = displayService;
            //=============================================
            service_your_listbox.ItemsSource = curr_client_services;
            service_your_listbox.Visibility = Visibility.Hidden;

            SlideshowTimer = new DispatcherTimer();
            SlideshowTimer.Interval = TimeSpan.FromSeconds(15);
            SlideshowTimer.Tick += ChangeBackground;
            SlideshowTimer.Start();
             
        }

        //NAME[getRealServiceIndex()] - заменить getRealServiceIndex() (ток без двойки) на это:
        public int getRealServiceIndex()
        {
            if (service_listbox.SelectedIndex == -1)
            {
                return -1;
            }
            else
            {
                return service_listbox.SelectedIndex + 1;
            }
        }
        private async void ChangeBackground(object sender, EventArgs e)
        {

            //1 - сзади, 2 - спереди

            background_num++;

            background_back_1.Opacity = 1;
            background_back_2.Opacity = 1;
            background_front_1.Opacity = 1;
            background_front_2.Opacity = 1;
            if (background_num < 1 || background_num > 5)
            {
                background_num = 1;
            }
            background_back_1.Source = new BitmapImage(new Uri($@"assets/images/background_{background_num}.png", UriKind.Relative));
            background_front_1.Source = new BitmapImage(new Uri($@"assets/images/background_{background_num}.png", UriKind.Relative));

            for (double i = 1; i > 0; i = i - 0.01)
            {
                await Task.Delay(20);
                background_back_2.Opacity = i;
                background_front_2.Opacity = i;
            }

            background_back_2.Source = new BitmapImage(new Uri($@"assets/images/background_{background_num}.png", UriKind.Relative));
            background_front_2.Source = new BitmapImage(new Uri($@"assets/images/background_{background_num}.png", UriKind.Relative));

            background_back_2.Opacity = 1;
            background_front_2.Opacity = 1;
        }
        private void UpdateItemHeight()
        {
            if (service_listbox == null || service_listbox.ActualHeight == 0) return;

            double listBoxHeight = service_listbox.ActualHeight;
			double itemHeight = listBoxHeight / 9.0;

            Style style = new Style(typeof(ListBoxItem));
            style.Setters.Add(new Setter(ListBoxItem.HeightProperty, itemHeight));
            style.Setters.Add(new Setter(ListBoxItem.VerticalContentAlignmentProperty, VerticalAlignment.Stretch));

            service_listbox.ItemContainerStyle = style;

            service_your_listbox.ItemContainerStyle = style;
        }

       
        private void butBuyChem_Click(object sender, RoutedEventArgs e)
        {
            service_listbox.Visibility = Visibility.Visible;
            service_your_listbox.Visibility = Visibility.Hidden;

            but_service_buy_grid.Visibility = Visibility.Visible;
            but_service_info_grid.Visibility = Visibility.Visible;
            but_service_your_info_grid.Visibility = Visibility.Hidden;
            var lebrush = new BrushConverter();

            butBuyChem.Background = (Brush)lebrush.ConvertFromString("#FF3380D6");
            butShowChem.Background = (Brush)lebrush.ConvertFromString("#FF1F5490");

        }

        private void butShowChem_Click(object sender, RoutedEventArgs e)
        {
            service_listbox.Visibility = Visibility.Hidden;
            service_your_listbox.Visibility = Visibility.Visible;
            var lebrush = new BrushConverter();

            but_service_buy_grid.Visibility = Visibility.Hidden;
            but_service_info_grid.Visibility = Visibility.Hidden;
            but_service_your_info_grid.Visibility = Visibility.Visible;
            butShowChem.Background = (Brush)lebrush.ConvertFromString("#FF3380D6");
            butBuyChem.Background = (Brush)lebrush.ConvertFromString("#FF1F5490");
        }
        private void ShowInterface()
        {
            mainGrid.Visibility = Visibility.Visible;
            accInfoBorder.Visibility = Visibility.Visible;
            accInfoBorderFront.Visibility = Visibility.Visible;
        }

        private void HideInterface()
        {
            accInfoBorder.Visibility = Visibility.Hidden;
            accInfoBorderFront.Visibility = Visibility.Hidden;
            mainGrid.Visibility = Visibility.Hidden;
        }
        private void service_listbox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }


        private async void but_service_buy_Click(object sender, RoutedEventArgs e)
        {
            if (getRealServiceIndex() == -1)
            {
                MessageBox.Show("Ошибка - не выбрана услуга!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {

                var serv_buy = new Window_service_buy(service_index_service_listbox());
                serv_buy.Owner = this;
                bool? result = serv_buy.ShowDialog();
                if (result == true)
                {
                    OrderItem_in tempOrderItem = serv_buy.ResultOrderItem;
                    Order_in tempOrder = new Order_in(ClientIndex, getRealServiceIndex());
                    client_orders.Add(tempOrder);


                    int tempOrderIndex = client_orders.Count - 1;
                    OrderItem_in tempOrderItem2 = new OrderItem_in(tempOrderIndex, tempOrderItem.InfoFromClient, tempOrderItem.Amount,tempOrderItem.PriceAtOrder);
                    
                    
                    client_orderitems.Add(tempOrderItem2);

                    await SyncWithServerAsync();

                    UpdateUserInfo();
                    fillCurrUserOrders();
                    MessageBox.Show("Покупка совершена успешно!", "Успех!", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Ошибка - вы закрыли окно без оформления! Покупка не была совершена!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }


        public Service_in service_index_service_listbox() { return services[getRealServiceIndex()]; }

        private void but_service_info_Click(object sender, RoutedEventArgs e)
        {

            if (getRealServiceIndex() == -1)
            {
                MessageBox.Show("Ошибка - не выбрана услуга!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                Window_service_info serv_info = new Window_service_info(service_index_service_listbox());
                serv_info.Show();
            }

        }

        private void service_your_listbox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void but_service_your_info_Click(object sender, RoutedEventArgs e)
        {
            if (service_your_listbox.SelectedIndex == -1)
            {
                MessageBox.Show("Ошибка - не выбрана услуга!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                Order_in selectedOrder = curr_client_orders[service_your_listbox.SelectedIndex];
                int OrderIndex = client_orders.IndexOf(selectedOrder);
                if (OrderIndex == -1)
                {
                    MessageBox.Show("Ошибка - заказ не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    OrderItem_in tempOrderItem = null;
                    foreach (var item in client_orderitems)
                    {
                        if (item.OrderId == OrderIndex)
                        {
                            tempOrderItem = item;
                            break;
                        }
                    }
                    if (tempOrderItem == null)
                    {
                        tempOrderItem = new OrderItem_in(0, "Ошибка - не был найден соответствующий OrderItem!", 1, 1);
                    }

                    Window_service_your_info serv_info = new Window_service_your_info(curr_client_services[service_your_listbox.SelectedIndex], selectedOrder, tempOrderItem);
                    serv_info.Show();
                }

                
            }
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            loginGrid.Visibility = Visibility.Hidden;

            Grid.SetRow(loadingBarBorder, 4);
            Grid.SetColumn(loadingBarBorder, 1);
            Grid.SetColumnSpan(loadingBarBorder, 8);
            Grid.SetRowSpan(loadingBarBorder, 2);
            loadingBarBorder.Visibility = Visibility.Visible;
            await Task.Delay(500);
            loadingBar.Value = 5;

            await Task.Delay(800);
            loadingBar.Value = 10;

            await ConnectToServerAsync();


            await Task.Delay(2000);
            loadingBar.Value = 100;
            await Task.Delay(500);
            loadingBarBorder.Visibility = Visibility.Hidden;

            loginGrid.Visibility = Visibility.Visible;
        }
    }
}