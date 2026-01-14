using System;
using System.Windows;

namespace lab20_rpm_gelmut
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            double Z = 0;
            double N = Convert.ToDouble(N_textbox.Text);
            double K = Convert.ToDouble(K_textbox.Text);
            double p = Convert.ToDouble(p_textbox.Text);
            double x = Convert.ToDouble(x_textbox.Text);
            double f = Convert.ToDouble(f_textbox.Text);
            double y = Convert.ToDouble(y_textbox.Text);

            for (int i = 1; i <= N; i++)
            {
                for (int j = 1; j <= K; j++)
                {
                    Z += (Math.Pow(p, i) * Math.Pow(x, 3) + Math.Pow(f,j) * y*y) / (i*j);
                }
            }

            ans_label.Content = Convert.ToString(Z);
        }

        private void TextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        { }
    }
}
