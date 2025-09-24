using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace WpfApp4;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private bool switched = false;
    private bool tax = false;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Calc()
    {
        if (double.TryParse(input.Text, out double inputValue))
        {
            if (currencySelect.SelectedItem is ComboBoxItem selected && double.TryParse(selected.Tag?.ToString(), out double currencyMultiplier))
            {
                double result = 0;
                if (!switched)
                {
                    result = inputValue / currencyMultiplier;
                    if (tax)
                        result *= 0.95;
                    list.Items.Add($"{inputValue} HUF -> {result.ToString()} {selected.Content}");
                }
                else
                {
                    result = inputValue * currencyMultiplier;
                    if (tax)
                        result *= 0.95;
                    list.Items.Add($"{inputValue} {selected.Content} -> {result.ToString()} HUF");
                }
                answer.Text = result.ToString();
            }
            else
            {
                answer.Text = "";
            }
        }
        else
        {
            MessageBox.Show("Adj meg egy számot.");
        }
    }

    private void Calc_Click(object sender, RoutedEventArgs e)
    {
        Calc();
    }

    private void Del_Click(object sender, RoutedEventArgs e)
    {
        input.Text = "";
        currencySelect.SelectedIndex = 0;
        answer.Text = "";
        list.Items.Clear();
    }

    private void CheckBox_Checked(object sender, RoutedEventArgs e)
    {
        switched = true;
        Calc();
    }

    private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
    {
        switched = false;
        Calc();
    }

    private void All_Click(object sender, RoutedEventArgs e)
    {
        answer.Text = "";
        foreach (var item in currencySelect.Items)
        {
            if (item is ComboBoxItem comboBoxItem && double.TryParse(input.Text, out double inputValue) && double.TryParse(comboBoxItem.Tag?.ToString(), out double currencyMultiplier))
            {
                double result = 0;
                if (!switched)
                {
                    result = inputValue / currencyMultiplier;
                }
                else
                {
                    result = inputValue * currencyMultiplier;
                }
                answer.Text += $"{comboBoxItem.Content}: {result}\n";
            }
            else
            {
                MessageBox.Show("Adj meg egy számot.");
            }
        }
    }
    private void Tax_Checked(object sender, RoutedEventArgs e)
    {
        tax = true;
        Calc();
    }

    private void Tax_Unchecked(object sender, RoutedEventArgs e)
    {
        tax = false;
        Calc();
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Enter:
                Calc(); 
                break;

            case Key.Escape:
                input.Text = "";
                currencySelect.SelectedIndex = 0;
                answer.Text = "";
                list.Items.Clear();
                break;
        }
    }
}
