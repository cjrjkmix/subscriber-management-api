using ASPControllers.Components.DTOs;

namespace ASPControllers.Components.Servises
{
    public interface ISubscriberService
    {
        IEnumerable<ResponseSubscriberDTO> GetAll();
        ResponseSubscriberDTO GetById(Guid id);
        ResponseSubscriberDTO Create(CreateSubscriberDTO dto);
        void Update(Guid id, UpdateSubscriberDTO dto);
        void Delete(Guid id);
    }
}
