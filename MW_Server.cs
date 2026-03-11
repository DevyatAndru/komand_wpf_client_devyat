using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;


namespace komand_wpf_client_devyat
{
    public class ServerData
    {

        public List<User_in> Users { get; set; }
        public List<Service_in> Services { get; set; }
        public List<Order_in> Orders { get; set; }
        public List<OrderItem_in> OrderItems { get; set; }
    }

    public partial class MainWindow : Window
    {

        private TcpClient _tcpClient;
        private NetworkStream _stream;
        private const string ServerAddress = "127.0.0.1";
        private const int ServerPort = 8888;


        private async Task ConnectToServerAsync()
        {
            try
            {
                _tcpClient = new TcpClient();
                using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5)))
                {
                    await _tcpClient.ConnectAsync(ServerAddress, ServerPort, cts.Token);
                }
                System.Diagnostics.Debug.WriteLine("Подключение установлено");
                _stream = _tcpClient.GetStream();
                await LoadListsFromServerAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к серверу: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ShutdownApplication();
            }
        }

        private void ShutdownApplication()
        {
            Dispatcher.Invoke(() => Application.Current.Shutdown());
        }

        private async Task LoadListsFromServerAsync()
        {
            try
            {
                byte[] cmd = new byte[] { 0 };
                await _stream.WriteAsync(cmd, 0, 1);


                byte[] lengthBytes = new byte[4];
                int read = await _stream.ReadAsync(lengthBytes, 0, 4);
                System.Diagnostics.Debug.WriteLine($"LoadLists: прочитано байт длины: {read}");
                if (read != 4)
                    throw new Exception("Не удалось прочитать длину данных");
                int dataLength = BitConverter.ToInt32(lengthBytes, 0);
                System.Diagnostics.Debug.WriteLine($"LoadLists: длина данных: {dataLength}");

                byte[] data = new byte[dataLength];
                int totalRead = 0;
                while (totalRead < dataLength)
                {
                    int readNow = await _stream.ReadAsync(data, totalRead, dataLength - totalRead);
                    System.Diagnostics.Debug.WriteLine($"LoadLists: прочитано {readNow}, всего {totalRead + readNow}");
                    if (readNow == 0)
                        throw new Exception("Соединение закрыто преждевременно");
                    totalRead += readNow;
                }

                string json = Encoding.UTF8.GetString(data);
                System.Diagnostics.Debug.WriteLine($"LoadLists: JSON получен, длина {json.Length}");

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var serverData = JsonSerializer.Deserialize<ServerData>(json, options);

                if (serverData != null)
                {
                    clients = serverData.Users;
                    services = new ObservableCollection<Service_in>(serverData.Services);
                    client_orders = new ObservableCollection<Order_in>(serverData.Orders);
                    client_orderitems = new ObservableCollection<OrderItem_in>(serverData.OrderItems);

                    displayService = services.Skip(1).ToList();
                    service_listbox.ItemsSource = displayService;
                }
                else
                {
                    throw new Exception("Сервер вернул пустые данные");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadLists: исключение: {ex}");
                throw;
            }
            finally
            {
                _stream?.Close();
                _tcpClient?.Close();
            }
        }

        private async Task SendListsToServerAsync()
        {
            TcpClient client = null;
            NetworkStream stream = null;
            try
            {
                client = new TcpClient();

                using (var connectCts = new CancellationTokenSource(TimeSpan.FromSeconds(5)))
                {
                    await client.ConnectAsync(ServerAddress, ServerPort, connectCts.Token);
                }
                stream = client.GetStream();

                byte[] cmd = new byte[] { 1 };
                await stream.WriteAsync(cmd, 0, 1);

                var clientData = new
                {
                    Users = clients,
                    Services = services,
                    Orders = client_orders,
                    OrderItems = client_orderitems
                };

                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.IgnoreCycles,
                    WriteIndented = false,
                    PropertyNameCaseInsensitive = true
                };

                string json = JsonSerializer.Serialize(clientData, options);
                byte[] data = Encoding.UTF8.GetBytes(json);
                byte[] lengthBytes = BitConverter.GetBytes(data.Length);

                await stream.WriteAsync(lengthBytes, 0, 4);
                await stream.WriteAsync(data, 0, data.Length);
                await stream.FlushAsync();

                using (var readCts = new CancellationTokenSource(TimeSpan.FromSeconds(5)))
                {
                    byte[] ackLengthBytes = new byte[4];
                    int read = await stream.ReadAsync(ackLengthBytes, 0, 4, readCts.Token);
                    if (read != 4)
                        throw new Exception("Не удалось прочитать длину подтверждения");
                    int ackLength = BitConverter.ToInt32(ackLengthBytes, 0);
                    byte[] ackData = new byte[ackLength];
                    int totalRead = 0;
                    while (totalRead < ackLength)
                    {
                        int readNow = await stream.ReadAsync(ackData, totalRead, ackLength - totalRead, readCts.Token);
                        if (readNow == 0)
                            throw new Exception("Соединение закрыто при чтении подтверждения");
                        totalRead += readNow;
                    }
                    string ack = Encoding.UTF8.GetString(ackData);
                    if (ack != "OK")
                        throw new Exception($"Неожиданный ответ сервера: {ack}");
                }

                System.Diagnostics.Debug.WriteLine("Данные успешно отправлены на сервер");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отправки данных на сервер: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                stream?.Close();
                client?.Close();
            }
        }


        private async Task SyncWithServerAsync()
        {
            await SendListsToServerAsync();
            await ConnectToServerAsync();
        }
    }
}
