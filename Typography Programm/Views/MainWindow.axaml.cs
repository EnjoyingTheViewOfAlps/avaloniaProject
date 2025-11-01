using Avalonia.Controls;

namespace Typography_Programm.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            MainContentControl.Content = new AuthPage();
        }

        //Btns
        public void btnAuth_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if(!(MainContentControl.Content is AuthPage))
                MainContentControl.Content = new AuthPage();
        }
        public void btnReg_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (!(MainContentControl.Content is RegPage))
                MainContentControl.Content = new RegPage();
        }
    }
}