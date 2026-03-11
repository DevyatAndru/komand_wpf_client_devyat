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
    /// Логика взаимодействия для Window_service_your_info.xaml
    /// </summary>
    public partial class Window_service_your_info : Window
    {
        public Window_service_your_info(Service_in _service, Order_in _order, OrderItem_in _orderItem)
        {
            InitializeComponent();

            Title = _service.Name;
            service_name.Text = _service.Name;

            service_desc.Text = _service.FullDescription;
            service_cost.Text = $"{_service.Price}₽";
            service_img.Source = new BitmapImage(new Uri($@"assets/images/{_service.ImageName}.png", UriKind.Relative));

            service_amount.Text = _orderItem.Amount.ToString();
            service_user_info.Text = _orderItem.InfoFromClient;
            service_date.Text = _order.OrderDate.ToString();

            var lebrush = new BrushConverter();
            switch (_order.Status)
            {
                case 0:
                    {
                        service_status.Foreground = (Brush)lebrush.ConvertFromString("#FFC80000");
                        service_status.Text = "Не подтверждено";
                        break;
                    }
                case 1:
                    {
                        service_status.Foreground = (Brush)lebrush.ConvertFromString("#FFCA8733");
                        service_status.Text = "Подтверждено, ожидает выполнения";
                        break;
                    }
                case 2:
                    {
                        service_status.Foreground = (Brush)lebrush.ConvertFromString("#FFD8D119");
                        service_status.Text = "Выполняется";
                        break;
                    }
                case 3:
                    {
                        service_status.Foreground = (Brush)lebrush.ConvertFromString("#FF0D4E16");
                        service_status.Text = "Выполнено, ожидает оплаты";
                        break; 
                    }
                case 4:
                    {
                        service_status.Foreground = (Brush)lebrush.ConvertFromString("#FF159428");
                        service_status.Text = "Выполнено, оплачено";
                        break;
                    }
            }
        }
    }
}
