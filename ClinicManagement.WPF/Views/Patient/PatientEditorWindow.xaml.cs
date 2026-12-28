using ClinicManagement.WPF.ViewModels.Patient;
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
using System.Windows.Shapes;

namespace ClinicManagement.WPF.Views.Patient
{
    /// <summary>
    /// Interaction logic for PatientEditorWindow.xaml
    /// </summary>
    public partial class PatientEditorWindow : Window
    {
        public PatientEditorWindow(PatientEditorViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.RequestClose += result =>
            {
                DialogResult = result;
                Close();
            };
        }
    }
}
