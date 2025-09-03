using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CalculatorCore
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

        // Metodo de efecto hover rojo de boton cerrar
        private void Cerrar_MouseEnter(object sender, MouseEventArgs e)
        {
            Cerrar.Background = new BrushConverter().ConvertFrom("#F55353") as Brush;
        }

        // Metodo de efecto hover transparente de boton cerrar
        private void Cerrar_MouseLeave(object sender, MouseEventArgs e)
        {
            Cerrar.Background = Brushes.Transparent;
        }

        // Metodo de efecto hover gris de boton minimizar
        private void Minimizar_MouseEnter(object sender, MouseEventArgs e)
        {
            Minimizar.Background = new BrushConverter().ConvertFrom("#403A3B") as Brush;
        }

        // Metodo de efecto hover transparente de boton minimizar
        private void Minimizar_MouseLeave(object sender, MouseEventArgs e)
        {
            Minimizar.Background = Brushes.Transparent;
        }

        // Metodo para cerrar ventana
        private void Cerrar_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Close();
        }

        // Metodo para minimizar ventana
        private void Minimizar_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        // Metodo para arrastrar ventana
        private void Barra_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                DragMove();
            }
        }

        // Evento para boton DEL
        private void BtnDel_Click(object sender, RoutedEventArgs e)
        {
            Resultado.Content = "0";
        }

        // Evento para agregar 7 a resultado
        private void BtnSiete_Click(object sender, RoutedEventArgs e)
        {
            if (Resultado.Content.ToString() == "0") Resultado.Content = "7";
            else Resultado.Content += "7";
        }

        // Evento para agregar 8 a resultado
        private void BtnOcho_Click(object sender, RoutedEventArgs e)
        {
            if (Resultado.Content.ToString() == "0") Resultado.Content = "8";
            else Resultado.Content += "8";
        }

        // Evento para agregar 9 a resultado
        private void BtnNueve_Click(object sender, RoutedEventArgs e)
        {
            if (Resultado.Content.ToString() == "0") Resultado.Content = "9";
            else Resultado.Content += "9";
        }

        // Evento para agregar 4 a resultado
        private void BtnCuatro_Click(object sender, RoutedEventArgs e)
        {
            if (Resultado.Content.ToString() == "0") Resultado.Content = "4";
            else Resultado.Content += "4";
        }

        // Evento para agregar 5 a resultado
        private void BtnCinco_Click(object sender, RoutedEventArgs e)
        {
            if (Resultado.Content.ToString() == "0") Resultado.Content = "5";
            else Resultado.Content += "5";
        }

        // Evento para agregar 6 a resultado
        private void BtnSeis_Click(object sender, RoutedEventArgs e)
        {
            if (Resultado.Content.ToString() == "0") Resultado.Content = "6";
            else Resultado.Content += "6";
        }

        // Evento para agregar 1 a resultado
        private void BtnUno_Click(object sender, RoutedEventArgs e)
        {
            if (Resultado.Content.ToString() == "0") Resultado.Content = "1";
            else Resultado.Content += "1";
        }

        // Evento para agregar 2 a resultado
        private void BtnDos_Click(object sender, RoutedEventArgs e)
        {
            if (Resultado.Content.ToString() == "0") Resultado.Content = "2";
            else Resultado.Content += "2";
        }

        // Evento para agregar 1 a resultado
        private void BtnTres_Click(object sender, RoutedEventArgs e)
        {
            if (Resultado.Content.ToString() == "0") Resultado.Content = "3";
            else Resultado.Content += "3";
        }
    }
}
