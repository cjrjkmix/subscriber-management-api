namespace SubscriberApi.Core.Exceptions
{
    public class NotFoundException : Exception, IClientSafeException
    {
        public NotFoundException(string message) : base(message) { }
    }
}
