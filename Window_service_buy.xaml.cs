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

namespace komand_wpf_client_devyat
{
    /// <summary>
    /// Логика взаимодействия для Window_service_buy.xaml
    /// </summary>
    public partial class Window_service_buy : Window
    {
        int amount;
        Service_in temp_service;
        OrderItem_in temp_orderItem;
        public OrderItem_in ResultOrderItem { get; private set; }
        public Window_service_buy(Service_in _service)
        {
            temp_service = _service;
            temp_orderItem = new OrderItem_in(0, "", 1, _service.Price);

            InitializeComponent();
            amount = temp_orderItem.Amount;
            
            service_name.Text = temp_service.Name;
            Title = temp_service.Name;

            service_desc.Text = temp_service.FullDescription;
            service_start_cost.Text = $"{temp_service.Price}₽";
            service_full_cost.Text = $"{temp_service.Price*amount}₽";
            service_amount.Text = amount.ToString();

            service_img.Source = new BitmapImage(new Uri($@"assets/images/{temp_service.ImageName}.png", UriKind.Relative));


           
        }

        private void butAddAmount_Click(object sender, RoutedEventArgs e)
        {
            amount++;
            if (amount > 100)
            {
                amount = 100;
                service_full_cost.Text = $"{temp_service.Price * amount}₽";
                service_amount.Text = amount.ToString();
            }
            else
            {
                
                service_full_cost.Text = $"{temp_service.Price * amount}₽";
                service_amount.Text = amount.ToString();
            }
        }

        private void butLowerAmount_Click(object sender, RoutedEventArgs e)
        {
            amount--;
            if (amount <= 0)
            {
                amount = 1;
                service_full_cost.Text = $"{temp_service.Price * amount}₽";
                service_amount.Text = amount.ToString();
            }
            else
            {
                
                service_full_cost.Text = $"{temp_service.Price * amount}₽";
                service_amount.Text = amount.ToString();
            }
        }

        private void butamountInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show
                ("Необходимо вводить для расчёта полной цены. Вводить кол-во вещей, которые будут подтвергаться обработке, расчёт - по заполнению графы \"Дополнительная информация\"." +
                "\nПример:" +
                "\nКовёр 3x2 - 1, ковёр 2x1.5 - 2, палас - 1, ковёр настенный - 2." +
                "\n1+2+1+1 = 6." +
                "\nОчень желательно сразу вводить информацию правильно, чтобы в будущем не было неожиданных изменений цен.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void butsertvice_info_Info_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show
                            ("Вводите сюда информацию о количестве вещей, которые будут подтвергаться обработке, время, дату, метод оплаты (онлайн или наличными), и другую, которую посчитаете нужным." +
                            "\nПример:" +
                            "\nКовёр 3x2 - 1, ковёр 2x1.5 - 2, палас - 1, ковёр настенный - 2, 15:00, 28.02, онлайн." +
                            "\nОчень желательно сразу заполнить и графу \"Кол-во вещей\", чтобы в будущем не было неожиданных изменений цен.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void but_service_buy_Click(object sender, RoutedEventArgs e)
        {
            ResultOrderItem = new OrderItem_in(0, service_user_info.Text, Convert.ToInt32(service_amount.Text), temp_service.Price);
            this.DialogResult = true;
        }
    }
}
