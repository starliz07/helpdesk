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
    /// Логика взаимодействия для WindowCreateTicket.xaml
    /// </summary>
    public partial class WindowCreateTicket : Window
    {
        private TicketService _ticketService;
        public WindowCreateTicket(TicketService ticketService)
        {
            InitializeComponent();
            _ticketService = ticketService;
        }
        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(AuthorIdTextBox.Text, out int authorId) ||
                    !int.TryParse(EquipmentIdTextBox.Text, out int equipmentId))
                {
                    MessageBox.Show("ID автора и оборудования должны быть числами!", "Ошибка");
                    return;
                }

                var priorityText = ((System.Windows.Controls.ComboBoxItem)PriorityComboBox.SelectedItem).Content.ToString();
                var priority = Enum.Parse<Priority>(priorityText!);

                var ticket = new Ticket
                {
                    AuthorId = authorId,
                    EquipmentId = equipmentId,
                    Title = TitleTextBox.Text,
                    Description = DescriptionTextBox.Text,
                    Priority = priority
                };

                await _ticketService.CreateTicketAsync(ticket);

                DialogResult = true;
                Close();
            }
            catch (DomainException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Системная ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
