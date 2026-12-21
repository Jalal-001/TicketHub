using FluentValidation;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using TicketHub.Application.Abstractions;
using TicketHub.Application.Events.AddEvent;
using TicketHub.Application.Events.GetEvents;
using TicketHub.Application.Events.GetEventSeats;
using TicketHub.Application.Exceptions;
using TicketHub.Domain.Entities;

namespace TicketHub.Application.Events
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;
        private readonly IValidator<AddEventCommand> _addEventValidator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cacheService;
        private readonly ILogger<EventService> _logger;

        private const string EventsCacheKey = "events:all";
        private static readonly TimeSpan EventsCacheTtl = TimeSpan.FromSeconds(60);

        public EventService(IEventRepository eventRepository,
                            IUnitOfWork unitOfWork,
                            IValidator<AddEventCommand> addEventValidator,
                            ICacheService cacheService,
                            ILogger<EventService> logger)
        {
            _eventRepository = eventRepository;
            _unitOfWork = unitOfWork;
            _addEventValidator = addEventValidator;
            _cacheService = cacheService;
            _logger = logger;
        }



        public async Task<int> AddEventAsync(AddEventCommand command, CancellationToken cancellationToken)
        {
            var validationResult = await _addEventValidator.ValidateAsync(command, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var newEvent = new Event(command.Name, command.Venue, command.StartsAt);
            newEvent.AddSeats(command.Rows, command.SeatsPerRow, command.Price);

            await _eventRepository.AddAsync(newEvent, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _cacheService.RemoveAsync(EventsCacheKey, cancellationToken);
            return newEvent.Id;
        }

        public async Task<IReadOnlyList<EventSummaryDto>> GetEventsAsync(CancellationToken cancellationToken)
        {
            var timer = Stopwatch.StartNew();


            var cacheData = await _cacheService.GetAsync<IReadOnlyList<EventSummaryDto>>(EventsCacheKey, cancellationToken);

            if (cacheData != null)
            {
                _logger.LogInformation("Method {MethodName} retrieved from cache in {ElapsedMs} ms", nameof(GetEventsAsync), timer.ElapsedMilliseconds);
                return cacheData;
            }

            var events = await _eventRepository.GetEvents(cancellationToken);
            await _cacheService.SetAsync(EventsCacheKey, events, EventsCacheTtl, cancellationToken);
            _logger.LogInformation("Method {MethodName} completed without using cache in {ElapsedMs} ms", nameof(GetEventsAsync), timer.ElapsedMilliseconds);
            return events;
        }

        public async Task<EventSeatsDto> GetEventSeatsAsync(int id, SeatStatus? status, CancellationToken cancellationToken)
        {
            var eventSeats = await _eventRepository.GetEventSeatsAsync(id, status, cancellationToken);

            return eventSeats ?? throw NotFoundException.For<Event>(id);
        }
    }
}
