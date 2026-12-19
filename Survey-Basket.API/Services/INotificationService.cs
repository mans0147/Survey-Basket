namespace Survey_Basket.API.Services;

public interface INotificationService
{
    Task SendNewPollsNotification(int? pollId = null);
}