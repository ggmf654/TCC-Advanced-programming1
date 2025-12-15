using System.ComponentModel;
using Advanced_programming_1_Firasmoit_prj.Interfaces;
using Advanced_programming_1_Firasmoit_prj.Models;

namespace Advanced_programming_1_Firasmoit_prj.Forms;

public partial class MainForm : Form
{
    private readonly User _currentUser;
    private readonly IAuthenticationService _authenticationService;
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;
    private readonly ICartService _cartService;
    private readonly IOrderService _orderService;
    private readonly IReportService _reportService;
    private readonly string _imageDirectory;

    private Panel _navPanel = null!;
    private Panel _contentPanel = null!;

    private Panel _dashboardPanel = null!;
    private Panel _categoriesPanel = null!;
    private Panel _productsPanel = null!;
    private Panel _cartPanel = null!;

    private Label _lblWelcome = null!;
    private Label _lblTotalCategories = null!;
    private Label _lblTotalProducts = null!;
    private Label _lblTotalOrders = null!;
    private Label _lblTotalSales = null!;
    private Label _lblTotalProfit = null!;
    private Label _lblTodaySales = null!;
    private Label _lblMonthSales = null!;

    // Categories controls
    private DataGridView _gridCategories = null!;
    private TextBox _txtCategoryName = null!;
    private TextBox _txtCategoryDesc = null!;

    // Products controls
    private DataGridView _gridProducts = null!;
    private ComboBox _comboCategories = null!;
    private ComboBox _comboFilterCategory = null!;
    private TextBox _txtSearchProduct = null!;
    private TextBox _txtProductName = null!;
    private TextBox _txtProductDesc = null!;
    private NumericUpDown _numProductQty = null!;
    private NumericUpDown _numProductPrice = null!;
    private TextBox _txtImagePath = null!;
    private List<Product> _cachedProducts = new();

    // Cart controls
    private DataGridView _gridCartProducts = null!;
    private DataGridView _gridCartItems = null!;
    private NumericUpDown _numCartQty = null!;
    private Label _lblCartTotal = null!;
    private TextBox _txtCustomerName = null!;
    private TextBox _txtCartSearch = null!;
    private ComboBox _comboCartFilterCategory = null!;
    private List<Product> _cartProductsCache = new();

    public MainForm(
        User user,
        IAuthenticationService authenticationService,
        ICategoryService categoryService,
        IProductService productService,
        ICartService cartService,
        IOrderService orderService,
        IReportService reportService,
        string imageDirectory)
    {
        _currentUser = user;
        _authenticationService = authenticationService;
        _categoryService = categoryService;
        _productService = productService;
        _cartService = cartService;
        _orderService = orderService;
        _reportService = reportService;
        _imageDirectory = imageDirectory;
        InitializeComponent();
        LoadDashboard();
    }

    // Parameterless constructor to let the designer open without injecting services.
    public MainForm()
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            InitializeComponent();
            return;
        }

        throw new InvalidOperationException("Use the constructor with service dependencies.");
    }

    private void InitializeComponent()
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        Text = "Warehouse Management System";
        Width = 1100;
        Height = 700;
        StartPosition = FormStartPosition.CenterScreen;

        _navPanel = new Panel { Dock = DockStyle.Left, Width = 180, BackColor = Color.Gainsboro };
        _contentPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };

        _lblWelcome = new Label { Text = $"Logged in: {_currentUser.Username} ({_currentUser.Role})", AutoSize = true, Top = 10, Left = 10 };
        _contentPanel.Controls.Add(_lblWelcome);

        var btnDashboard = BuildNavButton("Dashboard", 20, (_, _) => ShowPanel(_dashboardPanel));
        var btnCategories = BuildNavButton("Categories", 60, (_, _) => { ShowPanel(_categoriesPanel); LoadCategories(); });
        var btnProducts = BuildNavButton("Products", 100, (_, _) => { ShowPanel(_productsPanel); LoadProducts(); LoadCategoryOptions(); });
        var btnCart = BuildNavButton("Shopping Cart", 140, (_, _) => { ShowPanel(_cartPanel); LoadCartProducts(); RefreshCart(); });
        var btnLogout = BuildNavButton("Logout", 180, (_, _) => { Close(); });

        _navPanel.Controls.Add(btnDashboard);
        _navPanel.Controls.Add(btnCategories);
        _navPanel.Controls.Add(btnProducts);
        _navPanel.Controls.Add(btnCart);
        _navPanel.Controls.Add(btnLogout);

        BuildDashboardPanel();
        BuildCategoriesPanel();
        BuildProductsPanel();
        BuildCartPanel();

        Controls.Add(_contentPanel);
        Controls.Add(_navPanel);

        ShowPanel(_dashboardPanel);
    }

    private Button BuildNavButton(string text, int top, EventHandler onClick)
    {
        var button = new Button
        {
            Text = text,
            Width = 160,
            Height = 30,
            Top = top,
            Left = 10
        };
        button.Click += onClick;
        return button;
    }

    private void BuildDashboardPanel()
    {
        _dashboardPanel = new Panel { Dock = DockStyle.Fill };
        _lblTotalCategories = new Label { Text = "Categories: 0", AutoSize = true, Top = 50, Left = 20, Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold) };
        _lblTotalProducts = new Label { Text = "Products: 0", AutoSize = true, Top = 90, Left = 20, Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold) };
        _lblTotalOrders = new Label { Text = "Orders: 0", AutoSize = true, Top = 130, Left = 20, Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold) };
        _lblTotalSales = new Label { Text = "Total Sales: 0", AutoSize = true, Top = 170, Left = 20, Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold) };
        _lblTotalProfit = new Label { Text = "Total Profit: 0", AutoSize = true, Top = 210, Left = 20, Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold) };
        _lblTodaySales = new Label { Text = "Today Sales: 0", AutoSize = true, Top = 250, Left = 20, Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold) };
        _lblMonthSales = new Label { Text = "This Month Sales: 0", AutoSize = true, Top = 290, Left = 20, Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold) };
        _dashboardPanel.Controls.Add(_lblTotalCategories);
        _dashboardPanel.Controls.Add(_lblTotalProducts);
        _dashboardPanel.Controls.Add(_lblTotalOrders);
        _dashboardPanel.Controls.Add(_lblTotalSales);
        _dashboardPanel.Controls.Add(_lblTotalProfit);
        _dashboardPanel.Controls.Add(_lblTodaySales);
        _dashboardPanel.Controls.Add(_lblMonthSales);
        _contentPanel.Controls.Add(_dashboardPanel);
    }

    private void BuildCategoriesPanel()
    {
        _categoriesPanel = new Panel { Dock = DockStyle.Fill, Visible = false };
        _gridCategories = new DataGridView { Top = 10, Left = 10, Width = 600, Height = 400, ReadOnly = true, AutoGenerateColumns = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
        _gridCategories.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Name", Width = 180 });
        _gridCategories.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "Description", Width = 380 });
        _gridCategories.CellClick += (_, _) => FillCategoryForm();

        _txtCategoryName = new TextBox { Top = 430, Left = 10, Width = 220, PlaceholderText = "Name" };
        _txtCategoryDesc = new TextBox { Top = 430, Left = 240, Width = 220, PlaceholderText = "Description" };
        var btnAdd = new Button { Text = "Add", Top = 430, Left = 470, Width = 70 };
        var btnUpdate = new Button { Text = "Update", Top = 430, Left = 550, Width = 70 };
        var btnDelete = new Button { Text = "Delete", Top = 430, Left = 630, Width = 70 };

        btnAdd.Click += (_, _) => { _categoryService.Add(_txtCategoryName.Text.Trim(), _txtCategoryDesc.Text.Trim()); LoadCategories(); ClearCategoryForm(); };
        btnUpdate.Click += (_, _) => UpdateCategory();
        btnDelete.Click += (_, _) => DeleteCategory();

        _categoriesPanel.Controls.Add(_gridCategories);
        _categoriesPanel.Controls.Add(_txtCategoryName);
        _categoriesPanel.Controls.Add(_txtCategoryDesc);
        _categoriesPanel.Controls.Add(btnAdd);
        _categoriesPanel.Controls.Add(btnUpdate);
        _categoriesPanel.Controls.Add(btnDelete);
        _contentPanel.Controls.Add(_categoriesPanel);
    }

    private void BuildProductsPanel()
    {
        _productsPanel = new Panel { Dock = DockStyle.Fill, Visible = false };

        _txtSearchProduct = new TextBox { Top = 10, Left = 10, Width = 200, PlaceholderText = "Search by name" };
        _comboFilterCategory = new ComboBox { Top = 10, Left = 220, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        _txtSearchProduct.TextChanged += (_, _) => ApplyProductFilters();
        _comboFilterCategory.SelectedIndexChanged += (_, _) => ApplyProductFilters();

        _gridProducts = new DataGridView { Top = 40, Left = 10, Width = 780, Height = 370, ReadOnly = true, AutoGenerateColumns = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
        _gridProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Name", Width = 150 });
        _gridProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "Description", Width = 200 });
        _gridProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "QuantityInStock", HeaderText = "Qty", Width = 60 });
        _gridProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Price", Width = 80 });
        _gridProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ImagePath", HeaderText = "Image", Width = 200 });
        _gridProducts.CellClick += (_, _) => FillProductForm();

        _comboCategories = new ComboBox { Top = 420, Left = 10, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        _txtProductName = new TextBox { Top = 420, Left = 200, Width = 150, PlaceholderText = "Name" };
        _txtProductDesc = new TextBox { Top = 420, Left = 360, Width = 180, PlaceholderText = "Description" };
        _numProductQty = new NumericUpDown { Top = 420, Left = 550, Width = 80, Minimum = 0, Maximum = 100000, Value = 1 };
        _numProductPrice = new NumericUpDown { Top = 420, Left = 640, Width = 80, Minimum = 1, Maximum = 100000, DecimalPlaces = 2, Increment = 1 };
        _txtImagePath = new TextBox { Top = 460, Left = 10, Width = 300, PlaceholderText = "Image path" };
        var btnBrowse = new Button { Text = "Browse", Top = 460, Left = 320, Width = 70 };
        var btnAdd = new Button { Text = "Add", Top = 500, Left = 10, Width = 80 };
        var btnUpdate = new Button { Text = "Update", Top = 500, Left = 100, Width = 80 };
        var btnDelete = new Button { Text = "Delete", Top = 500, Left = 190, Width = 80 };

        btnBrowse.Click += BrowseImage;
        btnAdd.Click += (_, _) => AddProduct();
        btnUpdate.Click += (_, _) => UpdateProduct();
        btnDelete.Click += (_, _) => DeleteProduct();

        _productsPanel.Controls.Add(_txtSearchProduct);
        _productsPanel.Controls.Add(_comboFilterCategory);
        _productsPanel.Controls.Add(_gridProducts);
        _productsPanel.Controls.Add(_comboCategories);
        _productsPanel.Controls.Add(_txtProductName);
        _productsPanel.Controls.Add(_txtProductDesc);
        _productsPanel.Controls.Add(_numProductQty);
        _productsPanel.Controls.Add(_numProductPrice);
        _productsPanel.Controls.Add(_txtImagePath);
        _productsPanel.Controls.Add(btnBrowse);
        _productsPanel.Controls.Add(btnAdd);
        _productsPanel.Controls.Add(btnUpdate);
        _productsPanel.Controls.Add(btnDelete);
        _contentPanel.Controls.Add(_productsPanel);
    }

    private void BuildCartPanel()
    {
        _cartPanel = new Panel { Dock = DockStyle.Fill, Visible = false };
        _txtCartSearch = new TextBox { Top = 10, Left = 10, Width = 200, PlaceholderText = "Search products" };
        _comboCartFilterCategory = new ComboBox { Top = 10, Left = 220, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        _txtCartSearch.TextChanged += (_, _) => ApplyCartFilters();
        _comboCartFilterCategory.SelectedIndexChanged += (_, _) => ApplyCartFilters();

        _gridCartProducts = new DataGridView { Top = 40, Left = 10, Width = 600, Height = 240, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoGenerateColumns = false };
        _gridCartProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Product", Width = 180 });
        _gridCartProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "Description", Width = 220 });
        _gridCartProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "QuantityInStock", HeaderText = "Stock", Width = 60 });
        _gridCartProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Price", Width = 80 });

        _gridCartItems = new DataGridView { Top = 270, Left = 10, Width = 760, Height = 220, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoGenerateColumns = false };
        _gridCartItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Product", Width = 160 });
        _gridCartItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductDescription", HeaderText = "Description", Width = 220 });
        var imageColumn = new DataGridViewImageColumn { HeaderText = "Image", Width = 80, ImageLayout = DataGridViewImageCellLayout.Zoom };
        imageColumn.DataPropertyName = "ImagePath";
        _gridCartItems.Columns.Add(imageColumn);
        _gridCartItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "Qty", Width = 60 });
        _gridCartItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Price", Width = 80 });
        _gridCartItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LineTotal", HeaderText = "Total", Width = 80 });
        _gridCartItems.CellFormatting += GridCartItemsOnCellFormatting;

        _numCartQty = new NumericUpDown { Top = 240, Left = 620, Width = 100, Minimum = 1, Maximum = 1000, Value = 1 };
        var btnAdd = new Button { Text = "Add To Cart", Top = 240, Left = 730, Width = 120 };
        var btnRemove = new Button { Text = "Remove", Top = 290, Left = 620, Width = 120 };
        _lblCartTotal = new Label { Text = "Total: 0", Top = 510, Left = 10, AutoSize = true, Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold) };
        _txtCustomerName = new TextBox { Top = 510, Left = 120, Width = 200, PlaceholderText = "Customer Name" };
        var btnCheckout = new Button { Text = "Checkout", Top = 510, Left = 330, Width = 120 };

        btnAdd.Click += (_, _) => AddCartItem();
        btnRemove.Click += (_, _) => RemoveCartItem();
        btnCheckout.Click += (_, _) => CheckoutCart();

        _cartPanel.Controls.Add(_txtCartSearch);
        _cartPanel.Controls.Add(_comboCartFilterCategory);
        _cartPanel.Controls.Add(_gridCartProducts);
        _cartPanel.Controls.Add(_gridCartItems);
        _cartPanel.Controls.Add(_numCartQty);
        _cartPanel.Controls.Add(btnAdd);
        _cartPanel.Controls.Add(btnRemove);
        _cartPanel.Controls.Add(_lblCartTotal);
        _cartPanel.Controls.Add(_txtCustomerName);
        _cartPanel.Controls.Add(btnCheckout);
        _contentPanel.Controls.Add(_cartPanel);
    }

    private void ShowPanel(Panel panel)
    {
        foreach (Control ctrl in _contentPanel.Controls)
        {
            if (ctrl is Panel p && p != _navPanel)
            {
                p.Visible = false;
            }
        }

        panel.Visible = true;
        panel.BringToFront();
    }

    private void LoadDashboard()
    {
        _lblTotalCategories.Text = $"Categories: {_categoryService.GetAll().Count()}";
        _lblTotalProducts.Text = $"Products: {_productService.GetAll().Count()}";
        _lblTotalOrders.Text = $"Orders: {_orderService.GetAll().Count()}";
        var summary = _reportService.CalculateFinancials();
        _lblTotalSales.Text = $"Total Sales: {summary.TotalSales:C}";
        _lblTotalProfit.Text = $"Total Profit: {summary.TotalProfit:C}";
        _lblTodaySales.Text = $"Today Sales: {summary.TodaySales:C}";
        _lblMonthSales.Text = $"This Month Sales: {summary.CurrentMonthSales:C}";
    }

    private void LoadCategories()
    {
        var categories = _categoryService.GetAll().ToList();
        _gridCategories.DataSource = categories;
    }

    private void FillCategoryForm()
    {
        if (_gridCategories.CurrentRow?.DataBoundItem is Category category)
        {
            _txtCategoryName.Text = category.Name;
            _txtCategoryDesc.Text = category.Description;
        }
    }

    private void ClearCategoryForm()
    {
        _txtCategoryName.Text = string.Empty;
        _txtCategoryDesc.Text = string.Empty;
    }

    private void UpdateCategory()
    {
        if (_gridCategories.CurrentRow?.DataBoundItem is not Category category)
        {
            return;
        }

        _categoryService.Update(category.Id, _txtCategoryName.Text.Trim(), _txtCategoryDesc.Text.Trim());
        LoadCategories();
    }

    private void DeleteCategory()
    {
        if (_gridCategories.CurrentRow?.DataBoundItem is not Category category)
        {
            return;
        }

        _categoryService.Delete(category.Id);
        LoadCategories();
    }

    private void LoadProducts()
    {
        _cachedProducts = _productService.GetAll().ToList();
        ApplyProductFilters();
        LoadDashboard();
    }

    private void ApplyProductFilters()
    {
        if (_cachedProducts == null)
        {
            return;
        }

        var nameFilter = _txtSearchProduct?.Text?.Trim() ?? string.Empty;
        var selectedCategory = _comboFilterCategory?.SelectedValue as Guid?;

        IEnumerable<Product> filtered = _cachedProducts;

        if (!string.IsNullOrWhiteSpace(nameFilter))
        {
            filtered = filtered.Where(p => p.Name.Contains(nameFilter, StringComparison.OrdinalIgnoreCase));
        }

        if (selectedCategory.HasValue && selectedCategory.Value != Guid.Empty)
        {
            filtered = filtered.Where(p => p.CategoryId == selectedCategory.Value);
        }

        _gridProducts.DataSource = filtered.ToList();
    }

    private void LoadCategoryOptions()
    {
        var categories = _categoryService.GetAll().ToList();
        _comboCategories.DataSource = categories;
        _comboCategories.DisplayMember = "Name";
        _comboCategories.ValueMember = "Id";

        var filterCategories = new List<Category> { new Category { Id = Guid.Empty, Name = "All Categories" } };
        filterCategories.AddRange(categories);
        _comboFilterCategory.DataSource = filterCategories;
        _comboFilterCategory.DisplayMember = "Name";
        _comboFilterCategory.ValueMember = "Id";
    }

    private void FillProductForm()
    {
        if (_gridProducts.CurrentRow?.DataBoundItem is not Product product)
        {
            return;
        }

        _comboCategories.SelectedValue = product.CategoryId;
        _txtProductName.Text = product.Name;
        _txtProductDesc.Text = product.Description;
        _numProductQty.Value = product.QuantityInStock;
        _numProductPrice.Value = product.UnitPrice > _numProductPrice.Maximum ? _numProductPrice.Maximum : product.UnitPrice;
        _txtImagePath.Text = product.ImagePath;
    }

    private void BrowseImage(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Images|*.jpg;*.jpeg;*.png",
            Title = "Select Product Image"
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            _txtImagePath.Text = dialog.FileName;
        }
    }

    private string CopyImageToData(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return string.Empty;
        }

        var fileName = Path.GetFileName(path);
        var dest = Path.Combine(_imageDirectory, fileName);
        File.Copy(path, dest, true);
        return dest;
    }

    private void AddProduct()
    {
        if (_comboCategories.SelectedValue is not Guid categoryId)
        {
            return;
        }

        var imagePath = CopyImageToData(_txtImagePath.Text.Trim());
        _productService.Add(categoryId, _txtProductName.Text.Trim(), _txtProductDesc.Text.Trim(), (int)_numProductQty.Value, _numProductPrice.Value, imagePath);
        LoadProducts();
    }

    private void UpdateProduct()
    {
        if (_gridProducts.CurrentRow?.DataBoundItem is not Product product)
        {
            return;
        }

        if (_comboCategories.SelectedValue is not Guid categoryId)
        {
            return;
        }

        var imagePath = CopyImageToData(_txtImagePath.Text.Trim());
        _productService.Update(product.Id, categoryId, _txtProductName.Text.Trim(), _txtProductDesc.Text.Trim(), (int)_numProductQty.Value, _numProductPrice.Value, imagePath);
        LoadProducts();
    }

    private void DeleteProduct()
    {
        if (_gridProducts.CurrentRow?.DataBoundItem is not Product product)
        {
            return;
        }

        _productService.Delete(product.Id);
        LoadProducts();
    }

    private void LoadCartProducts()
    {
        _cartProductsCache = _productService.GetAll().ToList();
        LoadCartCategoryOptions();
        ApplyCartFilters();
    }

    private void LoadCartCategoryOptions()
    {
        var categories = _categoryService.GetAll().ToList();
        var filterCategories = new List<Category> { new Category { Id = Guid.Empty, Name = "All Categories" } };
        filterCategories.AddRange(categories);
        _comboCartFilterCategory.DataSource = filterCategories;
        _comboCartFilterCategory.DisplayMember = "Name";
        _comboCartFilterCategory.ValueMember = "Id";
    }

    private void ApplyCartFilters()
    {
        if (_cartProductsCache == null)
        {
            return;
        }

        var nameFilter = _txtCartSearch?.Text?.Trim() ?? string.Empty;
        var selectedCategory = _comboCartFilterCategory?.SelectedValue as Guid?;

        IEnumerable<Product> filtered = _cartProductsCache;

        if (!string.IsNullOrWhiteSpace(nameFilter))
        {
            filtered = filtered.Where(p => p.Name.Contains(nameFilter, StringComparison.OrdinalIgnoreCase));
        }

        if (selectedCategory.HasValue && selectedCategory.Value != Guid.Empty)
        {
            filtered = filtered.Where(p => p.CategoryId == selectedCategory.Value);
        }

        _gridCartProducts.DataSource = filtered.ToList();
    }

    private void RefreshCart()
    {
        var cart = _cartService.GetActiveCart();
        _gridCartItems.DataSource = cart.Items.ToList();
        _lblCartTotal.Text = $"Total: {_cartService.GetCartTotal():C}";
    }

    private void GridCartItemsOnCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (_gridCartItems.Columns[e.ColumnIndex] is DataGridViewImageColumn && _gridCartItems.Rows[e.RowIndex].DataBoundItem is OrderItem item)
        {
            e.FormattingApplied = true;
            e.Value = LoadImageNoLock(item.ImagePath);
        }
    }

    private Image? LoadImageNoLock(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return null;
        }

        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var loaded = Image.FromStream(stream);
            return new Bitmap(loaded);
        }
        catch
        {
            return null;
        }
    }

    private void AddCartItem()
    {
        if (_gridCartProducts.CurrentRow?.DataBoundItem is not Product product)
        {
            return;
        }

        _cartService.AddToCart(product, (int)_numCartQty.Value);
        RefreshCart();
    }

    private void RemoveCartItem()
    {
        if (_gridCartItems.CurrentRow?.DataBoundItem is not OrderItem item)
        {
            return;
        }

        _cartService.RemoveFromCart(item.ProductId);
        RefreshCart();
    }

    private void CheckoutCart()
    {
        var name = _txtCustomerName.Text.Trim();
        var order = _orderService.CreateOrder(name, _cartService.GetActiveCart());
        var invoice = _reportService.BuildInvoice(order);
        MessageBox.Show(invoice, "Invoice");
        RefreshCart();
        LoadDashboard();
    }
}

