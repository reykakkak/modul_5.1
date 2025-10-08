using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Media.Imaging;

namespace WpfImageViewer
{
    public partial class MainWindow : Window
    {
        private BitmapImage currentImage;

        public MainWindow()
        {
            InitializeComponent();

            btnOpen.Click += BtnOpen_Click;
            sliderZoom.ValueChanged += SliderZoom_ValueChanged;
        }

        private void BtnOpen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Все файлы|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                currentImage = new BitmapImage(new Uri(openFileDialog.FileName));
                imgViewer.Source = currentImage;
                sliderZoom.Value = 100;
                UpdateImageScale();
            }
        }

        private void SliderZoom_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateImageScale();
        }

        private void UpdateImageScale()
        {
            if (currentImage != null)
            {
                double scale = sliderZoom.Value / 100.0;
                imgViewer.Width = currentImage.PixelWidth * scale;
                imgViewer.Height = currentImage.PixelHeight * scale;
            }
        }
    }
}