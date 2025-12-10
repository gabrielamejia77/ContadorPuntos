using ContadorPuntos;
using Microsoft.Maui.Controls;

namespace ContadorPuntos;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new MainPage());
    }
}