using SubscriberApi.Core.DTOs;

namespace SubscriberApi.Core.Services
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
