using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace OptikRekajaya.Views
{
    public partial class InputDialog : Window
    {
        public string ResultValue { get; private set; } = "";

        public InputDialog(string prompt, string title = "Input", string defaultValue = "")
        {
            InitializeComponent();
            Title        = title;
            TxtPrompt.Text = prompt;
            if (decimal.TryParse(defaultValue, out decimal val))
                TxtInput.Text = val.ToString("N0");
            else
                TxtInput.Text = defaultValue;
            TxtInput.SelectAll();
            TxtInput.Focus();
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            ResultValue  = TxtInput.Text;
            DialogResult = true;
        }

        private void BtnBatal_Click(object sender, RoutedEventArgs e) => DialogResult = false;

        private void Currency_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9,]+$");
        }

        private void TxtInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox tb)
            {
                string raw = tb.Text.Replace(",", "");
                if (string.IsNullOrEmpty(raw)) 
                {
                    if (tb.Text != "") tb.Text = "";
                    return;
                }

                if (decimal.TryParse(raw, out decimal val))
                {
                    string formatted = val.ToString("N0");
                    if (tb.Text != formatted)
                    {
                        int caret = tb.SelectionStart;
                        int lengthBefore = tb.Text.Length;
                        tb.Text = formatted;
                        int lengthAfter = tb.Text.Length;
                        tb.SelectionStart = caret + (lengthAfter - lengthBefore);
                        if (tb.SelectionStart < 0) tb.SelectionStart = 0;
                    }
                }
            }
        }
    }
}
