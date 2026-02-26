using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.EntityFrameworkCore;
using praktika.ModelsDB;
using praktika.Helpers;

namespace praktika.Windows
{
    /// <summary>
    /// Окно авторизации пользователя
    /// </summary>
    public partial class AuthorizationWindow : Window
    {
        private int _failedAttempts = 0;
        private bool _isCaptchaRequired = false;
        private string _currentCaptchaCode = "";
        private DateTime _blockUntil = DateTime.MinValue;
        private bool _isBlocked = false;

        public AuthorizationWindow()
        {
            InitializeComponent();
            GenerateCaptcha();
        }


        private void GenerateCaptcha()
        {
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random rnd = new Random();
            _currentCaptchaCode = new string(Enumerable.Repeat(chars, 4)
                .Select(s => s[rnd.Next(s.Length)]).ToArray());

            // Создаем bitmap большего размера
            Bitmap bitmap = new Bitmap(200, 80);
            Graphics g = Graphics.FromImage(bitmap);

            // Очищаем белым фоном
            g.Clear(Color.White);

            // Добавляем шум (линии)
            for (int i = 0; i < 5; i++)
            {
                Pen pen = new Pen(Color.LightGray, 1);
                g.DrawLine(pen, rnd.Next(200), rnd.Next(80), rnd.Next(200), rnd.Next(80));
            }

            // Рисуем каждый символ с небольшим смещением и поворотом
            for (int i = 0; i < 4; i++)
            {
                // Создаем шрифт
                Font font = new Font("Comic Sans MS", 24);

                // Вычисляем позицию с небольшим случайным смещением
                float x = 20 + (i * 40) + rnd.Next(-5, 5);
                float y = 25 + rnd.Next(-5, 5);
                PointF point = new PointF(x, y);

                // Создаем матрицу для поворота
                Matrix transform = new Matrix();
                // Поворачиваем на небольшой угол (-20 до +20 градусов)
                float angle = rnd.Next(-20, 20);
                transform.RotateAt(angle, point);
                g.Transform = transform;

                // Рисуем символ
                g.DrawString(_currentCaptchaCode[i].ToString(), font, Brushes.Black, point);

                // Сбрасываем трансформацию
                g.ResetTransform();
            }

            // Добавляем еще шума (точки)
            for (int i = 0; i < 50; i++)
            {
                bitmap.SetPixel(rnd.Next(200), rnd.Next(80), Color.LightGray);
            }

            // Конвертируем в BitmapImage для WPF
            MemoryStream ms = new MemoryStream();
            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            ms.Seek(0, SeekOrigin.Begin);

            BitmapImage bmpImage = new BitmapImage();
            bmpImage.BeginInit();
            bmpImage.StreamSource = ms;
            bmpImage.CacheOption = BitmapCacheOption.OnLoad;
            bmpImage.EndInit();
            bmpImage.Freeze(); // Делаем доступным для потока UI

            ImgCaptcha.Source = bmpImage;

            // Освобождаем ресурсы
            bitmap.Dispose();
            g.Dispose();
            ms.Dispose();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            // Проверка блокировки
            if (_isBlocked)
            {
                MessageBox.Show($"Вход заблокирован до {_blockUntil:HH:mm:ss}");
                return;
            }

            using (var context = new Dishes1Context())
            {
                var user = await context.DataUsers
                    .Include(u => u.IdRoleNavigation)
                    .FirstOrDefaultAsync(u => u.Login == TbLogin.Text && u.Password == PbPassword.Password);

                if (user != null)
                {
                    // Успешный вход
                    GlobalData.CurrentUser = user;
                    new MainWindow().Show();
                    this.Close();
                }
                else
                {
                    _failedAttempts++;
                    
                    if (_failedAttempts == 1)
                    {
                        _isCaptchaRequired = true;
                        PanelCaptcha.Visibility = Visibility.Visible;
                        MessageBox.Show("Неудачная авторизация. Введите CAPTCHA.");
                        TbCaptcha.Clear();
                    }
                    else if (_isCaptchaRequired)
                    {
                        if (TbCaptcha.Text.ToUpper() != _currentCaptchaCode)
                        {
                            MessageBox.Show("Неверная CAPTCHA.");
                            _blockUntil = DateTime.Now.AddSeconds(10);
                            _isBlocked = true;
                            BtnLogin.IsEnabled = false;
                            LblTimer.Visibility = Visibility.Visible;
                            
                            // Таймер разблокировки
                            await Task.Delay(10000);
                            
                            _isBlocked = false;
                            BtnLogin.IsEnabled = true;
                            LblTimer.Visibility = Visibility.Collapsed;
                            GenerateCaptcha();
                            TbCaptcha.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль.");
                            GenerateCaptcha();
                            TbCaptcha.Clear();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль.");
                    }
                }
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            // Вход в режиме гостя (роль Client)
            GlobalData.CurrentUser = new DataUser { IdRoleNavigation = new Role { Role1 = "Client" } };
            new MainWindow().Show();
            this.Close();
        }
    }
}