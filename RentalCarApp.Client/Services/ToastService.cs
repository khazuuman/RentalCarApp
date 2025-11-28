namespace RentalCarApp.Client.Services
{
    public class ToastService
    {
        public event Action<string, ToastType>? OnShow;
        public event Action? OnHide;

        public void ShowSuccess(string message)
        {
            OnShow?.Invoke(message, ToastType.Success);
        }

        public void ShowError(string message)
        {
            OnShow?.Invoke(message, ToastType.Error);
        }

        public void Hide()
        {
            OnHide?.Invoke();
        }
    }

    public enum ToastType
    {
        Success,
        Error
    }

}
