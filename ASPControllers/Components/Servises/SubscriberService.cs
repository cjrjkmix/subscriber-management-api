using ASPControllers.Components.DTOs;
using ASPControllers.Components.Entities;
using System.ComponentModel.DataAnnotations;

namespace ASPControllers.Components.Servises
{
    public class SubscriberService : ISubscriberService
    {
        // Эта коллекция - заглушка вместо БД контекста
        private readonly List<SubscriberEntity> subscribers = new();
        private readonly ILogger<SubscriberService> _logger;

        public SubscriberService(ILogger<SubscriberService> logger)
        {
            _logger = logger;
        }

        public ResponseSubscriberDTO Create(CreateSubscriberDTO dto)
        {
            _logger.LogTrace("Create started: name={Name}", dto.Name);

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                _logger.LogTrace("Validation failed: Name is empty");
                throw new ValidationException("Name is empty");
            }

            Guid subscriberId = Guid.NewGuid();

            var entity = new SubscriberEntity()
            {
                Id = subscriberId,
                Name = dto.Name,
                PhoneNumber = dto.PhoneNumber,
                CreatedAt = DateTime.UtcNow
            };

            subscribers.Add(entity);

            _logger.LogInformation(
                "Subscriber {SubscriberId} created with name {SubscriberName}",
                entity.Id,
                entity.Name);

            return MapToDto(entity);
        }

        public void Update(Guid id, UpdateSubscriberDTO dto)
        {
            var entity = subscribers.FirstOrDefault(x => x.Id == id);
            if (entity == null)
            {
                _logger.LogWarning("Cannot update subscriber {SubscriberId}: not found", id);

                // Тут и далее используем стандартные исключения, в 5-й главе разберем глобальную обработку исключений
                throw new KeyNotFoundException($"Subscriber {id} found");
            }
            var updateTime = DateTime.UtcNow;

            entity.Name = dto.Name;
            entity.PhoneNumber = dto.PhoneNumber;
            entity.LastUpdate = updateTime;

            _logger.LogInformation(
                "Subscriber {SubscriberId} updated",
                entity.Id);
        }

        public void Delete(Guid id)
        {
            var entity = subscribers.FirstOrDefault(x => x.Id == id);
            if (entity == null)
            {
                _logger.LogWarning("Cannot delete subscriber {SubscriberId}: not found", id);

                throw new KeyNotFoundException($"Subscriber {id} not found");
            }

            subscribers.Remove(entity);

            _logger.LogInformation(
                "Subscriber {SubscriberId} deleted",
                entity.Id);
        }

        public IEnumerable<ResponseSubscriberDTO> GetAll()
        {
            _logger.LogDebug("Subscribers collection received");

            return subscribers.Select(s => MapToDto(s));
        }

        public ResponseSubscriberDTO GetById(Guid id)
        {
            var entity = subscribers.FirstOrDefault(x => x.Id == id);
            if (entity == null)
            {
                _logger.LogWarning("Subscriber {SubscriberId} not found", id);

                throw new KeyNotFoundException($"Subscriber {id} not found");
            }

            _logger.LogDebug(
                "Subscriber {SubscriberId} received",
                entity.Id);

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
