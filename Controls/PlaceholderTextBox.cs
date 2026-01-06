using System.Windows;
using System.Windows.Controls;

namespace AIES.Monitor.Controls
{
    public class PlaceholderTextBox : TextBox
    {
        public static readonly DependencyProperty PlaceholderProperty =
            DependencyProperty.Register("Placeholder", typeof(string), typeof(PlaceholderTextBox),
                new PropertyMetadata(string.Empty));

        public string Placeholder
        {
            get { return (string)GetValue(PlaceholderProperty); }
            set { SetValue(PlaceholderProperty, value); }
        }

        public PlaceholderTextBox()
        {
            // Inicializar como um TextBox normal sem funcionalidade de placeholder
            // O placeholder agora será exibido como TextBlock acima do campo
        }
    }
}