using ASPControllers.Components.DTOs;
using ASPControllers.Components.Entities;

namespace ASPControllers.Components.Servises
{
    public class SubscriberService : ISubscriberService
    {
        // Эта коллекция - заглушка вместо БД контекста. ПотокоНЕбезопасно!
        private readonly List<SubscriberEntity> subscribers = new();

        public ResponseSubscriberDTO Create(CreateSubscriberDTO dto)
        {
            Guid subscriberId = Guid.NewGuid();

            var entity = new SubscriberEntity()
            {
                Id = subscriberId,
                Name = dto.Name,
                PhoneNumber = dto.PhoneNumber,
                CreatedAt = DateTime.UtcNow
            };

            subscribers.Add(entity);
            return MapToDto(entity);
        }

        public void Update(Guid id, UpdateSubscriberDTO dto)
        {
            var entity = subscribers.FirstOrDefault(x => x.Id == id);
            if (entity == null)
            {
                // Тут и далее используем стандартные исключения, в 5-й главе разберем глобальную обработку исключений
                throw new KeyNotFoundException($"Subscriber with id {id} has not found");
            }
            var updateTime = DateTime.UtcNow;

            entity.Name = dto.Name;
            entity.PhoneNumber = dto.PhoneNumber;
            entity.LastUpdate = updateTime;
        }

        public void Delete(Guid id)
        {
            var entity = subscribers.FirstOrDefault(x => x.Id == id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Subscriber with id {id} has not found");
            }

            subscribers.Remove(entity);
        }

        public IEnumerable<ResponseSubscriberDTO> GetAll()
        {
            return subscribers.Select(s => MapToDto(s));
        }

        public ResponseSubscriberDTO GetById(Guid id)
        {
            var entity = subscribers.FirstOrDefault(x => x.Id == id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Subscriber with id {id} has not found");
            }

            return MapToDto(entity);
        }

        private ResponseSubscriberDTO MapToDto(SubscriberEntity entity)
        {
            return new ResponseSubscriberDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                PhoneNumber = entity.PhoneNumber
            };
        }
    }
}
