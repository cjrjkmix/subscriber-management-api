namespace SubscriberApi.Web.Components.DTOs
{
    public class ResponseSubscriberDTO
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string PhoneNumber { get; set; }
    }
}
