using Dapper;
using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Services;
using HelpDesk.Data.Infrastructure;
using HelpDesk.Data.Repositories;
using Microsoft.Extensions.Configuration;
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
using System.Linq;
using System.Collections.Generic;


namespace HelpDesk
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ITicketRepository _tickets;
        private TicketService _ticketService;
        public MainWindow()
        {
            InitializeComponent();

            //читаем строку подключения
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddUserSecrets<MainWindow>() //подключаю секреты
                .Build();

            var cs = config.GetConnectionString("Postgres")!;

            DefaultTypeMap.MatchNamesWithUnderscores = true;

            var factory = new PostgresConnectionFactory(cs);
            _tickets = new TicketRepository(factory);

            //создаю сервис
            _ticketService = new TicketService(_tickets, new EmployeeRepository(factory), new StatusTransitionValidator());
        }
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadDataAsync();
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadDataAsync();
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            try
            {
                var tickets = await _tickets.GetAllAsync();
                var slaCalc = new SlaCalculator();
                foreach (var ticket in tickets)
                {
                    var deadline = slaCalc.CalculateSlaDeadline(ticket.CreatedAt, ticket.Priority);
                }
                //исправление B1: защита от null и пустого списка
                if (tickets != null && tickets.Count > 0)
                {
                    TicketsGrid.ItemsSource = tickets;
                }
                else
                {
                    MessageBox.Show("Список заявок пуст.", "Внимание");
                    TicketsGrid.ItemsSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private async void CreateTicket_Click(object sender, RoutedEventArgs e)
        {
            var createWindow = new WindowCreateTicket(_ticketService);
            createWindow.Owner = this;

            if (createWindow.ShowDialog() == true)
            {
                await LoadDataAsync();
            }
        }

        private async void ChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            if (TicketsGrid.SelectedItem is not HelpDesk.Core.Models.Ticket selectedTicket)
            {
                MessageBox.Show("Пожалуйста, выберите заявку в таблице!", "Внимание");
                return;
            }

            var changeWindow = new WindowChangeStatus(_ticketService, selectedTicket);
            changeWindow.Owner = this;

            if (changeWindow.ShowDialog() == true)
            {
                await LoadDataAsync();
            }
        }

        private void Reports_Click(object sender, RoutedEventArgs e)
        {
            var reportsWindow = new ReportsWindow(_tickets);
            reportsWindow.Owner = this;
            reportsWindow.ShowDialog();
        }
    }
}