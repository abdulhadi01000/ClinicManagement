using System;
using System.Collections.Generic;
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

namespace SimpleClinic.WPF.Views.Person
{
    /// <summary>
    /// Interaction logic for PersonFormControl.xaml
    /// </summary>
    public partial class PersonFormControl : UserControl
    {
        public PersonFormControl()
        {
            InitializeComponent();
        }

        private void CountryComboBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is ComboBox comboBox)
                comboBox.IsDropDownOpen = true;
        }
        private void CountryComboBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is not ComboBox comboBox) return;
            var vm = DataContext as ViewModels.Person.PersonFormViewModel;

            switch (e.Key)
            {
                case Key.Down:
                case Key.Up:
                    if (comboBox.Items.Count == 0) return;

                    if (vm is not null) vm.IsNavigatingCountries = true;
                    try
                    {
                        comboBox.IsDropDownOpen = true;

                        int count = comboBox.Items.Count;
                        int index = comboBox.SelectedIndex;

                        if (e.Key == Key.Down)
                            index = index < count - 1 ? index + 1 : 0;
                        else
                            index = index > 0 ? index - 1 : count - 1;

                        comboBox.SelectedIndex = index;
                    }
                    finally
                    {
                        if (vm is not null) vm.IsNavigatingCountries = false;
                    }
                    e.Handled = true;
                    break;

                case Key.Enter when comboBox.IsDropDownOpen:
                    if (comboBox.SelectedIndex < 0 && comboBox.Items.Count > 0)
                        comboBox.SelectedIndex = 0;

                    comboBox.IsDropDownOpen = false;
                    e.Handled = true;
                    break;
            }
        }
    }
}
