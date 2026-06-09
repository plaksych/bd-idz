using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;
using DatabaseIDZ.Data;
using DatabaseIDZ.Models;

namespace DatabaseIDZ.Views
{
    public partial class ReportView : UserControl
    {
        private TechServiceContext _context;

        public ReportView()
        {
            _context = new TechServiceContext();
            InitializeComponent();
            
            // Set default period: last 30 days
            StartDatePicker.SelectedDate = DateTime.Today.AddDays(-30);
            EndDatePicker.SelectedDate = DateTime.Today;
            
            LoadReport();
        }

        private void LoadReport()
        {
            if (StartDatePicker == null || EndDatePicker == null || _context == null) return;
            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null) return;
            
            DateTime start = StartDatePicker.SelectedDate.Value.Date;
            DateTime end = EndDatePicker.SelectedDate.Value.Date;

            try
            {
                // Fetch bills in period
                var bills = _context.Bills
                    .Include(b => b.IdBookingNavigation)
                    .Where(b => b.DateBill >= DateOnly.FromDateTime(start) && b.DateBill <= DateOnly.FromDateTime(end))
                    .ToList();

                // Compute metrics
                decimal totalRevenue = 0;
                foreach (var bill in bills)
                {
                    // Convert money type (decimal or string representation depending on scaffold)
                    // money usually maps to decimal in EF Core. Let's cast it
                    totalRevenue += Convert.ToDecimal(bill.PayBill);
                }

                int billedCount = bills.Count;
                
                // Count active bookings in database
                int activeCount = _context.Bookings.Count(b => b.StatusBooking == "В процессе");

                decimal avgBill = billedCount > 0 ? totalRevenue / billedCount : 0;

                // Update UI text
                TotalRevenueText.Text = $"{totalRevenue:N2} руб.";
                BilledOrdersText.Text = billedCount.ToString();
                ActiveOrdersText.Text = activeCount.ToString();
                AvgBillText.Text = $"{avgBill:N2} руб.";

                // Generate daily data for chart
                var dailyData = bills
                    .GroupBy(b => b.DateBill)
                    .Select(g => new
                    {
                        Date = g.Key.ToDateTime(TimeOnly.MinValue),
                        Revenue = g.Sum(b => Convert.ToDecimal(b.PayBill))
                    })
                    .OrderBy(x => x.Date)
                    .ToList();

                // Draw chart
                DrawChart(dailyData, start, end);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка формирования отчета: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DrawChart(System.Collections.IList dataList, DateTime start, DateTime end)
        {
            ChartCanvas.Children.Clear();

            int canvasWidth = 700;
            int canvasHeight = 250;
            
            // Drawing boundaries
            double plotXStart = 60;
            double plotXEnd = 670;
            double plotYStart = 20;
            double plotYEnd = 200;

            // Draw axes
            Line xAxis = new Line
            {
                X1 = plotXStart,
                Y1 = plotYEnd,
                X2 = plotXEnd,
                Y2 = plotYEnd,
                Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#374151")),
                StrokeThickness = 1.5
            };
            ChartCanvas.Children.Add(xAxis);

            Line yAxis = new Line
            {
                X1 = plotXStart,
                Y1 = plotYStart,
                X2 = plotXStart,
                Y2 = plotYEnd,
                Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#374151")),
                StrokeThickness = 1.5
            };
            ChartCanvas.Children.Add(yAxis);

            // Cast dynamic list
            var chartPoints = new List<(DateTime Date, decimal Value)>();
            foreach (dynamic item in dataList)
            {
                chartPoints.Add((item.Date, item.Revenue));
            }

            if (chartPoints.Count == 0)
            {
                // No data text
                TextBlock noDataText = new TextBlock
                {
                    Text = "Нет данных по оплатам за выбранный период",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6B7280")),
                    FontSize = 14,
                    FontWeight = FontWeights.Medium
                };
                Canvas.SetLeft(noDataText, 200);
                Canvas.SetTop(noDataText, 100);
                ChartCanvas.Children.Add(noDataText);
                return;
            }

            decimal maxValue = chartPoints.Max(p => p.Value);
            if (maxValue == 0) maxValue = 1;

            // Draw Y-axis gridlines and labels (0, max/2, max)
            decimal[] yTicks = { 0, maxValue / 2, maxValue };
            foreach (var tick in yTicks)
            {
                double ratio = (double)(tick / maxValue);
                double yPos = plotYEnd - (ratio * (plotYEnd - plotYStart));

                // Grid line
                if (tick > 0)
                {
                    Line gridLine = new Line
                    {
                        X1 = plotXStart,
                        Y1 = yPos,
                        X2 = plotXEnd,
                        Y2 = yPos,
                        Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#22222B")),
                        StrokeDashArray = new DoubleCollection { 4, 4 },
                        StrokeThickness = 1
                    };
                    ChartCanvas.Children.Add(gridLine);
                }

                // Label
                TextBlock label = new TextBlock
                {
                    Text = $"{tick:N0}",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9CA3AF")),
                    FontSize = 10,
                    TextAlignment = TextAlignment.Right,
                    Width = 50
                };
                Canvas.SetLeft(label, 5);
                Canvas.SetTop(label, yPos - 6);
                ChartCanvas.Children.Add(label);
            }

            // Draw data series (Premium Indigo Line Chart with markers)
            Polyline line = new Polyline
            {
                Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6366F1")),
                StrokeThickness = 3,
                StrokeLineJoin = PenLineJoin.Round
            };

            double stepX = (plotXEnd - plotXStart) / Math.Max(1, chartPoints.Count - 1);

            for (int i = 0; i < chartPoints.Count; i++)
            {
                var pt = chartPoints[i];
                double x = plotXStart + (i * stepX);
                double ratio = (double)(pt.Value / maxValue);
                double y = plotYEnd - (ratio * (plotYEnd - plotYStart));

                line.Points.Add(new Point(x, y));

                // Draw Marker Dot
                Ellipse dot = new Ellipse
                {
                    Width = 8,
                    Height = 8,
                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3B82F6")),
                    Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F9FAFB")),
                    StrokeThickness = 1.5,
                    ToolTip = $"{pt.Date:dd.MM.yyyy}: {pt.Value:N2} руб."
                };
                Canvas.SetLeft(dot, x - 4);
                Canvas.SetTop(dot, y - 4);
                ChartCanvas.Children.Add(dot);

                // Draw date label for every 3rd point or if total points are few
                if (chartPoints.Count <= 8 || i % (chartPoints.Count / 5 + 1) == 0 || i == chartPoints.Count - 1)
                {
                    TextBlock dateLabel = new TextBlock
                    {
                        Text = pt.Date.ToString("dd.MM"),
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9CA3AF")),
                        FontSize = 9,
                        HorizontalAlignment = HorizontalAlignment.Center
                    };
                    Canvas.SetLeft(dateLabel, x - 12);
                    Canvas.SetTop(dateLabel, plotYEnd + 5);
                    ChartCanvas.Children.Add(dateLabel);
                }
            }

            ChartCanvas.Children.Add(line);
        }

        private void Period_Changed(object sender, SelectionChangedEventArgs e)
        {
            LoadReport();
        }

        private void ShowReport_Click(object sender, RoutedEventArgs e)
        {
            _context = new TechServiceContext();
            LoadReport();
        }

        private void PrintReport_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                // Temporarily adjust scale or print the view visual
                printDialog.PrintVisual(this, "Аналитический отчет по выручке");
            }
        }
    }
}
