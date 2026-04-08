using System;
using System.IO;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaApplication8.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
     [ObservableProperty] private Bitmap _imageField;
     [ObservableProperty] private TimeSpan _time;
     [ObservableProperty] private double _scale;
     public MainWindowViewModel()
     {
          _scale = 1;
          _time = new TimeSpan(0, 0, 1);
          _imageField = new Bitmap( Environment.CurrentDirectory + "/field.jpg");
          
     }
}