using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Diagnostics;
using avlon01.Helpers;
using System;
using System.Threading.Tasks;

namespace avlon01;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        Debug.WriteLine("Click!");
        var imageControl = this.FindControl<Image>("ImageOnClick");
        if (imageControl == null)
        {
            Debug.WriteLine("Image control not found.");
            return;
        }

        var url = new Uri("https://upload.wikimedia.org/wikipedia/commons/4/41/NewtonsPrincipia.jpg");
        var bitmap = await ImageHelper.LoadFromWeb(url);
        if (bitmap != null)
        {
            imageControl.Source = bitmap;
            Debug.WriteLine("Image loaded and applied.");
        }
        else
        {
            Debug.WriteLine("Failed to load image.");
        }
    }
}