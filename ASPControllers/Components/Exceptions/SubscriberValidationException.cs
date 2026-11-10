namespace ASPControllers.Components.Exceptions
{
    public class SubscriberValidationException : Exception, IClientSafeException
    {
        public SubscriberValidationException(string message) : base(message) { }
    }
}
