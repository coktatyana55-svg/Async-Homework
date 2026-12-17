internal sealed class AsyncForm : Form
{
    private readonly ListBox results = new() { Dock = DockStyle.Fill, HorizontalScrollbar = true };
    private readonly Label status = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly FlowLayoutPanel actions = new() { Dock = DockStyle.Fill, AutoSize = true };
    private bool busy;

    internal AsyncForm()
    {
        Text = "TPL та асинхронність";
        ClientSize = new Size(790, 430);
        MinimumSize = new Size(520, 260);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new(12) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        layout.Controls.Add(actions, 0, 0);
        layout.Controls.Add(results, 0, 1);
        layout.Controls.Add(status, 0, 2);
        Controls.Add(layout);

        AddButton("1. Три способи запуску", () => DateTimeTasks.ShowStartsAsync(AddResult));
        AddButton("2.1. Показати дату й час", () => DateTimeTasks.ShowCurrentTimeAsync(AddResult));
        AddButton("2.2. Отримати дату й час", async () =>
        {
            var current = await DateTimeTasks.GetCurrentTimeAsync();
            AddResult($"Task<DateTime>: {current:dd.MM.yyyy HH:mm:ss}");
        });
        AddButton("3. Файли поточного року", SearchFolderAsync);
        FormClosing += (_, args) => args.Cancel = busy;
    }

    // Завдання 3. Асинхронно знайдіть файли поточного року в обраній папці,
    // виведіть їх у ListBox через контекст синхронізації та покажіть MessageBox у продовженні.
    private async Task SearchFolderAsync()
    {
        using var dialog = new FolderBrowserDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        int year = DateTime.Now.Year;
        status.Text = $"Пошук файлів за {year} рік…";
        var uiScheduler = TaskScheduler.FromCurrentSynchronizationContext();
        await YearFiles.FindAsync(dialog.SelectedPath, year).ContinueWith(completed =>
        {
            var files = completed.GetAwaiter().GetResult();
            results.Items.AddRange(files);
            status.Text = $"Знайдено файлів за {year} рік: {files.Length}.";
            MessageBox.Show(this, $"Файли визначені. Знайдено: {files.Length}.", "Пошук завершено",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }, CancellationToken.None, TaskContinuationOptions.None, uiScheduler);
    }

    private void AddResult(string line) => results.Items.Add(line);

    private void AddButton(string label, Func<Task> run)
    {
        var button = new Button { Text = label, AutoSize = true };
        button.Click += async (_, _) =>
        {
            actions.Enabled = false;
            busy = true;
            results.Items.Clear();
            status.Text = "";
            try
            {
                await run();
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                status.Text = $"Не вдалося прочитати папку. {error.Message}";
            }
            finally
            {
                busy = false;
                actions.Enabled = true;
            }
        };
        actions.Controls.Add(button);
    }
}
