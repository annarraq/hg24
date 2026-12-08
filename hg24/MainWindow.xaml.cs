using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Lab1
{
    public partial class MainWindow : Window
    {
        private int btnCount = 0;
        private int txtCount = 0;
        private int lblCount = 0;

        public MainWindow()
        {
            InitializeComponent();

            Panel1.MouseDown += Panel1_MouseDown;
            Panel2.MouseDown += Panel2_MouseDown;
            Panel3.MouseDown += Panel3_MouseDown;
        }

        private void Panel1_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Button btn = new Button();
            btn.Content = "Кнопка " + (++btnCount);
            btn.Margin = new Thickness(5);
            btn.Height = 30;
            StackPanel2.Children.Add(btn);
        }

        private void Panel2_MouseDown(object sender, MouseButtonEventArgs e)
        {
            TextBox txt = new TextBox();
            txt.Margin = new Thickness(5);
            txt.Height = 30;
            StackPanel3.Children.Add(txt);
            txtCount++;
        }

        private void Panel3_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Label lbl = new Label();
            lbl.Content = "Метка " + (++lblCount);
            lbl.Margin = new Thickness(5);
            StackPanel1.Children.Add(lbl);
        }
    }
}