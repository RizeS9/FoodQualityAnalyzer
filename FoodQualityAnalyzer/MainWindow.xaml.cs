using System.IO;
using System.Windows;
using System.Windows.Controls;
using Model;

namespace FoodQualityAnalyzer;

public partial class MainWindow : Window
{
    private readonly Model.FoodQualityAnalyzer _analyzer = new();
    private readonly ProductDataService _dataService;
    private readonly ReportService _reportService;
    private readonly QualityAnalysisService _analysisService = new();
    private readonly List<ProductItem> _items = new();

    public MainWindow()
    {
        InitializeComponent();

        var appDirectory = AppDomain.CurrentDomain.BaseDirectory;
        _dataService = new ProductDataService(Path.Combine(appDirectory, "Data"));
        _reportService = new ReportService(Path.Combine(appDirectory, "Reports"));

        try
        {
            LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Ошибка при загрузке данных: {ex.Message}",
                "FoodQualityAnalyzer",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void LoadProducts()
    {
        _items.Clear();

        var products = _dataService.LoadOrCreate();
        ISpreadable spreadable = (ISpreadable)_analyzer;
        _analysisService.AddManyToCollection(spreadable, products);

        foreach (var product in _analyzer.Products)
        {
            FoodProduct baseProduct = (FoodProduct)product;
            var item = new ProductItem(baseProduct);
            item.IsSelected = _analyzer.SelectedProducts.Contains(baseProduct);
            _items.Add(item);
        }

        RenumberItems();
        RefreshProductsList();
        UpdateButtonState();
    }

    private void ProductCheckBox_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not CheckBox checkBox || checkBox.DataContext is not ProductItem item)
            return;

        ProductsList.SelectedItem = item;
        DeleteIndexTextBox.Text = item.Number.ToString();
        e.Handled = false;
    }

    private void ProductCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        if (sender is not CheckBox checkBox || checkBox.DataContext is not ProductItem item)
            return;

        try
        {
            FoodProduct product = (FoodProduct)item.Product;

            if (item.IsSelected)
                _analyzer.Select(product);
            else
                _analyzer.Deselect(product);

            UpdateButtonState();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Ошибка при изменении выбора: {ex.Message}",
                "FoodQualityAnalyzer",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void ProductsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProductsList.SelectedItem is ProductItem item)
            DeleteIndexTextBox.Text = item.Number.ToString();

        UpdateButtonState();
    }

    private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
    {
        if (ProductsList.SelectedItem is not ProductItem item)
        {
            MessageBox.Show(
                "Выберите продукт в списке для удаления.",
                "FoodQualityAnalyzer",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        try
        {
            FoodProduct product = (FoodProduct)item.Product;
            IShrinkable shrinkable = (IShrinkable)_analyzer;
            shrinkable.Delete(product);

            _items.Remove(item);
            RenumberItems();
            _dataService.Save(_analyzer.Products);
            RefreshProductsList();
            UpdateButtonState();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось удалить продукт: {ex.Message}",
                "FoodQualityAnalyzer",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void DeleteByIndexButton_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(DeleteIndexTextBox.Text, out var number))
        {
            MessageBox.Show(
                "Введите номер продукта.",
                "FoodQualityAnalyzer",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        var index = number - 1;

        if (index < 0 || index >= _items.Count)
        {
            MessageBox.Show(
                $"Номер должен быть от 1 до {_items.Count}.",
                "FoodQualityAnalyzer",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        try
        {
            IShrinkable shrinkable = (IShrinkable)_analyzer;
            shrinkable.Delete(index);

            _items.RemoveAt(index);
            RenumberItems();
            _dataService.Save(_analyzer.Products);
            RefreshProductsList();
            UpdateButtonState();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось удалить продукт по номеру: {ex.Message}",
                "FoodQualityAnalyzer",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void DeleteLastProductButton_Click(object sender, RoutedEventArgs e)
    {
        if (_items.Count == 0)
            return;

        try
        {
            IShrinkable shrinkable = (IShrinkable)_analyzer;
            shrinkable.Delete();

            _items.RemoveAt(_items.Count - 1);
            RenumberItems();
            _dataService.Save(_analyzer.Products);
            RefreshProductsList();
            UpdateButtonState();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось удалить последний продукт: {ex.Message}",
                "FoodQualityAnalyzer",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void ShowQualityButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (_analyzer.SelectedProducts.Count == 0)
                return;

            var reportPath = _reportService.SaveReport(_analyzer.SelectedProducts);
            DescriptionLabel.Text = $"Последний отчёт сохранён: {Path.GetFileName(reportPath)}.";

            var chartWindow = new QualityChartWindow(_analyzer.SelectedProducts);
            chartWindow.Owner = this;
            chartWindow.Closed += (_, _) => UpdateButtonState();
            chartWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось построить отчёт: {ex.Message}",
                "FoodQualityAnalyzer",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void RenumberItems()
    {
        for (var i = 0; i < _items.Count; i++)
            _items[i].Number = i + 1;
    }

    private void RefreshProductsList()
    {
        ProductsList.ItemsSource = null;
        ProductsList.ItemsSource = _items;
    }

    private void UpdateButtonState()
    {
        var selectedCount = _analyzer.SelectedProducts.Count;
        ShowQualityButton.IsEnabled = selectedCount > 0;
        SelectionStatusLabel.Text = $"Выбрано продуктов: {selectedCount}";
        DeleteProductButton.IsEnabled = ProductsList.SelectedItem is ProductItem;
        DeleteLastProductButton.IsEnabled = _items.Count > 0;
        DeleteByIndexButton.IsEnabled = _items.Count > 0;
    }

    private class ProductItem
    {
        public ProductItem(FoodProduct product)
        {
            Product = product;
        }

        public FoodProduct Product { get; }
        public bool IsSelected { get; set; }
        public int Number { get; set; }
        public string DisplayName => $"{Number}. {((FoodProduct)Product).GetFullDescription()}";
    }
}
