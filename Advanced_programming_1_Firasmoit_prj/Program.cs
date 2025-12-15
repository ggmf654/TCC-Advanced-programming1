using Advanced_programming_1_Firasmoit_prj.Interfaces;
using Advanced_programming_1_Firasmoit_prj.Services;
using Advanced_programming_1_Firasmoit_prj.Forms;

namespace Advanced_programming_1_Firasmoit_prj;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
        var imageDirectory = Path.Combine(dataDirectory, "Images");
        Directory.CreateDirectory(dataDirectory);
        Directory.CreateDirectory(imageDirectory);

        IAuthenticationService authService = new UserService(Path.Combine(dataDirectory, "users.txt"));
        ICategoryService categoryService = new CategoryService(Path.Combine(dataDirectory, "categories.txt"));
        IProductService productService = new ProductService(Path.Combine(dataDirectory, "products.txt"), categoryService);
        ICartService cartService = new CartService();
        IOrderService orderService = new OrderService(Path.Combine(dataDirectory, "orders.txt"), productService);
        IReportService reportService = new ReportService(orderService);

        var loginForm = new LoginForm(authService, categoryService, productService, cartService, orderService, reportService, imageDirectory);
        Application.Run(loginForm);
    }
}