namespace SubscriberApi.Components.Exceptions
{
    public class NotFoundException : Exception, IClientSafeException
    {
        public NotFoundException(string message) : base(message) { }
    }
}
