using HelpDesk.Core.Enums;
using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;
using HelpDesk.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HelpDesk
{
    /// <summary>
    /// Логика взаимодействия для ReportsWindow.xaml
    /// </summary>
    public partial class ReportsWindow : Window
    {
        private readonly ITicketRepository _tickets;
        private readonly SlaCalculator _slaCalculator;
        public ReportsWindow(ITicketRepository tickets)
        {
            InitializeComponent();
            _tickets = tickets;
            _slaCalculator = new SlaCalculator();
        }
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var tickets = await _tickets.GetAllAsync();

            //количество заявок по статусам
            var stats = tickets
                .GroupBy(t => t.Status)
                .Select(g => new { Статус = g.Key.ToString(), Количество = g.Count() })
                .ToList();
            StatusStatsGrid.ItemsSource = stats;

            //просроченные заявки
            var now = DateTimeOffset.UtcNow;
            var overdue = new List<HelpDesk.Core.Models.Ticket>(); // Создаем пустой список

            foreach (var ticket in tickets)
            {
                if (ticket.Status != Status.Closed && ticket.Status != Status.Cancelled)
                {
                    var deadline = _slaCalculator.CalculateSlaDeadline(ticket.CreatedAt, ticket.Priority);

                    if (deadline < now)
                    {
                        overdue.Add(ticket);
                    }
                }
            }

            OverdueGrid.ItemsSource = overdue;
        }
    }
}
