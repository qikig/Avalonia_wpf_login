using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace WpfLoginApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // 窗口拖动支持
            this.MouseDown += Window_MouseDown;

            // 回车键登录支持
            this.KeyDown += MainWindow_KeyDown;

            // 初始化焦点
            Loaded += (s, e) => txtUsername.Focus();
        }

        // 窗口拖动
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        // 回车键登录
        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                LoginButton_Click(sender, e);
            }
        }

        // 最小化按钮
        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        // 关闭按钮
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // 登录按钮点击事件
        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            // 输入验证
            if (string.IsNullOrEmpty(username))
            {
                ShowErrorMessage("请输入用户名");
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                ShowErrorMessage("请输入密码");
                return;
            }

            // 禁用登录按钮
            btnLogin.IsEnabled = false;
            btnLogin.Content = "登录中...";

            // 模拟登录过程
            bool loginSuccess = await SimulateLoginAsync(username, password);

            if (loginSuccess)
            {
                // 登录成功
                HideErrorMessage();
                await ShowSuccessAnimation();

                // 这里可以打开主窗口
                MessageBox.Show($"登录成功！欢迎 {username}", "登录成功",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // 重置界面
                ResetLoginForm();
            }
            else
            {
                // 登录失败
                ShowErrorMessage("用户名或密码错误，请重试");
            }

            // 重新启用登录按钮
            btnLogin.IsEnabled = true;
            btnLogin.Content = "登录";
        }

        // 模拟登录过程
        private async Task<bool> SimulateLoginAsync(string username, string password)
        {
            // 模拟网络延迟
            await Task.Delay(1500);

            // 简单的模拟验证（实际项目中应该调用认证服务）
            return username == "admin" && password == "123456";
        }

        // 显示错误消息
        private void ShowErrorMessage(string message)
        {
            txtErrorMessage.Text = message;
            errorMessage.Visibility = Visibility.Visible;

            // 错误提示动画
            var animation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromSeconds(0.3)
            };
            errorMessage.BeginAnimation(UIElement.OpacityProperty, animation);
        }

        // 隐藏错误消息
        private void HideErrorMessage()
        {
            errorMessage.Visibility = Visibility.Collapsed;
        }

        // 显示成功动画
        private async Task ShowSuccessAnimation()
        {

            // 保存原始背景
            //var originalBackground = btnLogin.Background;

            //// 简单的成功反馈 - 改变按钮文字和颜色
            //btnLogin.Content = "✓ 登录成功";

            //// 使用明确的颜色值创建新的背景
            //var successBrush = new SolidColorBrush(Color.FromRgb(0x4A, 0x6B, 0xFF));
            //btnLogin.Background = successBrush;

            //// 等待一段时间
            //await Task.Delay(1000);

            //// 恢复原始状态
            //btnLogin.Content = "登录";
            //btnLogin.Background = originalBackground;
            var originalBackground = btnLogin.Background;

            // 成功动画
            var colorAnimation = new ColorAnimation
            {
                To = Color.FromRgb(0x4A, 0x6B, 0xFF), // 直接使用颜色值 #FF4A6BFF
                Duration = TimeSpan.FromSeconds(0.5)
            };
            // 确保背景是SolidColorBrush才能应用颜色动画
            if (btnLogin.Background is SolidColorBrush solidBrush)
            {
                btnLogin.Background.BeginAnimation(SolidColorBrush.ColorProperty, colorAnimation);
            }
             await Task.Delay(500);
        }

        // 重置登录表单
        private void ResetLoginForm()
        {
            if (!chkRemember.IsChecked == true)
            {
                txtPassword.Password = "";
            }
            HideErrorMessage();
        }

        // 忘记密码
        private void ForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("请联系系统管理员重置密码", "忘记密码",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // 注册按钮
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("注册功能暂未开放", "注册",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}