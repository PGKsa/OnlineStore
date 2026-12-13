namespace OnlineStore
{
    internal static class Program
    {
        public static Account? CurrentUser { get; set; }
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            // Show database and other UI errors as a message instead of crashing
            Application.ThreadException += (s, e) => MessageBox.Show(e.Exception.Message, "Error");
            Application.Run(new Login());
        }
    }
}
