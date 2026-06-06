using System.Windows;
using System.Windows.Input;

namespace TaskManager.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void TaskInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                var vm = (ViewModels.MainViewModel)DataContext;
                if (vm.AddTaskCommand.CanExecute(null))
                    vm.AddTaskCommand.Execute(null);
            }
        }
    }
}
