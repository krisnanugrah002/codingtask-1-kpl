namespace DependencyInjection.MethodInjection;

public class Logger
{
    public void Log(string message)
    {
        var service = new EmailMessageService();
        service.Send("Log: " + message);
    }
 
    public void SaveToDisk(string message)
    {
        // Mensimulasikan penyimpanan log ke file lokal (tanpa dependency eksternal)
        // Tidak membutuhkan MessageService.
        Console.WriteLine("Saved to disk: " + message);
    }
}
