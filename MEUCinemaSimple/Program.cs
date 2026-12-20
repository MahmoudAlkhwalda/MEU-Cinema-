namespace MEUCinemaSimple
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                Db.CreateDatabaseIfMissing();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not create or open the database.\nIs SQL Server Express LocalDB installed?\n\n" + ex.Message);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
