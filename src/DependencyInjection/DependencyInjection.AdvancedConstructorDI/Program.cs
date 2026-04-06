namespace DependencyInjection.AdvancedConstructorDI;

public class Program
{
    public static void Main()
    {
        var service = new ReportService();
        service.GenerateMonthlyReport();

        // Isikan kode yang menggunakan constructor injection
        
    }
}