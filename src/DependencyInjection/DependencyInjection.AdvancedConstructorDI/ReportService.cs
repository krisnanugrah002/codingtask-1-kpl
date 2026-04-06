namespace DependencyInjection.AdvancedConstructorDI;

public class ReportService
{
    private TransactionFetcher _fetcher = new TransactionFetcher();
    private ReportFormatter _formatter = new ReportFormatter();
    private EmailMessageService _messenger = new EmailMessageService();

    public void GenerateMonthlyReport()
    {
        var data = _fetcher.GetData();
        var report = _formatter.Format(data);
        _messenger.Send(report);
    }
}
