using DailyTracker.Base.Application.Services.NotificationService;

namespace DailyTracker.Controls;

public sealed partial class NotificationControl
{
    //private static readonly TimeSpan progressBarUpdateInterval = TimeSpan.FromMilliseconds(250);
    //to make Animation smooth
    private const int animationFrames = 60;
    private static readonly TimeSpan progressBarUpdateInterval = TimeSpan.FromSeconds(1.0 / animationFrames);

    internal abstract class BaseNotificationManager
    {
        protected readonly LinkedList<ActionNotification> _stackedNotifications = new();
        protected ActionNotification? _currentNotification;

        private readonly NotificationControl _notificationControl;
        private readonly DispatcherTimer _dismissTimer;

        public BaseNotificationManager(NotificationControl notificationControl)
        {
            _notificationControl = notificationControl;

            _dismissTimer = new DispatcherTimer();
            _dismissTimer.Tick += OnTimerTick;
        }

        ~BaseNotificationManager()
        {
            _dismissTimer.Tick -= OnTimerTick;
        }

        protected abstract void AddNotification(ActionNotification notification);

        public void Remove(ActionNotification notification)
        {
            ArgumentNullException.ThrowIfNull(notification);
            if (notification == _currentNotification)
            {
                CloseNotification();
            }
            else
            {
                _stackedNotifications.Remove(notification);
            }
        }

        public ActionNotification ShowNotification(ActionNotification notification)
        {
            ArgumentNullException.ThrowIfNull(notification);
            AddNotification(notification);
            ShowNext();
            return notification;
        }

        protected abstract void RemoveNext();

        public void CloseNotification()
        {
            StopTimer();
            _notificationControl.Pause();
            _currentNotification = null;
            RemoveNext();

            ShowNext();
        }

        public abstract bool IsNotificationRunning { get; }

        internal void ShowNext()
        {
            if (IsNotificationRunning)
            {
                return;
            }

            StopTimer();
            _notificationControl.Pause();

            if (_stackedNotifications.Count is 0)
            {
                _currentNotification = null;
                return;
            }

            var nextNotification = GetNextNotification();

            _currentNotification = nextNotification.Duration is null
                ? nextNotification with { Duration = _notificationControl.DefaultDuration }
                : nextNotification;

            _notificationControl.Resume();
            _notificationControl.UpdateContent(_currentNotification);

            StartTimer();
        }

        protected abstract ActionNotification GetNextNotification();

        internal void StartTimer()
        {
            _dismissTimer.Interval = progressBarUpdateInterval;
            _dismissTimer.Start();

            _notificationControl.StartAnimation();
        }

        internal void StopTimer()
        {
            _tempElapsed = TimeSpan.Zero;
            _dismissTimer.Stop();
        }

        private TimeSpan _tempElapsed;

        private void OnTimerTick(object sender, object args)
        {
            //to make sure pause/resume doesn't make things wrong
            _tempElapsed += progressBarUpdateInterval;

            _notificationControl.UpdateProgress(_tempElapsed / _currentNotification.Duration.Value);
            if (_tempElapsed >= _currentNotification.Duration)
            {
                CloseNotification();
            }
        }

        public void PauseTimer()
        {
            _dismissTimer.Stop();
        }

        public void ResumeTimer()
        {
            if (_stackedNotifications.Count <= 0)
            {
                return;
            }

            _dismissTimer.Start();
        }
    }
}