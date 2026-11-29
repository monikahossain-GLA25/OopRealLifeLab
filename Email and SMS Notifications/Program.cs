using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

public interface INotificationSender
{
    void SendNotification(string message);
}
public class EmailNotification : INotificationSender
{
    public  void SendNotification(string message)
    {
        Console.WriteLine($"Sending Email Notification: {message}");
    }
}
public class  SmsNotification : INotificationSender 
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"Sending SMS Notification: {message}");
    }
}
public class  Test
{ 
    public static void Main(string[] args)
    {
        INotificationSender objEmailSender = new EmailNotification();
        objEmailSender.SendNotification("Your account balance is low.");

        INotificationSender notificationSender = new SmsNotification();
        notificationSender.SendNotification("Your account balance is low.");
    }
}

