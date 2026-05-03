namespace var_8_forms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void startAsync_Click(object sender, EventArgs e)
        {
            startAsync.Enabled = false;
            startSync.Enabled = false;
            progressBar1.Value = 0;
            progressBar1.Style = ProgressBarStyle.Marquee;

            lstLogs.Items.Clear();
            lblStatus.Text = "Статус: Виконуються задачі...";
            lstLogs.Items.Add("=== Старт ===");

            using CancellationTokenSource cts = new CancellationTokenSource();
            try
            {
                Task<string> task1 = SimulateWorkAsync("Задача 1", cts.Token);
                Task<string> task2 = SimulateWorkAsync("Задача 2", cts.Token);
                Task<string> task3 = SimulateWorkAsync("Задача 3", cts.Token);

                Task<string>[] tasks = { task1, task2, task3 };

                Task<string> firstCompletedTask = await Task.WhenAny(tasks);

                string winner = await firstCompletedTask;

                lblStatus.Text = $"Перша виконана задача {winner}!";
                lstLogs.Items.Add($"[УСПІХ] Зафіксовано завершення першої задачі: {winner}");

                cts.Cancel();
                lstLogs.Items.Add("Сигнал скасування надіслано іншим задачам.");
            }
            catch (Exception ex)
            {
                lstLogs.Items.Add($"Помилка: {ex.Message}");
            }
            finally
            {
                progressBar1.Value = 100;
                progressBar1.Style = ProgressBarStyle.Blocks;

                startAsync.Enabled = true;
                startSync.Enabled = true;
                lstLogs.Items.Add("=== Готово ===");
            }
        }

        private void startSync_Click(object sender, EventArgs e)
        {
            startAsync.Enabled = false;
            startSync.Enabled = false;
            progressBar1.Value = 0;
            progressBar1.Style = ProgressBarStyle.Marquee;
            
            lstLogs.Items.Clear();
            lblStatus.Text = "Статус: Виконуються задачі...";
            lstLogs.Items.Add("=== Старт ===");

            this.Refresh();

            using CancellationTokenSource cts = new CancellationTokenSource();
            try
            {
                Task<string> task1 = Task.Run(() => SimulateWorkAsync("Задача 1", cts.Token));
                Task<string> task2 = Task.Run(() => SimulateWorkAsync("Задача 2", cts.Token));
                Task<string> task3 = Task.Run(() => SimulateWorkAsync("Задача 3", cts.Token));

                Task<string>[] tasks = { task1, task2, task3 };
                
                int firstCompletedTask = Task.WaitAny(tasks);

                string winner = tasks[firstCompletedTask].Result;

                lblStatus.Text = $"Перша виконана задача {winner}!";
                lstLogs.Items.Add($"[УСПІХ] Зафіксовано завершення першої задачі: {winner}");

                cts.Cancel();
                lstLogs.Items.Add("Сигнал скасування надіслано іншим задачам.");
            }
            catch (Exception ex)
            {
                lstLogs.Items.Add($"Помилка: {ex.Message}");
            }
            finally
            {
                progressBar1.Value = 100;
                progressBar1.Style = ProgressBarStyle.Blocks;

                startAsync.Enabled = true;
                startSync.Enabled = true;
                lstLogs.Items.Add("=== Готово ===");
            }
        }

        private async Task<string> SimulateWorkAsync(string taskName, CancellationToken token)
        {
            try
            {
                Random rnd = new Random();
                int delayMs = rnd.Next(2000, 6000);

                BeginInvoke(new Action(() => lstLogs.Items.Add($"[{taskName} ({delayMs / 1000.0:0.00} сек)] Початок роботи...")));

                await Task.Delay(delayMs, token);

                BeginInvoke(new Action(() => lstLogs.Items.Add($"[{taskName}] ЗАВЕРШЕНО.")));
                return taskName;
            }
            catch (TaskCanceledException)
            {
                BeginInvoke(new Action(() => lstLogs.Items.Add($"[{taskName}] СКАСОВАНО.")));
                throw;
            }
        }

    }
}
