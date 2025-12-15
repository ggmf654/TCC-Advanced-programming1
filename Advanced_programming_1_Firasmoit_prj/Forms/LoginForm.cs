using Advanced_programming_1_Firasmoit_prj.Interfaces;
using Advanced_programming_1_Firasmoit_prj.Models;

namespace Advanced_programming_1_Firasmoit_prj.Forms;

public class LoginForm : Form
{
    private readonly IAuthenticationService _authenticationService;
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;
    private readonly ICartService _cartService;
    private readonly IOrderService _orderService;
    private readonly IReportService _reportService;
    private readonly string _imageDirectory;

    private TextBox _txtUsername = null!;
    private TextBox _txtPassword = null!;
    private Button _btnLogin = null!;
    private Label _lblError = null!;

    public LoginForm(
        IAuthenticationService authenticationService,
        ICategoryService categoryService,
        IProductService productService,
        ICartService cartService,
        IOrderService orderService,
        IReportService reportService,
        string imageDirectory)
    {
        _authenticationService = authenticationService;
        _categoryService = categoryService;
        _productService = productService;
        _cartService = cartService;
        _orderService = orderService;
        _reportService = reportService;
        _imageDirectory = imageDirectory;
        InitializeComponent();
        _authenticationService.EnsureDefaultAdmin();
    }

    private void InitializeComponent()
    {
        Text = "Warehouse Login";
        Width = 360;
        Height = 240;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        var lblTitle = new Label { Text = "Warehouse Management", AutoSize = true, Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold), Top = 15, Left = 60 };
        var lblUser = new Label { Text = "Username:", Top = 60, Left = 20, AutoSize = true };
        var lblPass = new Label { Text = "Password:", Top = 100, Left = 20, AutoSize = true };

        _txtUsername = new TextBox { Top = 55, Left = 110, Width = 200 };
        _txtPassword = new TextBox { Top = 95, Left = 110, Width = 200, PasswordChar = '*' };
        _btnLogin = new Button { Text = "Login", Top = 135, Left = 110, Width = 200 };
        _lblError = new Label { Text = "", ForeColor = Color.Firebrick, AutoSize = true, Top = 170, Left = 110 };

        _btnLogin.Click += LoginClicked;

        Controls.Add(lblTitle);
        Controls.Add(lblUser);
        Controls.Add(lblPass);
        Controls.Add(_txtUsername);
        Controls.Add(_txtPassword);
        Controls.Add(_btnLogin);
        Controls.Add(_lblError);
    }

    private void LoginClicked(object? sender, EventArgs e)
    {
        _lblError.Text = string.Empty;
        try
        {
            var user = _authenticationService.Login(_txtUsername.Text.Trim(), _txtPassword.Text);
            Hide();
            var main = new MainForm(user, _authenticationService, _categoryService, _productService, _cartService, _orderService, _reportService, _imageDirectory);
            main.FormClosed += (_, _) => Close();
            main.Show();
        }
        catch (Exception ex)
        {
            _lblError.Text = ex.Message;
        }
    }
}


