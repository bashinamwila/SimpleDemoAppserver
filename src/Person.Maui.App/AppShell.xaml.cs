using Person.Maui.App.Views;

namespace Person.Maui.App;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("PersonEditPage", typeof(PersonEditPage));
    }
}
