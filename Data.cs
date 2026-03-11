using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Animation;
using System.Text.Json.Serialization;

namespace komand_wpf_client_devyat
{
    public class User_in
    {
        //public int Id { get; set; } //в бд
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public decimal Balance { get; set; }
        public bool isAdmin { get; set; } // false - Client true - Manager"

        [JsonConstructor]
        public User_in()
        {
            Username = "";
            Password = "";
            FullName = "";
            Email = "";
            Phone = "";
            Balance = 0;
            isAdmin = false;
        }

        public User_in(string username, string password, decimal _balance)
        {
            Username = username;
            Password = password;
            FullName = "";
            Email = "";
            Phone = "";
            Balance = _balance;
            isAdmin = false;
        }

        public User_in(string username, string password, string _fullname, decimal _balance, string _email, string _phone)
        {
            Username = username;
            Password = password;
            FullName = _fullname;
            Email = _email;
            Phone = _phone;
            Balance = _balance;
            isAdmin = false;
        }

        public User_in(string username, string password, string _fullname, decimal _balance, string _email, string _phone, bool _isAdmin)
        {
            Username = username;
            Password = password;
            FullName = _fullname;
            Email = _email;
            Phone = _phone;
            Balance = _balance;
            isAdmin = _isAdmin;
        }

    }
    public class Service_in

    {
        //public int Id { get; set; } //в бд
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string FullDescription { get; set; }
        public decimal Price { get; set; }
        public string ImageName { get; set; }

        [JsonConstructor]
        public Service_in()
        {
            Name = "";
            ShortDescription = "";
            FullDescription = "";
            Price = 0;
            ImageName = "";
        }
        public Service_in(string name, string shortdesc, string fulldesc, decimal _cost)
        {
            Name = name;
            ShortDescription = shortdesc;
            FullDescription = fulldesc;
            Price = _cost;
            ImageName = "";
        }

        public Service_in(string name, string shortdesc, string fulldesc, decimal _cost, string imgname)
        {
            Name = name;
            ShortDescription = shortdesc;
            FullDescription = fulldesc;
            Price = _cost;
            ImageName = imgname;
        }
    }
    public class Order_in
    {
        //public int Id { get; set; } //в бд
        public int UserId { get; set; }
        public int serviceID { get; set; }
        public DateTime OrderDate { get; set; }
        public int Status { get; set; }

        // Навигационные свойства (для EF)
        //public User User { get; set; }
        //public ICollection<OrderItem> OrderItems { get; set; }
        [JsonConstructor]
        public Order_in() { }

        public Order_in(int _clientID, int _serviceID)
        {
            UserId = _clientID;
            serviceID = _serviceID;
            OrderDate = DateTime.Now;
            Status = 0;
        }

        /// <summary>
        ///Status / _status:<br/>
        ///0 - оформлено, но ещё не подтверждено.<br/>
        ///1 - оформлено и подтверждено, ожидает выполнения.<br/>
        ///2 - выполняется.<br/>
        ///3 - готово, ожидает оплаты.<br/>
        ///4 - готово, оплачено.<br/>
        /// </summary>
        public Order_in(int _clientID, int _serviceID, DateTime _buyTime, int _status)
        {
            UserId = _clientID;
            serviceID = _serviceID;
            OrderDate = _buyTime;
            Status = _status;
        }

    }
    public class OrderItem_in
    {
        //public int Id { get; set; } //в бд
        public int OrderId { get; set; }
        public string InfoFromClient { get; set; } //GarmentDescription
        public int Amount { get; set; } //Quantity
        public decimal PriceAtOrder { get; set; }
        public decimal TotalPrice { get; set; }

        // Навигационные свойства
        //public Order Order { get; set; }
        //public Service Service { get; set; }
        [JsonConstructor]
        public OrderItem_in() { }
        public OrderItem_in(int _OrderId, string _infoFromClient, int _amount, decimal _price)
        {
            OrderId = _OrderId;
            InfoFromClient = _infoFromClient;
            Amount = _amount;
            PriceAtOrder = _price;
            TotalPrice = _price * _amount;
        }
    }
}
