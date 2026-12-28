using ClinicManagement.WPF.ViewModels.Doctor;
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

namespace ClinicManagement.WPF.Views.Doctor
{
    /// <summary>
    /// Interaction logic for DoctorEditorWindow.xaml
    /// </summary>
    public partial class DoctorEditorWindow : Window
    {
        public DoctorEditorWindow(DoctorEditorViewModel viewModel)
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
