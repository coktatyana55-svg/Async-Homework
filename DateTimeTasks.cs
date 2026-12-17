internal static class DateTimeTasks
{
    // Завдання 1. Відобразіть поточні дату й час, запустивши завдання
    // трьома способами: Task.Start, Task.Factory.StartNew і Task.Run.
    // Для кожного способу використайте лямбда-вираз.
    internal static async Task ShowStartsAsync(Action<string> show)
    {
        var started = new Task<DateTime>(() => DateTime.Now);
        started.Start(TaskScheduler.Default);
        show($"Task.Start: {await started:dd.MM.yyyy HH:mm:ss}");

        var factory = Task.Factory.StartNew(() => DateTime.Now, CancellationToken.None,
            TaskCreationOptions.None, TaskScheduler.Default);
        show($"Task.Factory.StartNew: {await factory:dd.MM.yyyy HH:mm:ss}");

        var run = Task.Run(() => DateTime.Now);
        show($"Task.Run: {await run:dd.MM.yyyy HH:mm:ss}");
    }

    // Завдання 2.1. Напишіть асинхронний метод Task для відображення дати й часу.
    internal static async Task ShowCurrentTimeAsync(Action<string> show)
    {
        var current = await Task.Run(() => DateTime.Now);
        show($"Task: {current:dd.MM.yyyy HH:mm:ss}");
    }

    // Завдання 2.2. Напишіть асинхронний метод Task<T> для повернення дати й часу.
    internal static async Task<DateTime> GetCurrentTimeAsync()
    {
        return await Task.Run(() => DateTime.Now).ConfigureAwait(false);
    }
}
