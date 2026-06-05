using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace BlockApp
{
    public partial class MainWindow : Window
    {
        private int clickCount = 0;
        private string passwordInput = "";
        private const string CORRECT_PASSWORD = "1234";
        private bool isPasswordMode = false;
        private System.Timers.Timer? resetTimer;

        public MainWindow()
        {
            InitializeComponent();
            InitializeWindow();
        }

        private void InitializeWindow()
        {
            // Tam ekran ayarları
            this.WindowState = WindowState.Maximized;
            this.WindowStyle = WindowStyle.None;
            this.Topmost = true;
            this.AllowsTransparency = true;

            // Pencereyi tüm ekranı kaplat
            this.Left = 0;
            this.Top = 0;
            this.Width = SystemParameters.PrimaryScreenWidth;
            this.Height = SystemParameters.PrimaryScreenHeight;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            // Windows tuşu basıldığında Başlat Menüsü açılacak
            if (e.Key == Key.LWin || e.Key == Key.RWin)
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "explorer.exe",
                        Arguments = "shell:::{80F3F1D5-FECA-45F3-BC32-752C152E456E}",
                        UseShellExecute = true
                    });
                }
                catch { }
                e.Handled = false;
            }

            // Parola modundaysa rakamları al
            if (isPasswordMode && e.Key >= Key.D0 && e.Key <= Key.D9)
            {
                passwordInput += (e.Key - Key.D0).ToString();
                UpdatePasswordDisplay();
                e.Handled = true;
            }

            // Backspace ile silme
            if (isPasswordMode && e.Key == Key.Back && passwordInput.Length > 0)
            {
                passwordInput = passwordInput.Substring(0, passwordInput.Length - 1);
                UpdatePasswordDisplay();
                e.Handled = true;
            }

            // Enter ile kontrol
            if (isPasswordMode && e.Key == Key.Return)
            {
                CheckPassword();
                e.Handled = true;
            }
        }

        private void ProhibitionIcon_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            clickCount++;

            if (clickCount == 2)
            {
                isPasswordMode = true;
                clickCount = 0;
                PasswordPanel.Visibility = Visibility.Visible;
                ProhibitionStackPanel.Visibility = Visibility.Collapsed;
                if (resetTimer != null)
                    resetTimer.Stop();
            }
            else
            {
                // 2 saniye sonra sayıcıyı sıfırla
                if (resetTimer != null)
                    resetTimer.Stop();

                resetTimer = new System.Timers.Timer(2000);
                resetTimer.Elapsed += (s, args) =>
                {
                    Dispatcher.Invoke(() => clickCount = 0);
                    resetTimer.Stop();
                };
                resetTimer.Start();
            }
        }

        private void UpdatePasswordDisplay()
        {
            PasswordDisplay.Text = new string('●', passwordInput.Length);
        }

        private void CheckPassword()
        {
            if (passwordInput == CORRECT_PASSWORD)
            {
                this.Close();
            }
            else
            {
                passwordInput = "";
                PasswordDisplay.Text = "";
                MessageBox.Show("Parola yanlış!", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}