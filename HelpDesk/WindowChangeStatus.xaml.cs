using HelpDesk.Core.Enums;
using HelpDesk.Core.Exceptions;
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
    /// Логика взаимодействия для WindowChangeStatus.xaml
    /// </summary>
    public partial class WindowChangeStatus : Window
    {
        private TicketService _ticketService;
        private Ticket _ticket;
        public WindowChangeStatus(TicketService ticketService, Ticket ticket)
        {
            InitializeComponent();
            _ticketService = ticketService;
            _ticket = ticket;

            TicketInfoTextBlock.Text = $"Заявка №{_ticket.Id}: {_ticket.Title}\nТекущий статус: {_ticket.Status}";

            //предвыбираю текущий статус в выпадающем списке
            foreach (System.Windows.Controls.ComboBoxItem item in StatusComboBox.Items)
            {
                if (item.Content.ToString() == _ticket.Status.ToString())
                {
                    StatusComboBox.SelectedItem = item;
                    break;
                }
            }
        }
        private async void Apply_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedStatusText = ((System.Windows.Controls.ComboBoxItem)StatusComboBox.SelectedItem).Content.ToString();
                var newStatus = Enum.Parse<Status>(selectedStatusText!);

                //если переход запрещен, то DomainException
                await _ticketService.ChangeStatusAsync(_ticket.Id, newStatus, changedBy: 1);

                DialogResult = true;
                Close();
            }
            catch (DomainException ex)
            {
                MessageBox.Show(ex.Message, "Запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Системная ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
