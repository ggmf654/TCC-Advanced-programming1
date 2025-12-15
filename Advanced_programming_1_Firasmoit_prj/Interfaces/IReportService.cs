using Advanced_programming_1_Firasmoit_prj.Models;

namespace Advanced_programming_1_Firasmoit_prj.Interfaces;

public interface IReportService
{
    string BuildMonthlyReport(int year, int month);
    string BuildCustomerInvoices(string customerName);
    string BuildInvoice(Order order);
    FinancialSummary CalculateFinancials();
}

