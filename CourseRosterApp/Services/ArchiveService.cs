namespace CourseRosterApp.Services
{
    public class ArchiveService
    {
        public void ArchiveExports()
        {
            DateTime yesterday = DateTime.Today.AddDays(-1);

            string dateFolder = yesterday.ToString("yyyy-MM-dd");

            DirectoryInfo exportFolder = new DirectoryInfo("Exports");

            DirectoryInfo archiveFolder = new DirectoryInfo("Exports/Archive/" + dateFolder);

            archiveFolder.Create();

            FileInfo[] files = exportFolder.GetFiles();

            foreach (FileInfo file in files)
            {
                if (file.Name == "roster.json" || file.Name == "roster.csv")
                {
                    file.MoveTo(Path.Combine(archiveFolder.FullName, file.Name));

                    Console.WriteLine(file.Name + " archived successfully");
                }
            }
        }
    }
}