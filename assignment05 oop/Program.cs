using assignment05_oop.Question1;
using assignment05_oop.Question2;
using assignment05_oop.Question3;

namespace assignment05_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1

            //ICircle circle = new Circle(6);
            //IRectangle rectangle = new Rectangle(4, 6);
            //circle.DisplayShapeInfo();
            //rectangle.DisplayShapeInfo();
            #endregion
            #region Q2
            //IAuthenticationService authService = new BasicAuthenticationService();
            //if (authService.AuthenticateUser("Mohammed", "1234"))
            //{
            //    Console.WriteLine("User authenticated.");
            //    if (authService.AuthorizeUser("Mohammed", "Administrator"))
            //    {
            //        Console.WriteLine("User authorized.");
            //    }
            //    else
            //    {
            //        Console.WriteLine("User not authorized.");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Authentication failed.");
            //}
            #endregion

            #region Q3
            INotificationService emailService = new EmailNotificationService();
            INotificationService smsService = new SmsNotificationService();
            INotificationService pushService = new PushNotificationService();

            emailService.SendNotification("user@miighf.com", "Welcome to our system!");
            smsService.SendNotification("+20123456789", "Your OTP is 1234");
            pushService.SendNotification("User123", "You have a new message");
        }
        #endregion



    }
    }

