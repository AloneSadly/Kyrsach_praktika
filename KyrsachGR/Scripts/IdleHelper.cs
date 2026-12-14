using System;
using System.Configuration;
using System.Windows.Forms;
using KyrsachGR.Forms;
using KyrsachGR.Scripts;



namespace KyrsachGR.Scripts
{
    /// <summary>
    /// Класс-помощник для отслеживания бездействия пользователя.
    /// Если пользователь ничего не делает заданное время — форма закрывается.
    /// </summary>
    public class IdleHelper
    {
        private Timer idleTimer;
        private Form parentForm;
        private Action onTimeoutAction;

        /// <summary>
        /// Время бездействия в миллисекундах.
        /// </summary>
        public int TimeoutMs { get; set; }

        public IdleHelper(Form form, Action onTimeout)
        {
            parentForm = form;
            onTimeoutAction = onTimeout;

            // Читаем настройку из App.config. Если её нет, по умолчанию 30 секунд.
            int seconds = 30;
            try
            {
                string configValue = ConfigurationSettings.AppSettings["IdleTimeoutSeconds"];
                if (!string.IsNullOrEmpty(configValue))
                    seconds = Convert.ToInt32(configValue);
            }
            catch { /* Если ошибка чтения конфига, оставляем 30 сек */ }

            TimeoutMs = seconds * 1000;

            // Инициализация таймера
            idleTimer = new Timer();
            idleTimer.Interval = TimeoutMs;
            idleTimer.Tick += IdleTimer_Tick;

            // Подписываемся на события активности пользователя
            parentForm.MouseMove += ResetTimer;
            parentForm.KeyDown += ResetTimer;
            parentForm.MouseClick += ResetTimer;

            // Запускаем таймер при старте
            idleTimer.Start();
        }

        /// <summary>
        /// Сброс таймера при любой активности.
        /// </summary>
        private void ResetTimer(object sender, EventArgs e)
        {
            idleTimer.Stop();
            idleTimer.Start();
        }

        /// <summary>
        /// Событие срабатывания таймера (пользователь бездействует).
        /// </summary>
        private void IdleTimer_Tick(object sender, EventArgs e)
        {
            idleTimer.Stop();
            onTimeoutAction?.Invoke(); // Вызываем действие, переданное из формы
        }

        /// <summary>
        /// Остановка таймера (например, при закрытии формы).
        /// </summary>
        public void Stop()
        {
            idleTimer.Stop();
            idleTimer.Dispose();
        }
    }
}