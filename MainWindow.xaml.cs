using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using ShoeStore.Models;

namespace ShoeStore
{
    public partial class MainWindow : Window
    {
        private StoreContext _context;
        private User _currentUser;
        private string _viewMode = "catalog";
        private List<Product> _products = new List<Product>();

        public MainWindow() { InitializeComponent(); }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var context = new StoreContext())
                {
                    var user = context.Users.Include(u => u.Role)
                        .FirstOrDefault(u => u.Login == LoginBox.Text && u.Password == PasswordBox.Password);
                    if (user == null) { LoginMessage.Text = "Неверный логин или пароль."; return; }
                    _currentUser = user;
                }
                OpenApplication();
            }
            catch (Exception ex) { LoginMessage.Text = "Не удалось подключиться к базе данных. Проверьте строку подключения и выполните SQL-скрипт.\n" + ex.Message; }
        }

        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            _currentUser = null;
            OpenApplication();
        }

        private void OpenApplication()
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            WorkPanel.Visibility = Visibility.Visible;
            string role = _currentUser == null ? "Гость" : _currentUser.Role.Name;
            CurrentUserText.Text = _currentUser == null ? "Режим: гость" : _currentUser.FullName + " — " + role;
            bool manager = role == "Менеджер" || role == "Администратор";
            bool admin = role == "Администратор";
            FilterPanel.Visibility = manager ? Visibility.Visible : Visibility.Collapsed;
            OrdersButton.Visibility = manager ? Visibility.Visible : Visibility.Collapsed;
            AddButton.Visibility = admin ? Visibility.Visible : Visibility.Collapsed;
            EditButton.Visibility = admin ? Visibility.Visible : Visibility.Collapsed;
            DeleteButton.Visibility = admin ? Visibility.Visible : Visibility.Collapsed;
            AddOrderButton.Visibility = admin ? Visibility.Visible : Visibility.Collapsed;
            EditOrderButton.Visibility = admin ? Visibility.Visible : Visibility.Collapsed;
            DeleteOrderButton.Visibility = admin ? Visibility.Visible : Visibility.Collapsed;
            CatalogHeading.Visibility = Visibility.Visible;
            OrdersHeading.Visibility = Visibility.Collapsed;
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                using (var context = new StoreContext())
                {
                    _products = context.Products.Include(p => p.Sizes).OrderBy(p => p.Name).ToList();
                    CategoryBox.ItemsSource = _products.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
                    CategoryBox.SelectedIndex = -1;
                }
                ProductCountText.Text = "Товаров: " + _products.Count;
                ApplyProductFilters();
            }
            catch (Exception ex) { MessageBox.Show("Не удалось загрузить товары из базы данных.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void ApplyProductFilters()
        {
            IEnumerable<Product> result = _products;
            bool canFilter = _currentUser != null && (_currentUser.Role.Name == "Менеджер" || _currentUser.Role.Name == "Администратор");
            if (canFilter)
            {
                string search = SearchBox.Text == null ? "" : SearchBox.Text.Trim().ToLower();
                if (search.Length > 0) result = result.Where(p => p.Name.ToLower().Contains(search) || p.Article.ToLower().Contains(search) || (p.Manufacturer ?? "").ToLower().Contains(search));
                if (CategoryBox.SelectedItem != null) result = result.Where(p => p.Category == CategoryBox.SelectedItem.ToString());
                if (SortBox.SelectedItem is ComboBoxItem)
                {
                    string sort = ((ComboBoxItem)SortBox.SelectedItem).Content.ToString();
                    if (sort == "Цена: по возрастанию") result = result.OrderBy(p => p.Price);
                    else if (sort == "Цена: по убыванию") result = result.OrderByDescending(p => p.Price);
                    else if (sort == "Скидка") result = result.OrderByDescending(p => p.DiscountPercent);
                    else result = result.OrderBy(p => p.Name);
                }
            }
            var filteredProducts = result.ToList();
            ProductsGrid.ItemsSource = filteredProducts;
            ProductCountText.Text = "Показано: " + filteredProducts.Count + " из " + _products.Count;
        }

        private void Catalog_Click(object sender, RoutedEventArgs e)
        {
            _viewMode = "catalog";
            CatalogPanel.Visibility = Visibility.Visible;
            OrdersGrid.Visibility = Visibility.Collapsed;
            CatalogHeading.Visibility = Visibility.Visible;
            OrdersHeading.Visibility = Visibility.Collapsed;
            LoadProducts();
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null || (_currentUser.Role.Name != "Менеджер" && _currentUser.Role.Name != "Администратор")) return;
            try
            {
                using (var context = new StoreContext())
                    OrdersGrid.ItemsSource = context.Orders.Include(o => o.User).Include(o => o.PickupPoint).OrderByDescending(o => o.OrderDate).ToList();
                _viewMode = "orders";
                CatalogPanel.Visibility = Visibility.Collapsed;
                OrdersGrid.Visibility = Visibility.Visible;
                CatalogHeading.Visibility = Visibility.Collapsed;
                OrdersHeading.Visibility = Visibility.Visible;
            }
            catch (Exception ex) { MessageBox.Show("Не удалось загрузить заказы.\n" + ex.Message); }
        }

        private void ProductsGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var product = e.Row.Item as Product;
            if (product != null && product.DiscountPercent > 15)
            {
                e.Row.Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(46, 139, 87));
                e.Row.Foreground = System.Windows.Media.Brushes.White;
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) { if (IsLoaded && WorkPanel.Visibility == Visibility.Visible) ApplyProductFilters(); }
        private void CategoryBox_SelectionChanged(object sender, SelectionChangedEventArgs e) { if (IsLoaded && WorkPanel.Visibility == Visibility.Visible) ApplyProductFilters(); }
        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e) { if (IsLoaded && WorkPanel.Visibility == Visibility.Visible) ApplyProductFilters(); }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var product = new Product { Article = "", Name = "", Unit = "шт.", Price = 0, DiscountPercent = 0, PhotoPath = "путь к фото" };
            if (EditProductDialog(product, true)) LoadProducts();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var selected = ProductsGrid.SelectedItem as Product;
            if (selected == null) { MessageBox.Show("Выберите товар."); return; }
            var copy = new Product { Article = selected.Article, Name = selected.Name, Unit = selected.Unit, Price = selected.Price, Supplier = selected.Supplier, Manufacturer = selected.Manufacturer, Category = selected.Category, DiscountPercent = selected.DiscountPercent, Description = selected.Description, PhotoPath = selected.PhotoPath };
            if (EditProductDialog(copy, false)) LoadProducts();
        }

        private bool EditProductDialog(Product product, bool isNew)
        {
            var dialog = new Window { Title = isNew ? "Добавление товара" : "Редактирование товара", Width = 430, Height = 590, WindowStartupLocation = WindowStartupLocation.CenterOwner, Owner = this, ResizeMode = ResizeMode.NoResize };
            var panel = new StackPanel { Margin = new Thickness(14) };
            var fields = new Dictionary<string, TextBox>();
            AddField(panel, fields, "Артикул", "Article", product.Article);
            AddField(panel, fields, "Наименование", "Name", product.Name);
            AddField(panel, fields, "Единица измерения", "Unit", product.Unit);
            AddField(panel, fields, "Цена", "Price", product.Price.ToString());
            AddField(panel, fields, "Поставщик", "Supplier", product.Supplier);
            AddField(panel, fields, "Производитель", "Manufacturer", product.Manufacturer);
            AddField(panel, fields, "Категория", "Category", product.Category);
            AddField(panel, fields, "Скидка, %", "DiscountPercent", product.DiscountPercent.ToString());
            AddField(panel, fields, "Описание", "Description", product.Description);
            AddField(panel, fields, "Фото (путь)", "PhotoPath", product.PhotoPath);
            var save = new Button { Content = "Сохранить", Margin = new Thickness(4, 12, 4, 4) };
            save.Click += (s, a) =>
            {
                decimal price, discount;
                if (string.IsNullOrWhiteSpace(fields["Article"].Text) || string.IsNullOrWhiteSpace(fields["Name"].Text) ||
                    !decimal.TryParse(fields["Price"].Text, out price) || !decimal.TryParse(fields["DiscountPercent"].Text, out discount) || price < 0 || discount < 0 || discount > 100)
                { MessageBox.Show("Проверьте артикул, название, цену и скидку."); return; }
                product.Article = fields["Article"].Text.Trim(); product.Name = fields["Name"].Text.Trim(); product.Unit = fields["Unit"].Text.Trim();
                product.Price = price; product.Supplier = fields["Supplier"].Text.Trim(); product.Manufacturer = fields["Manufacturer"].Text.Trim();
                product.Category = fields["Category"].Text.Trim(); product.DiscountPercent = discount; product.Description = fields["Description"].Text.Trim(); product.PhotoPath = fields["PhotoPath"].Text.Trim();
                try
                {
                    using (var context = new StoreContext())
                    {
                        if (isNew) context.Products.Add(product);
                        else { context.Products.Attach(product); context.Entry(product).State = EntityState.Modified; }
                        context.SaveChanges();
                    }
                    dialog.DialogResult = true; dialog.Close();
                }
                catch (Exception ex) { MessageBox.Show("Не удалось сохранить товар. Если товар новый, добавьте его размеры через БД.\n" + ex.Message); }
            };
            panel.Children.Add(save); dialog.Content = new ScrollViewer { Content = panel };
            return dialog.ShowDialog() == true;
        }

        private void AddField(Panel panel, Dictionary<string, TextBox> fields, string label, string key, string value)
        {
            panel.Children.Add(new TextBlock { Text = label, Margin = new Thickness(4, 5, 4, 0) });
            var box = new TextBox { Text = value ?? "" }; fields[key] = box; panel.Children.Add(box);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var selected = ProductsGrid.SelectedItem as Product;
            if (selected == null) { MessageBox.Show("Выберите товар."); return; }
            if (MessageBox.Show("Удалить товар " + selected.Name + " (" + selected.Article + ")?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            try
            {
                using (var context = new StoreContext())
                {
                    var product = context.Products.Find(selected.Article);
                    if (product != null) context.Products.Remove(product);
                    context.SaveChanges();
                }
                LoadProducts();
            }
            catch (Exception ex) { MessageBox.Show("Товар нельзя удалить, если он используется в заказе. Подробности:\n" + ex.Message); }
        }

        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null || _currentUser.Role.Name != "Администратор") return;
            if (EditOrderDialog(null)) Orders_Click(sender, e);
        }

        private void EditOrder_Click(object sender, RoutedEventArgs e)
        {
            var selected = OrdersGrid.SelectedItem as Order;
            if (selected == null) { MessageBox.Show("Откройте заказы и выберите заказ."); return; }
            if (EditOrderDialog(selected)) Orders_Click(sender, e);
        }

        private bool EditOrderDialog(Order selected)
        {
            bool isNew = selected == null;
            var dialog = new Window { Title = isNew ? "Добавление заказа" : "Редактирование заказа", Width = 430, Height = 410, WindowStartupLocation = WindowStartupLocation.CenterOwner, Owner = this, ResizeMode = ResizeMode.NoResize };
            var panel = new StackPanel { Margin = new Thickness(14) };
            panel.Children.Add(new TextBlock { Text = "Клиент" });
            var userBox = new ComboBox { DisplayMemberPath = "FullName", SelectedValuePath = "UserId" };
            panel.Children.Add(userBox);
            panel.Children.Add(new TextBlock { Text = "Пункт выдачи" });
            var pointBox = new ComboBox { DisplayMemberPath = "Address", SelectedValuePath = "PickupPointId" };
            panel.Children.Add(pointBox);
            panel.Children.Add(new TextBlock { Text = "Дата заказа (дд.мм.гггг)" });
            var orderDateBox = new TextBox { Text = isNew ? DateTime.Today.ToString("dd.MM.yyyy") : selected.OrderDate.ToString("dd.MM.yyyy") };
            panel.Children.Add(orderDateBox);
            panel.Children.Add(new TextBlock { Text = "Дата доставки (необязательно)" });
            var deliveryDateBox = new TextBox { Text = isNew || !selected.DeliveryDate.HasValue ? "" : selected.DeliveryDate.Value.ToString("dd.MM.yyyy") };
            panel.Children.Add(deliveryDateBox);
            panel.Children.Add(new TextBlock { Text = "Код получения" });
            var codeBox = new TextBox { Text = isNew ? "" : selected.PickupCode };
            panel.Children.Add(codeBox);
            panel.Children.Add(new TextBlock { Text = "Статус" });
            var statusBox = new ComboBox { ItemsSource = new List<string> { "Новый", "В обработке", "Завершен", "Отменен" }, IsEditable = true, Text = isNew ? "Новый" : selected.Status };
            panel.Children.Add(statusBox);
            try
            {
                using (var context = new StoreContext())
                {
                    userBox.ItemsSource = context.Users.OrderBy(u => u.FullName).ToList();
                    pointBox.ItemsSource = context.PickupPoints.OrderBy(p => p.PickupPointId).ToList();
                    if (!isNew) { userBox.SelectedValue = selected.UserId; pointBox.SelectedValue = selected.PickupPointId; }
                    else { userBox.SelectedIndex = 0; pointBox.SelectedIndex = 0; }
                }
            }
            catch (Exception ex) { MessageBox.Show("Не удалось загрузить данные для заказа.\n" + ex.Message); return false; }
            var save = new Button { Content = "Сохранить", Margin = new Thickness(4, 12, 4, 4) };
            save.Click += (sender, args) =>
            {
                DateTime orderDate, deliveryDate;
                if (userBox.SelectedValue == null || pointBox.SelectedValue == null ||
                    !DateTime.TryParse(orderDateBox.Text, out orderDate) ||
                    (!string.IsNullOrWhiteSpace(deliveryDateBox.Text) && !DateTime.TryParse(deliveryDateBox.Text, out deliveryDate)) ||
                    string.IsNullOrWhiteSpace(statusBox.Text))
                { MessageBox.Show("Заполните клиента, пункт выдачи, корректную дату заказа и статус."); return; }
                DateTime? delivery = null;
                if (!string.IsNullOrWhiteSpace(deliveryDateBox.Text)) delivery = DateTime.Parse(deliveryDateBox.Text);
                try
                {
                    using (var context = new StoreContext())
                    {
                        Order order;
                        if (isNew) { order = new Order(); context.Orders.Add(order); }
                        else { order = context.Orders.Find(selected.OrderId); if (order == null) return; }
                        order.UserId = (int)userBox.SelectedValue;
                        order.PickupPointId = (int)pointBox.SelectedValue;
                        order.OrderDate = orderDate.Date; order.DeliveryDate = delivery;
                        order.PickupCode = codeBox.Text.Trim(); order.Status = statusBox.Text.Trim();
                        context.SaveChanges();
                    }
                    dialog.DialogResult = true; dialog.Close();
                }
                catch (Exception ex) { MessageBox.Show("Не удалось сохранить заказ.\n" + ex.Message); }
            };
            panel.Children.Add(save); dialog.Content = new ScrollViewer { Content = panel };
            return dialog.ShowDialog() == true;
        }

        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            var selected = OrdersGrid.SelectedItem as Order;
            if (selected == null) { MessageBox.Show("Откройте заказы и выберите заказ."); return; }
            if (MessageBox.Show("Удалить заказ №" + selected.OrderId + "?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            try
            {
                using (var context = new StoreContext())
                {
                    var order = context.Orders.Include(o => o.Items).FirstOrDefault(o => o.OrderId == selected.OrderId);
                    if (order != null)
                    {
                        context.OrderItems.RemoveRange(order.Items.ToList());
                        context.Orders.Remove(order);
                        context.SaveChanges();
                    }
                }
                Orders_Click(sender, e);
            }
            catch (Exception ex) { MessageBox.Show("Не удалось удалить заказ.\n" + ex.Message); }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            _currentUser = null; WorkPanel.Visibility = Visibility.Collapsed; LoginPanel.Visibility = Visibility.Visible;
            LoginBox.Clear(); PasswordBox.Clear(); LoginMessage.Text = ""; CurrentUserText.Text = "Гость";
        }
    }
}
