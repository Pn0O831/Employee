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
using EmployeeClient.Models;
using EmployeeClient.Services;
using System.Windows;

namespace EmployeeClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly EmployeeApiService _service;
        public MainWindow()
        {
            InitializeComponent();
            _service = new EmployeeApiService();
            LoadEmployees();
        }

        //一覧取得
        private async Task LoadEmployees()
        {
            dgEmployees.ItemsSource = await _service.GetAllAsync();
        }

        //追加
        private async void Add_Click(object sender, RoutedEventArgs e)
        {
            var employee = new Employee
            {
                Name = txtName.Text,
                Department = txtDepartment.Text,
                HireDate = dpHireDate.SelectedDate ?? DateTime.Now
            };
            await _service.AddAsync(employee);
            await LoadEmployees();
        }

        //更新
        private async void Update_Click(object sender, RoutedEventArgs e)
        {
            if (dgEmployees.SelectedItem is Employee selectedEmployee)
            {
                selectedEmployee.Name = txtName.Text;
                selectedEmployee.Department = txtDepartment.Text;
                selectedEmployee.HireDate = dpHireDate.SelectedDate ?? selectedEmployee.HireDate;
                await _service.UpdateAsync(selectedEmployee);
               await LoadEmployees();
            }
        }

        //削除
        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (dgEmployees.SelectedItem is Employee selectedEmployee)
            {
                await _service.DeleteAsync(selectedEmployee.Id);
                await LoadEmployees();
            }
        }

        //再読み込み
        private void Reload_Click(object sender, RoutedEventArgs e)
        {
            LoadEmployees();
        }


    }
}