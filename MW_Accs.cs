using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace komand_wpf_client_devyat
{
    public partial class MainWindow : Window
    {
        private void UpdateUserInfo()
        {
            accName.Text = clients[ClientIndex].Username;
            accBal.Text = clients[ClientIndex].Balance.ToString();
        }

        private async void butAccLogin_Click(object sender, RoutedEventArgs e)
        {


            ClientIndex = clients.FindIndex(client => client.Username == loginBox.Text);
            if (ClientIndex != -1)
            {
                if (clients[ClientIndex].Password == passBox.Password.ToString())
                {
                    loginBox.IsReadOnly = true;
                    passBox.Focusable = false;
                    UpdateUserInfo();
                    await Task.Delay(100);
                    loginGrid.Visibility = Visibility.Hidden;

                    but_service_your_info_grid.Visibility = Visibility.Hidden;
                    fillCurrUserOrders();
                    ShowInterface();
                }
                else
                {
                    MessageBox.Show("Имя пользователя и/или пароль неверны!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Имя пользователя и/или пароль неверны!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }
        private void butAccRegister_Click(object sender, RoutedEventArgs e)
        {
            Grid.SetRow(registerGrid, 0);
            Grid.SetColumn(registerGrid, 3);
            Grid.SetRowSpan(registerGrid, 9);
            Grid.SetColumnSpan(registerGrid, 4);

            Reg_loginBox.Text = "";
            Reg_passBox.Password = "";
            Reg_FIOBox.Text = "";
            Reg_emailBox.Text = "";
            Reg_phoneBox.Text = "";

            registerGrid.Visibility = Visibility.Visible;
            loginGrid.Visibility = Visibility.Hidden;
        }


        private async void Reg_butAccRegister_Click(object sender, RoutedEventArgs e)
        {
            int Regindex = -1;
            Regindex = clients.FindIndex(client => client.Username == Reg_loginBox.Text);

            if (Regindex == -1)
            {
                if (Reg_loginBox.Text.Length < 3 || Reg_passBox.Password.Length < 3)
                {
                    MessageBox.Show("Имя пользователя или пароль меньше 3 символов!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    if (Reg_loginBox.Text.Length > 16 || Reg_passBox.Password.Length > 16)
                    {
                        MessageBox.Show("Имя пользователя или пароль больше 16 символов!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    else
                    {
                        User_in clientReg = new User_in(Reg_loginBox.Text, Reg_passBox.Password, Reg_FIOBox.Text, 0, Reg_emailBox.Text, Reg_phoneBox.Text);
                        clients.Add(clientReg);              
                        

                        await Task.Delay(500);
                        ClientIndex = clients.FindIndex(client => client.Username == Reg_loginBox.Text);

                        loginBox.IsReadOnly = true;
                        passBox.Focusable = false;
                        UpdateUserInfo();
                        await Task.Delay(100);
                        registerGrid.Visibility = Visibility.Hidden;

                        await SyncWithServerAsync();

                        fillCurrUserOrders();
                        ShowInterface();
                    }
                }
            }
            else
            {
                MessageBox.Show("Аккаунт с этим именем пользователя уже зарегистрирован!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void butOptions_Click(object sender, RoutedEventArgs e)
        {
            HideInterface();
            Grid.SetRow(accOptionsGrid, 2);
            Grid.SetColumn(accOptionsGrid, 2);

            Grid.SetRowSpan(accOptionsGrid, 7);
            Grid.SetColumnSpan(accOptionsGrid, 6);
            accOptionsGrid.Visibility = Visibility.Visible;

            optLogin.Text = clients[ClientIndex].Username;
            optPassOld.Text = "";
            optPassNew.Text = "";
            optBal.Text = clients[ClientIndex].Balance.ToString();
            optEmail.Text = clients[ClientIndex].Email;
            optPhone.Text = clients[ClientIndex].Phone;
            optName.Text = clients[ClientIndex].FullName;
        }

        private void butAccExit_Click(object sender, RoutedEventArgs e)
        {
            loginBox.IsReadOnly = false;
            passBox.Focusable = true;
            loginBox.Text = "";
            passBox.Password = "";
            accName.Text = "";
            accBal.Text = "";
            ClientIndex = -1;
            HideInterface();
            loginGrid.Visibility = Visibility.Visible;
            accInfoGrid.Visibility = Visibility.Hidden;
        }

        private void butOptNoSave_Click(object sender, RoutedEventArgs e)
        {
            ShowInterface();
            accOptionsGrid.Visibility = Visibility.Hidden;
        }

        private async void butOptSave_Click(object sender, RoutedEventArgs e)
        {

            //пароль
            if (optPassOld.Text.Length > 0)
            {
                if (optPassOld.Text == clients[ClientIndex].Password)
                {
                    clients[ClientIndex].Password = optPassNew.Text;
                }
                else
                {
                    MessageBox.Show("Текущий пароль и старый пароль не совпадают! Пароль не был изменён.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            //баланс
            string temp = optBal.Text;
            if (int.TryParse(temp, out int number))
            {
                if (number >= 0 && number <= 1000000)
                {
                    clients[ClientIndex].Balance = Convert.ToInt32(optBal.Text);
                }
                else if (number < 0)
                {
                    MessageBox.Show("Установленный баланс - отрицательный. Баланс не был изменён.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show("Установленный баланс - выше 1000000. Баланс не был изменён.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                }
            }
            else
            {
                MessageBox.Show("Установленный баланс - не целое число. Баланс не был изменён.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }

            int CheckingIndex;
            //логин
            CheckingIndex = clients.FindIndex(client => client.Username == optLogin.Text);
            if (CheckingIndex != -1 && CheckingIndex != ClientIndex)
            {
                MessageBox.Show("Имя пользователя уже занято. Логин не был изменён.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                clients[ClientIndex].Username = optLogin.Text;
            }



            clients[ClientIndex].FullName = optName.Text;
            accOptionsGrid.Visibility = Visibility.Hidden;

            await SyncWithServerAsync();
            UpdateUserInfo();
            ShowInterface();
        }
    }
}
