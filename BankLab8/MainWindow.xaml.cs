using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BankLab8
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Queue<string> queue = new Queue<string>();

        public MainWindow()
        {
            InitializeComponent();
            UpdateQueueDisplay();
        }

        private void CommandTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string input = CommandTextBox.Text.Trim();
                CommandTextBox.Clear();

                if (string.IsNullOrWhiteSpace(input))
                {
                    AddHistory("> (команда пуста)");
                    return;
                }

                ProcessCommand(input);
                UpdateQueueDisplay();
            }
        }

        private void ProcessCommand(string input)
        {
            string[] parts = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return;

            string command = parts[0].ToLower();
            string argument = parts.Length > 1 ? string.Join(" ", parts, 1, parts.Length - 1) : "";

            switch (command)
            {
                case "enter":
                    if (string.IsNullOrEmpty(argument))
                    {
                        AddHistory("> enter <имя> — ошибка: не указано имя клиента.");
                    }
                    else
                    {
                        queue.Enqueue(argument);
                        AddHistory($"> enter {argument} — добавлен в очередь.");
                    }
                    break;

                case "serve":
                    if (queue.Count == 0)
                    {
                        AddHistory("> serve — ошибка: очередь пуста.");
                    }
                    else
                    {
                        string served = queue.Dequeue();
                        AddHistory($"> serve — обслужен {served}.");
                    }
                    break;

                case "first":
                    if (queue.Count == 0)
                    {
                        AddHistory("> first — ошибка: очередь пуста.");
                    }
                    else
                    {
                        string next = queue.Peek();
                        AddHistory($"> first — следующий: {next}.");
                    }
                    break;

                case "clear":
                    queue.Clear();
                    AddHistory("> clear — очередь очищена.");
                    break;

                default:
                    AddHistory($"> {input} — ошибка: неизвестная команда.");
                    break;
            }
        }

        private void UpdateQueueDisplay()
        {
            QueueListBox.Items.Clear();
            if (queue.Count == 0)
            {
                QueueListBox.Items.Add("(очередь пуста)");
            }
            else
            {
                foreach (var customer in queue)
                {
                    QueueListBox.Items.Add(customer);
                }
            }
        }

        private void AddHistory(string message)
        {
            HistoryListBox.Items.Add($"[{DateTime.Now:HH:mm}] {message}");

            if (HistoryListBox.Items.Count > 0)
                HistoryListBox.ScrollIntoView(HistoryListBox.Items[HistoryListBox.Items.Count - 1]);
        }
    }
}
