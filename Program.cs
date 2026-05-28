namespace HotelManager;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowUnhandledError(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
            {
                LogUnhandledError(ex);
            }
        };

        try
        {
            HotelDatabase.EnsureCreated();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể kết nối hoặc khởi tạo SQL Server.\n" +
                "Hãy kiểm tra SQL Server LocalDB hoặc chạy file Database.sql thủ công.\n\n" +
                ex.Message,
                "Lỗi database",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        Application.Run(new LoginForm());
    }

    private static void ShowUnhandledError(Exception ex)
    {
        LogUnhandledError(ex);
        MessageBox.Show(
            "Phần mềm gặp lỗi giao diện/chức năng.\nTôi đã ghi chi tiết vào file error.log trong thư mục chạy ứng dụng.\n\n" + ex.Message,
            "Lỗi",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private static void LogUnhandledError(Exception ex)
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "error.log");
            File.AppendAllText(path, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}]\n{ex}\n\n");
        }
        catch
        {
            // Ignore logging failures so the original UI error can still be shown.
        }
    }
}
