using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace komand_wpf_client_devyat
{
    public partial class MainWindow : Window
    {
        public List<User_in> clients = new List<User_in>()
        {
            new User_in("DONOTTOUCH_FORSQL_VpwHlHQWZNRHGj1ZojK3PDgW2mYGA6NM", "DONOTTOUCH_FORSQL_VpwHlHQWZNRHGj1ZojK3PDgW2mYGA6NM",
                "DONOTTOUCH_FORSQL_VpwHlHQWZNRHGj1ZojK3PDgW2mYGA6NM", -5, "DONOTTOUCH_FORSQL_VpwHlHQWZNRHGj1ZojK3PDgW2mYGA6NM",
                "DONOTTOUCH_FORSQL_VpwHlHQWZNRHGj1ZojK3PDgW2mYGA6NM", false), //чтобы нормально работали индексы в sql


            //new User_in("12345", "12345", "1234567890", 4321, "12345@678.90", "88901234567", true),
            //new User_in("Elena", "Elen150", "", 7000, "elena150555@mail.ru", "89012345999"),
            //new User_in("Admin", "Root", "Админ Админович Админов", 3000, "admin@bd412.ru", "89012345678", true),
            //new User_in("56789", "56789", "66548", 98765, "4852@nonadmin.com", "88905553354", false)
        };

        public ObservableCollection<Service_in> services = new ObservableCollection<Service_in>()
        {
                new Service_in("DONOTTOUCH_FORSQL_VpwHlHQWZNRHGj1ZojK3PDgW2mYGA6NM", "DONOTTOUCH_FORSQL_VpwHlHQWZNRHGj1ZojK3PDgW2mYGA6NM",
        "DONOTTOUCH_FORSQL_VpwHlHQWZNRHGj1ZojK3PDgW2mYGA6NM", -5, "palto" ), //чтобы нормально работали индексы в sql


        //    new Service_in(" Химчистка пальто ", " Профессиональная чистка пальто ",
        //"Полная химчистка пальто из различных материалов: кашемир, драп, шерсть. Удаление пятен, освежение цвета, бережная обработка.", 1500, "palto" ),

        //    new Service_in(" Химчистка ковров "," Чистка ковров и паласов ",
        //"Глубокая чистка ковровых покрытий с использованием экологичных средств. Выводим сложные пятна, устраняем запахи, восстанавливаем структуру ворса.", 2000, "kover"),

        //    new Service_in(" Химчистка дивана ", " Чистка мягкой мебели ",
        //"Профессиональная химчистка диванов, кресел, уголков. Безопасные средства, эффективное удаление загрязнений, дезинфекция.", 2500, "divan"),

        //    new Service_in(" Химчистка пуховика "," Бережная стирка пуховиков ",
        //"Специализированная чистка пуховиков и курток с пуховым наполнителем. Восстановление объема пуха, удаление жирных пятен, деликатная сушка.", 1800, "puhovik"),

        //    new Service_in(" Химчистка штор "," Деликатная чистка штор ",
        //"Химчистка штор, портьер, тюли. Удаляем пыль, запахи, пятна. Сохраняем форму и цвет тканей.",1200, "shtory")
        };


        public ObservableCollection<Order_in> client_orders = new ObservableCollection<Order_in>()
        {
            new Order_in(0, 0, DateTime.Now, 0), //чтобы нормально работали индексы в sql


            //new Order_in(1, 1, DateTime.Now.AddDays(-34).AddMinutes(-75), 3),
            //new Order_in(1, 2, DateTime.Now.AddDays(-13).AddMinutes(-92), 0),
            //new Order_in(1, 2, DateTime.Now.AddDays(-7).AddMinutes(-420), 2),
            //new Order_in(1, 3, DateTime.Now.AddDays(-15).AddMinutes(-69), 1),
            //new Order_in(1, 5, DateTime.Now.AddDays(-69).AddMinutes(-228), 1),
            //new Order_in(2, 1, DateTime.Now.AddDays(-174).AddMinutes(-68), 4),
            //new Order_in(2, 4, DateTime.Now.AddDays(-23).AddMinutes(-22), 0)
        };

        public ObservableCollection<OrderItem_in> client_orderitems = new ObservableCollection<OrderItem_in>()
        {
            new OrderItem_in(0, "DONOTTOUCH_FORSQL_VpwHlHQWZNRHGj1ZojK3PDgW2mYGA6NM", -5, -5), //чтобы нормально работали индексы в sql

            //new OrderItem_in(1, "Пуховик - 2, куртка пуховая - 1, жилет пуховый - 2, в 12-00, оплата на месте", 5, 1800),
            //new OrderItem_in(2, "Пальто - 3, полупальто - 1, куртка - 1, в 17-00, оплата на месте", 5, 1500),
            //new OrderItem_in(3, "Диван - 1, кресло - 2, стул - 3, пуф - 1, в 10-00, оплата онлайн", 7, 2600),
            //new OrderItem_in(4, "Ковер 3x2 - 1, ковер 2x1.5 - 2, палас - 1, в 7-50, оплата на месте", 4, 2000),
            //new OrderItem_in(5, "Ковер дорожка - 2, ковер прикроватный - 3, в 14-20, оплата онлайн", 5, 2000),
            //new OrderItem_in(6, "Пуховик детский - 2, пуховик взрослый - 3, в 12-00, оплата онлайн", 5, 1800),
            //new OrderItem_in(7, "Пальто кашемировое - 1, пальто драповое - 2, пальто шерстяное - 2, в 14-20, оплата онлайн", 5, 1500)
        };

        public ObservableCollection<Service_in> curr_client_services = new ObservableCollection<Service_in>() { };
        public ObservableCollection<Order_in> curr_client_orders = new ObservableCollection<Order_in>() { };



        public void testFillServices(int amount)
        {
            Service_in tempservice;
            for (int i = 1; i < amount + 1; i++)
            {
                tempservice = new Service_in($" Название {i} ", $" Краткое описание {i} ", $" Полное описание {i} ", Convert.ToDecimal(i), "shtory");
                services.Add(tempservice);
            }
        }
        public void fillCurrUserOrders()
        {
            curr_client_services.Clear();
            curr_client_orders.Clear();

            Service_in tempservice;

            Order_in tempClServ;




            if (ClientIndex == -1)
            {
                MessageBox.Show("Критическая ошибка - при попытке вычисления купленных услуг клиента ID текущего клиента оказался -1!", "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                for (int i = 0; i < client_orders.Count; i++)
                {
                    if (client_orders[i].UserId == ClientIndex)
                    {
                        tempservice = services[client_orders[i].serviceID];
                        tempClServ = client_orders[i];


                        curr_client_services.Add(tempservice);
                        curr_client_orders.Add(tempClServ);
                    }
                }
            }
        } 
    }
}
