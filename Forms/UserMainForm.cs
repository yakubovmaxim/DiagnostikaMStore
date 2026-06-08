using DiagnostikaMStore.Controls;
using DiagnostikaMStore.Data;
using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class UserMainForm : Form
{
    private readonly CurrentUser _user;
    private readonly ProductRepository _productRepository = new();
    private readonly List<CartItem> _cart = [];
    private readonly List<ProductCatalogCard> _productCards = [];
    private readonly FlowLayoutPanel _productsPanel = new();
    private readonly Panel _contentHost = new();
    private readonly Button _homeButton = Ui.Button("Главная");
    private readonly Button _catalogButton = Ui.Button("Каталог");
    private readonly CategoryFilterButton _categoryButton = new();
    private readonly ContextMenuStrip _categoryMenu = new();
    private readonly NumericUpDown _quantityBox = new();
    private readonly PictureBox _productImageBox = new();
    private readonly Label _detailsLabel = new();
    private readonly Button _cartButton = Ui.IconButton("\U0001F6D2");
    private readonly Label _cartBadge = new();
    private readonly ToolTip _cartToolTip = new();
    private readonly Button _addToCartButton = Ui.Button("В корзину");
    private List<Product> _products = [];
    private Product? _selectedProduct;
    private Category? _selectedCategory;
    private ProfileCard? _profileCard;
    private HomePageControl? _homePage;
    private Control? _catalogPage;

    public UserMainForm(CurrentUser user)
    {
        _user = user;
        Ui.ConfigureForm(this, "Каталог товаров", 1280, 760);
        BuildLayout();
        Resize += (_, _) =>
        {
            PositionProfileCard();
            PositionCartButton();
        };
        LoadCategories();
        LoadProducts();
        ShowHomePage();
        AutoRefresh.EveryFiveSeconds(this, LoadProducts);
    }

    private Product? SelectedProduct => _selectedProduct;

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            RowCount = 2,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        root.Controls.Add(BuildTopPanel(), 0, 0);
        _contentHost.Dock = DockStyle.Fill;
        _homePage = new HomePageControl();
        _homePage.CatalogRequested += (_, _) => ShowCatalogPage();
        _homePage.AboutRequested += (_, _) => OpenAbout();
        _catalogPage = BuildCatalogPage();
        _contentHost.Controls.Add(_catalogPage);
        _contentHost.Controls.Add(_homePage);
        root.Controls.Add(_contentHost, 0, 1);
        Controls.Add(root);
        BuildFloatingCartButton();
    }

    private Control BuildTopPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 8,
            Padding = new Padding(0, 7, 0, 7)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 124));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 58));

        panel.Controls.Add(new BrandLogoControl
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 8, 0),
            Tag = "brand-logo"
        }, 0, 0);

        _homeButton.Click += (_, _) => ShowHomePage();
        PrepareTopButton(_homeButton);
        panel.Controls.Add(_homeButton, 1, 0);

        _catalogButton.Click += (_, _) => ShowCatalogPage();
        PrepareTopButton(_catalogButton);
        panel.Controls.Add(_catalogButton, 2, 0);

        var aboutButton = Ui.Button("О нас");
        aboutButton.Click += (_, _) => OpenAbout();
        PrepareTopButton(aboutButton);
        panel.Controls.Add(aboutButton, 3, 0);

        var ordersButton = Ui.Button("Мои заказы");
        ordersButton.Click += (_, _) => new MyOrdersForm(_user).ShowDialog(this);
        PrepareTopButton(ordersButton);
        panel.Controls.Add(ordersButton, 4, 0);

        var infoButton = Ui.IconButton("i");
        PrepareSquareTopButton(infoButton);
        infoButton.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        infoButton.Click += (_, _) => OpenApplicationInfo();
        panel.Controls.Add(infoButton, 5, 0);

        panel.Controls.Add(Ui.ThemeToggleButton(), 6, 0);

        var profileButton = Ui.IconButton("\U0001F464");
        PrepareSquareTopButton(profileButton);
        profileButton.Click += (_, _) => OpenProfile();
        panel.Controls.Add(profileButton, 7, 0);

        return panel;
    }

    private void BuildFloatingCartButton()
    {
        _cartButton.Dock = DockStyle.None;
        _cartButton.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        _cartButton.Font = new Font("Segoe UI Emoji", 18F, FontStyle.Regular, GraphicsUnit.Point);
        _cartButton.Padding = new Padding(0);
        _cartButton.Size = new Size(58, 58);
        _cartButton.Tag = ButtonKind.Primary;
        Ui.ApplyButtonKind(_cartButton, ButtonKind.Primary);
        _cartButton.Click += (_, _) => OpenCart();
        Controls.Add(_cartButton);

        _cartBadge.AutoSize = false;
        _cartBadge.BackColor = Ui.Wine;
        _cartBadge.Cursor = Cursors.Hand;
        _cartBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
        _cartBadge.ForeColor = Color.White;
        _cartBadge.Size = new Size(22, 22);
        _cartBadge.Tag = "cart-badge";
        _cartBadge.Text = "0";
        _cartBadge.TextAlign = ContentAlignment.MiddleCenter;
        _cartBadge.Click += (_, _) => OpenCart();
        Controls.Add(_cartBadge);

        PositionCartButton();
        _cartButton.BringToFront();
        _cartBadge.BringToFront();
    }

    private static void PrepareTopButton(Button button)
    {
        button.Margin = new Padding(3, 0, 3, 0);
        button.Padding = new Padding(0);
        button.Tag = ButtonKind.Primary;
        Ui.ApplyButtonKind(button, ButtonKind.Primary);
    }

    private static void PrepareSquareTopButton(Button button)
    {
        button.Anchor = AnchorStyles.None;
        button.Dock = DockStyle.None;
        button.Margin = new Padding(0);
        button.Padding = new Padding(0);
        button.Size = new Size(40, 40);
        button.Tag = ButtonKind.Primary;
        Ui.ApplyButtonKind(button, ButtonKind.Primary);
    }

    private Control BuildCatalogPage()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(Ui.Header("Каталог оборудования"), 0, 0);
        panel.Controls.Add(BuildFilterPanel(), 0, 1);
        panel.Controls.Add(BuildMainArea(), 0, 2);
        return panel;
    }

    private Control BuildFilterPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));

        panel.Controls.Add(BuildCategorySelector(), 0, 0);

        panel.Controls.Add(new Label
        {
            Text = "Количество:",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(0, 0, 8, 0)
        }, 1, 0);

        _quantityBox.Dock = DockStyle.Fill;
        _quantityBox.Minimum = 1;
        _quantityBox.Maximum = 1;
        _quantityBox.Enabled = false;
        panel.Controls.Add(_quantityBox, 2, 0);

        _addToCartButton.Enabled = false;
        _addToCartButton.Click += (_, _) => AddSelectedToCart();
        panel.Controls.Add(_addToCartButton, 3, 0);

        return panel;
    }

    private Control BuildCategorySelector()
    {
        _categoryButton.Click += (_, _) => _categoryMenu.Show(
            _categoryButton,
            new Point(0, _categoryButton.Height));

        _categoryMenu.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        _categoryMenu.ShowImageMargin = false;
        return _categoryButton;
    }

    private Control BuildMainArea()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420));

        _productsPanel.AutoScroll = true;
        _productsPanel.Dock = DockStyle.Fill;
        _productsPanel.FlowDirection = FlowDirection.LeftToRight;
        _productsPanel.Margin = new Padding(0, 0, 12, 0);
        _productsPanel.Padding = new Padding(2);
        _productsPanel.WrapContents = true;
        panel.Controls.Add(_productsPanel, 0, 0);

        var detailsPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2
        };
        detailsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
        detailsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _productImageBox.Dock = DockStyle.Fill;
        _productImageBox.BackColor = Color.White;
        _productImageBox.BorderStyle = BorderStyle.FixedSingle;
        _productImageBox.SizeMode = PictureBoxSizeMode.Zoom;
        detailsPanel.Controls.Add(_productImageBox, 0, 0);

        _detailsLabel.Dock = DockStyle.Fill;
        _detailsLabel.BorderStyle = BorderStyle.FixedSingle;
        _detailsLabel.Padding = new Padding(12);
        _detailsLabel.TextAlign = ContentAlignment.TopLeft;
        detailsPanel.Controls.Add(_detailsLabel, 0, 1);

        panel.Controls.Add(detailsPanel, 1, 0);
        return panel;
    }

    private void LoadCategories()
    {
        try
        {
            var categories = _productRepository.GetCategories();
            categories.Insert(0, new Category { Id = 0, Name = "Все категории" });
            _categoryMenu.Items.Clear();

            foreach (var category in categories)
            {
                var item = new ToolStripMenuItem(category.Name)
                {
                    AutoSize = false,
                    Height = 34,
                    Width = 292
                };
                item.Click += (_, _) =>
                {
                    _selectedCategory = category;
                    _categoryButton.CategoryName = category.Name;
                    LoadProducts();
                };
                _categoryMenu.Items.Add(item);
            }

            _selectedCategory = categories[0];
            _categoryButton.CategoryName = _selectedCategory.Name;
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private void LoadProducts()
    {
        try
        {
            var selectedId = SelectedProduct?.Id;
            var selectedCategory = _selectedCategory;
            var categoryId = selectedCategory?.Id > 0 ? selectedCategory.Id : (int?)null;

            _products = _productRepository.GetProducts(categoryId: categoryId);
            RenderProductCards();

            var selected = _products.FirstOrDefault(product => product.Id == selectedId)
                ?? _products.FirstOrDefault();
            SelectProduct(selected);
            UpdateCartButton();
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private void RenderProductCards()
    {
        _productsPanel.SuspendLayout();

        var oldCards = _productCards.ToArray();
        _productCards.Clear();
        _productsPanel.Controls.Clear();
        foreach (var card in oldCards)
        {
            card.Dispose();
        }

        foreach (var product in _products)
        {
            var card = new ProductCatalogCard(product, GetAvailableForCart(product));
            card.Selected += (_, _) => SelectProduct(product);
            card.AddRequested += (_, eventArgs) =>
            {
                SelectProduct(eventArgs.Product);
                AddToCart(eventArgs.Product, eventArgs.Quantity);
            };

            _productCards.Add(card);
            _productsPanel.Controls.Add(card);
        }

        _productsPanel.ResumeLayout();
        Ui.ApplyTheme(_productsPanel);
    }

    private void SelectProduct(Product? product)
    {
        _selectedProduct = product;
        foreach (var card in _productCards)
        {
            card.SetSelected(product is not null && card.Product.Id == product.Id);
        }

        ShowSelectedDetails();
    }

    private void ShowSelectedDetails()
    {
        var product = SelectedProduct;
        if (product is null)
        {
            _detailsLabel.Text = "Выберите товар в каталоге.";
            SetProductImage(null);
            UpdateQuantityControls(null);
            return;
        }

        SetProductImage(product);
        UpdateQuantityControls(product);
        _detailsLabel.Text =
            $"Наименование: {product.Name}{Environment.NewLine}" +
            $"Категория: {product.CategoryName}{Environment.NewLine}" +
            $"Цена: {product.Price:N2} руб.{Environment.NewLine}" +
            $"В наличии: {product.Quantity} шт.{Environment.NewLine}{Environment.NewLine}" +
            $"Описание:{Environment.NewLine}{product.Description}{Environment.NewLine}{Environment.NewLine}" +
            $"Характеристики:{Environment.NewLine}{product.Characteristics}";
    }

    private void SetProductImage(Product? product)
    {
        var previous = _productImageBox.Image;
        _productImageBox.Image = product is null ? null : ProductImages.Load(product);
        previous?.Dispose();
    }

    private void UpdateQuantityControls(Product? product)
    {
        if (product is null)
        {
            _quantityBox.Enabled = false;
            _quantityBox.Maximum = 1;
            _quantityBox.Value = 1;
            _addToCartButton.Enabled = false;
            return;
        }

        var available = GetAvailableForCart(product);
        _quantityBox.Enabled = available > 0;
        _addToCartButton.Enabled = available > 0;
        _quantityBox.Maximum = Math.Max(1, available);
        _quantityBox.Value = 1;
    }

    private void AddSelectedToCart()
    {
        var product = SelectedProduct;
        if (product is null)
        {
            Ui.ShowInfo("Выберите товар.");
            return;
        }

        AddToCart(product, Convert.ToInt32(_quantityBox.Value));
    }

    private void AddToCart(Product product, int quantity)
    {
        if (product.Quantity <= 0)
        {
            Ui.ShowInfo("Товара нет на складе.");
            return;
        }

        var existing = _cart.FirstOrDefault(item => item.ProductId == product.Id);
        var currentQuantity = existing?.Quantity ?? 0;
        if (currentQuantity + quantity > product.Quantity)
        {
            Ui.ShowInfo("В корзине не может быть больше товара, чем есть на складе.");
            return;
        }

        if (existing is null)
        {
            _cart.Add(new CartItem(product, quantity));
        }
        else
        {
            existing.Quantity += quantity;
        }

        UpdateCartButton();
        RefreshProductCardAvailability();
        UpdateQuantityControls(product);
    }

    private void RefreshProductCardAvailability()
    {
        foreach (var card in _productCards)
        {
            card.SetAvailable(GetAvailableForCart(card.Product));
        }
    }

    private int GetAvailableForCart(Product product)
    {
        var alreadyInCart = _cart
            .Where(item => item.ProductId == product.Id)
            .Sum(item => item.Quantity);
        return Math.Max(0, product.Quantity - alreadyInCart);
    }

    private void OpenCart()
    {
        using var cartForm = new CartForm(_user, _cart);
        if (cartForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadProducts();
        }

        UpdateCartButton();
        RefreshProductCardAvailability();
        UpdateQuantityControls(SelectedProduct);
    }

    private void ShowHomePage()
    {
        _homePage?.BringToFront();
        StyleNavigation(_homeButton, active: true);
        StyleNavigation(_catalogButton, active: false);
    }

    private void ShowCatalogPage()
    {
        _catalogPage?.BringToFront();
        StyleNavigation(_homeButton, active: false);
        StyleNavigation(_catalogButton, active: true);
    }

    private void OpenAbout()
    {
        using var form = new AboutForm();
        form.ShowDialog(this);
    }

    private void OpenApplicationInfo()
    {
        using var form = new ApplicationInfoForm();
        form.ShowDialog(this);
    }

    private static void StyleNavigation(Button button, bool active)
    {
        button.Tag = ButtonKind.Primary;
        Ui.ApplyButtonKind(button, ButtonKind.Primary);
    }

    private void OpenProfile()
    {
        if (_profileCard is not null)
        {
            _profileCard.BringToFront();
            return;
        }

        var card = new ProfileCard(_user);
        card.BackRequested += (_, _) => CloseProfileCard();
        card.EditRequested += (_, _) => EditProfile(card);
        card.LogoutRequested += (_, _) =>
        {
            CloseProfileCard();
            Close();
        };

        _profileCard = card;
        Controls.Add(card);
        PositionProfileCard();
        Ui.ApplyTheme(card);
        card.BringToFront();
    }

    private void EditProfile(ProfileCard card)
    {
        using var editForm = new ProfileEditForm(_user);
        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            card.RefreshData();
        }
    }

    private void CloseProfileCard()
    {
        if (_profileCard is null)
        {
            return;
        }

        var card = _profileCard;
        _profileCard = null;
        Controls.Remove(card);
        card.Dispose();
    }

    private void PositionProfileCard()
    {
        if (_profileCard is null)
        {
            return;
        }

        _profileCard.Location = new Point(
            Math.Max(16, ClientSize.Width - _profileCard.Width - 24),
            Math.Max(16, (ClientSize.Height - _profileCard.Height) / 2));
    }

    private void PositionCartButton()
    {
        _cartButton.Location = new Point(
            Math.Max(20, ClientSize.Width - _cartButton.Width - 20),
            Math.Max(20, ClientSize.Height - _cartButton.Height - 20));
        _cartBadge.Location = new Point(
            _cartButton.Right - _cartBadge.Width + 6,
            Math.Max(4, _cartButton.Top - 7));
        _cartButton.BringToFront();
        _cartBadge.BringToFront();
    }

    private void UpdateCartButton()
    {
        var count = _cart.Sum(item => item.Quantity);
        _cartBadge.Text = count > 99 ? "99+" : count.ToString();
        _cartToolTip.SetToolTip(
            _cartButton,
            count == 0 ? "Корзина пуста" : $"Корзина: {count} шт.");
    }
}
