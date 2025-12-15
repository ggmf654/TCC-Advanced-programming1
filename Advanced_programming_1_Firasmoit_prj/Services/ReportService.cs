using System.Text;
using Advanced_programming_1_Firasmoit_prj.Interfaces;
using Advanced_programming_1_Firasmoit_prj.Models;

namespace Advanced_programming_1_Firasmoit_prj.Services;

public class ReportService : IReportService
{
    private readonly IOrderService _orderService;

    public ReportService(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public FinancialSummary CalculateFinancials()
    {
        var orders = _orderService.GetAll().ToList();
        var summary = new FinancialSummary
        {
            TotalOrders = orders.Count,
            TotalSales = orders.Sum(o => o.TotalAmount),
            TotalProfit = orders.Sum(o => o.TotalAmount)
        };

        var today = DateTime.Today;
        summary.TodaySales = orders.Where(o => o.CreatedOn.Date == today).Sum(o => o.TotalAmount);
        summary.CurrentMonthSales = orders
            .Where(o => o.CreatedOn.Year == today.Year && o.CreatedOn.Month == today.Month)
            .Sum(o => o.TotalAmount);

        return summary;
    }

    public string BuildMonthlyReport(int year, int month)
    {
        var orders = _orderService.GetOrdersByMonth(year, month).ToList();
        var builder = new StringBuilder();
        builder.AppendLine($"=== Monthly Report for {year}-{month:D2} ===");
        if (!orders.Any())
        {
            builder.AppendLine("No orders were recorded.");
            return builder.ToString();
        }

        decimal totalSales = 0;
        foreach (var order in orders)
        {
            builder.AppendLine($"{order.InvoiceNumber} | {order.CustomerName} | {order.CreatedOn:g} | Total: {order.TotalAmount:C}");
            totalSales += order.TotalAmount;
        }

        builder.AppendLine($"Total Orders: {orders.Count}");
        builder.AppendLine($"Total Profit: {totalSales:C}");
        return builder.ToString();
    }

    public string BuildCustomerInvoices(string customerName)
    {
        var orders = _orderService.FindOrdersByCustomer(customerName).ToList();
        var builder = new StringBuilder();
        builder.AppendLine($"=== Invoices for {customerName} ===");
        if (!orders.Any())
        {
            builder.AppendLine("No invoices found.");
            return builder.ToString();
        }

        foreach (var order in orders)
        {
            builder.AppendLine(BuildInvoice(order));
            builder.AppendLine(new string('-', 40));
        }

        return builder.ToString();
    }

    public string BuildInvoice(Order order)
    {
        var builder = new StringBuilder();
        builder.AppendLine($"Invoice: {order.InvoiceNumber}");
        builder.AppendLine($"Customer: {order.CustomerName}");
        builder.AppendLine($"Date: {order.CreatedOn:g}");
        builder.AppendLine("Items:");
        foreach (var item in order.Items)
        {
            builder.AppendLine($" - {item.ProductName} x{item.Quantity} @ {item.UnitPrice:C} = {item.LineTotal:C}");
        }

        builder.AppendLine($"Total: {order.TotalAmount:C}");
        builder.AppendLine($"Profit: {order.TotalAmount:C}");
        return builder.ToString();
    }
}

