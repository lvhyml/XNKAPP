using Notifications.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using XNKApp.Utils;

namespace XNKApp.ViewModels.Commands
{
    public class ToastNotification
    {
        public void showErrorNotification(string messsage)
        {
            Log.LogError("showErrorNotification", messsage);

            notificationContent.Title = Application.Current.FindResource("Error_Dialog_Title").ToString(); ;
            notificationContent.Message = messsage;
            notificationContent.Type = NotificationType.Error;

            notificationManager.Show(notificationContent);
        }

        public void showSuccessNotification(string messsage)
        {
            notificationContent.Title = Application.Current.FindResource("Success_Dialog_Title").ToString();
            notificationContent.Message = messsage;
            notificationContent.Type = NotificationType.Success;

            notificationManager.Show(notificationContent);
        }

        public void showWarningNotification(string messsage)
        {
            Log.LogError("showWarningNotification", messsage);

            notificationContent.Title = Application.Current.FindResource("Warning_Dialog_Title").ToString();
            notificationContent.Message = messsage;
            notificationContent.Type = NotificationType.Warning;

            notificationManager.Show(notificationContent);
        }

        public void showNotification(string title, string messsage, NotificationType type)
        {
            notificationContent.Title = title;
            notificationContent.Message = messsage;
            notificationContent.Type = type;

            notificationManager.Show(notificationContent);
        }

        private ToastNotification()
        {
            notificationManager = new NotificationManager();
            notificationContent = new NotificationContent();
        }

        public static ToastNotification Instance
        {
            get
            {
                return lazy.Value;
            }
        }

        private static readonly Lazy<ToastNotification> lazy = new Lazy<ToastNotification>(() => new ToastNotification());
        private NotificationManager notificationManager;
        private NotificationContent notificationContent;
    }
}
