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
using System.Collections.Generic;

namespace NurievAdel_Lab8
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Stack<string> notificationStack = new Stack<string>();
        public MainWindow()
        {
            InitializeComponent();
            CommandBox.Focus();
            AddHistory("Программа запущена. Введите команду (notify <msg>, close, latest, clear, cls)");
            UpdateStackDisplay();
        }
        private void CommandBox_KeyDown (object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string Command = CommandBox.Text;
                if(!string.IsNullOrEmpty(Command))
                {
                    RunTheCommand(Command);
                }
                CommandBox.Clear();
                CommandBox.Focus();
            }
        }
        private void AddHistory(string message)
        {
            HistoryListBox.Items.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
            if (HistoryListBox.Items.Count > 0)
                HistoryListBox.ScrollIntoView(HistoryListBox.Items[HistoryListBox.Items.Count - 1]);
        }
        private void RunTheCommand(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
            {
                AddHistory("Ошибка: Командная строка пустая. Введите команду.");
                return;
            }
            string[] parts = userInput.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return;
            string command = parts[0].ToLower();
            string argument = parts.Length > 1 ? string.Join(" ", parts.Skip(1)) : string.Empty;

            try
            {
                switch(command)
                {
                    case "notify":
                        if(string.IsNullOrEmpty(argument))
                        {
                            AddHistory("Ошибка: Команда 'notify' требует текст для уведомления");
                        }
                        else
                        {
                            notificationStack.Push(argument);
                            AddHistory($"> notify {argument}");
                            AddHistory("Уведомление успешно добавлено.");
                        }
                        break;
                    case "close":
                        if (!string.IsNullOrEmpty(argument))
                        {
                            AddHistory($"Ошибка: Команда 'close' не принимает аргументы.");
                        }
                        else
                        {
                            string closeNotification = notificationStack.Pop();
                            AddHistory("> close");
                            AddHistory($"Уведомление закрыто: '{closeNotification}.'");
                        }
                        break;
                    case "latest":
                        if(!string.IsNullOrEmpty(argument))
                        {
                            AddHistory($"Ошибка: Команда 'latest' не принимает аргументы.");
                        }
                        else
                        {
                            string latestNotification = notificationStack.Peek();
                            AddHistory("> latest");
                            AddHistory($"Последнее уведомление: '{latestNotification}.'");
                        }
                        break;
                    case "clear":
                        if (!string.IsNullOrEmpty(argument))
                        {
                            AddHistory($"Ошибка: Команда 'clear' не принимает аргументы.");
                        }
                        else
                        {
                            notificationStack.Clear();
                            AddHistory("> clear");
                            AddHistory("Все уведомления удалены.");
                        }
                        break;
                    case "cls":
                        if (!string.IsNullOrEmpty(argument))
                        {
                            AddHistory($"Ошибка: Команда 'cls' не принимает аргументы.");
                        }
                        else
                        {
                            HistoryListBox.Items.Clear();
                        }
                        break;
                            default:
                        AddHistory($"Ошибка: Неизвестная команда: {command}.");
                        break;
                }
            }
            catch (InvalidOperationException)
            {
                AddHistory($"Ошибка: Невозможно выполнить '{command}', так как стек уведомлений пуст.");
            }
            catch (Exception ex)
            {
                AddHistory($"Критическая ошибка: {ex.Message}");
            }
            finally
            {
                UpdateStackDisplay();
            }
        }
        private void UpdateStackDisplay()
        {
            NotificationListBox.ItemsSource = null;
            NotificationListBox.ItemsSource = notificationStack.ToArray();
        }
    }
}