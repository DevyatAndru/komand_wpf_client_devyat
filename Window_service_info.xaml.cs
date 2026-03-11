using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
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
    /// Логика взаимодействия для Window_service_info.xaml
    /// </summary>
    public partial class Window_service_info : Window
    {
        public Window_service_info(Service_in _service)
        {
            InitializeComponent();

            Title = _service.Name;
            service_name.Text = _service.Name;

            service_desc.Text = _service.FullDescription;
            service_cost.Text = $"{_service.Price}₽";
            service_img.Source = new BitmapImage(new Uri($@"assets/images/{_service.ImageName}.png", UriKind.Relative));

        }
    }
}
