using ForbiddenWordsFinder.Models;
using ForbiddenWordsFinder.Services;
using Microsoft.Win32;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;

namespace ForbiddenWordsFinder
{
    public partial class MainWindow : Window
    {
        private CancellationTokenSource cancellationTokenSource;
        private ManualResetEventSlim pauseEvent;

        private FileScanner scanner;

        public MainWindow()
        {
            InitializeComponent();

            pauseEvent = new ManualResetEventSlim(true);

            StartButton.Click += StartButton_Click;
            PauseButton.Click += PauseButton_Click;
            ResumeButton.Click += ResumeButton_Click;
            StopButton.Click += StopButton_Click;

            LoadWordsButton.Click += LoadWordsButton_Click;
            ChooseFolderButton.Click += ChooseFolderButton_Click;
        }

        private void LoadWordsButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "Text files|*.txt";

            if (dialog.ShowDialog() == true)
            {
                WordLoader loader = new WordLoader();

                ForbiddenWordsTextBox.Text =
                    string.Join(System.Environment.NewLine,
                    loader.LoadFromFile(dialog.FileName));
            }
        }

        private void ChooseFolderButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Введіть шлях до папки вручну у поле.");
        }

        private async void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FolderTextBox.Text))
            {
                System.Windows.MessageBox.Show("Оберіть папку для результатів.");
                return;
            }

            WordLoader loader = new WordLoader();

            List<string> words =
                loader.LoadFromText(ForbiddenWordsTextBox.Text);

            cancellationTokenSource = new CancellationTokenSource();

            pauseEvent.Set();

            scanner = new FileScanner(
                words,
                FolderTextBox.Text,
                cancellationTokenSource.Token,
                pauseEvent);

            scanner.ProgressChanged += Scanner_ProgressChanged;

            scanner.CurrentFileChanged += Scanner_CurrentFileChanged;

            await scanner.StartScanAsync();

            ResultsGrid.ItemsSource =
                scanner.Results.ToList();

            ReportService report = new ReportService();

            report.GenerateReport(
                FolderTextBox.Text,
                scanner.Results.ToList(),
                scanner.Statistics);

            System.Windows.MessageBox.Show("Пошук завершено.");
        }
        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            pauseEvent.Reset();
        }

        private void ResumeButton_Click(object sender, RoutedEventArgs e)
        {
            pauseEvent.Set();
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            cancellationTokenSource?.Cancel();
        }

        private void Scanner_ProgressChanged(int value)
        {
            Dispatcher.Invoke(() =>
            {
                MainProgressBar.Value = value;
            });
        }

        private void Scanner_CurrentFileChanged(string file)
        {
            Dispatcher.Invoke(() =>
            {
                CurrentFileTextBlock.Text = file;
            });
        }
    }
}