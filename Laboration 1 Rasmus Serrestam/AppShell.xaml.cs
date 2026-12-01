using Laboration_1_Rasmus_Serrestam.ViewModels;
using Laboration_1_Rasmus_Serrestam.Views;

namespace Laboration_1_Rasmus_Serrestam
{
    public partial class AppShell : Shell
    {
        public AppShell(MainPage mainPage, SettingsPage settingsPage, AboutPage aboutPage)
        {
            InitializeComponent();

            var tabBar = new TabBar();

            var marketTab = new Tab {Title = "Marknad", Icon = "market.svg"};
            marketTab.Items.Add(new ShellContent {Content = mainPage, Route = "MainPage"});

            var settingsTab = new Tab{Title = "Inställningar", Icon = "settings.svg"};
            settingsTab.Items.Add(new ShellContent{Content = settingsPage, Route = "SettingsPage"});
            
            var aboutTab = new Tab{Title = "Om", Icon = "info.svg"};
            aboutTab.Items.Add(new ShellContent{Content = aboutPage, Route = "AboutPage"});

            tabBar.Items.Add(marketTab);
            tabBar.Items.Add(settingsTab);
            tabBar.Items.Add(aboutTab);

            Items.Add(tabBar);


            Routing.RegisterRoute("ItemDetailsPage", typeof(ItemDetailsPage));
            Routing.RegisterRoute("AddEditItemPage", typeof(AddEditItemPage));
        }
    }
}
