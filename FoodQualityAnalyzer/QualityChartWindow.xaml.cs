using System.Windows;
using Model;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace FoodQualityAnalyzer;

public partial class QualityChartWindow : Window
{
    public QualityChartWindow(IReadOnlyList<FoodProduct> products)
    {
        InitializeComponent();

        try
        {
            ChartDescriptionLabel.Text = $"Показано продуктов: {products.Count}";
            PlotView.Model = CreatePlotModel(products);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Ошибка при построении диаграммы: {ex.Message}",
                "FoodQualityAnalyzer",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Close();
        }
    }

    private static PlotModel CreatePlotModel(IReadOnlyList<FoodProduct> products)
    {
        var plotModel = new PlotModel { Title = "Качество продуктов" };

        var categoryAxis = new CategoryAxis
        {
            Position = AxisPosition.Left
        };

        var valueAxis = new LinearAxis
        {
            Position = AxisPosition.Bottom,
            Minimum = 0,
            Maximum = 100,
            Title = "Качество"
        };

        var barSeries = new BarSeries();

        foreach (var product in products)
        {
            FoodProduct baseProduct = (FoodProduct)product;
            categoryAxis.Labels.Add(baseProduct.Name);
            barSeries.Items.Add(new BarItem { Value = baseProduct.GetQuality() });
        }

        plotModel.Axes.Add(categoryAxis);
        plotModel.Axes.Add(valueAxis);
        plotModel.Series.Add(barSeries);

        return plotModel;
    }
}
