using IMS.Application.Contracts.Persistence;
using IMS.Application.Contracts.Services;
using IMS.Application.Projections;
using IMS.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace IMS.Application.BackgroundServices
{
    public class ExpirationExceededBackgroundJob
    {
        const string EXPIRED_ITEMS_EMAIL_SUBJECT_LINE = "Item(s) Expired";
        private readonly ILogger<ExpirationExceededBackgroundJob> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _config;

        public ExpirationExceededBackgroundJob(
            ILogger<ExpirationExceededBackgroundJob> logger, 
            IServiceProvider serviceProvider,
            IConfiguration config)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _config = config;
        }

        public async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogCritical("IS THE BACKGROUND JOB EVEN WORKING RIGHT NOW?????");
            const string EMAIL_CONFIGURATION_SECTION = "EmailConfiguration";
            const string TEST_RECEPIENT_SECTION = "TestRecepient";
            const string ENV_VAR_TEST_RECEPIENT = "IMS_EMAILER_TEST_RECEPIENT";
            IEnumerable<Item> expiredItems;
            IEnumerable<ItemNotificationProjection> newlyExpiredItemNotifications;
            IEmailSender emailSender;
            string testRecepient;

            try
            {
                expiredItems = await GetExpiredItems();
                newlyExpiredItemNotifications = await CreateNotificationsForNewlyExpiredItems(expiredItems);

                if (newlyExpiredItemNotifications.TryGetNonEnumeratedCount(out int count) && count > 0)
                {
                    // HACK - BS - For demo/test purposes. Will need to remove this and use emails stored in db.
                    testRecepient = _config.GetSection(EMAIL_CONFIGURATION_SECTION).GetSection(TEST_RECEPIENT_SECTION).Value;
                    if (string.IsNullOrEmpty(testRecepient))
                    {
                        testRecepient = Environment.GetEnvironmentVariable(ENV_VAR_TEST_RECEPIENT);
                    }

                    using IServiceScope scope = _serviceProvider.CreateScope();
                    emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

                    await emailSender.SendEmail(
                        new string[] { testRecepient },
                        EXPIRED_ITEMS_EMAIL_SUBJECT_LINE,
                        CreateEmailContent(newlyExpiredItemNotifications));
                }
            }
            catch(Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
        }

        private async Task<IEnumerable<Item>> GetExpiredItems()
        {
            IBaseCRUDRepository<Department> departmentRepository;
            IReadOnlyList<Department> allDepartments;
            List<Item> expiredDepartmentItems;
            DateTimeOffset currentDate;

            using IServiceScope scope = _serviceProvider.CreateScope();
            departmentRepository = scope.ServiceProvider.GetRequiredService<IBaseCRUDRepository<Department>>();
            allDepartments = await departmentRepository.GetAllAsync();

            currentDate = DateTimeOffset.UtcNow.Date;
            expiredDepartmentItems = new List<Item>();
    _logger.LogCritical("is this working in the background jobs!???????????");
            foreach (Department department in allDepartments)
            {
                foreach (Item item in department.Items)
                {
                    if (item?.ExpirationDate < currentDate)
                    {
                        expiredDepartmentItems.Add(item);
                        _logger.LogCritical(expiredDepartmentItems.Count.ToString());
                    }
                }
            }

            return expiredDepartmentItems;
        }

        private async Task<IEnumerable<ItemNotificationProjection>> CreateNotificationsForNewlyExpiredItems(IEnumerable<Item> expiredItems)
        {
            IEnumerable<ItemNotificationProjection> itemNotificationProjections;
            IBaseProjectionRepository<ItemNotificationProjection> projectionRepository;
            List<ItemNotificationProjection> existingProjections;
            List<Guid> expiredItemDepartmentIds;
            List<Item> newExpiredItems;

            using IServiceScope scope = _serviceProvider.CreateScope();
            projectionRepository = scope.ServiceProvider.GetRequiredService<IBaseProjectionRepository<ItemNotificationProjection>>();

            existingProjections = new List<ItemNotificationProjection>();
            newExpiredItems = new List<Item>();

            expiredItemDepartmentIds = expiredItems.Select(item => item.DepartmentId)
                                                   .Distinct()
                                                   .ToList();

            foreach (Guid departmentId in expiredItemDepartmentIds)
            {
                existingProjections.AddRange(
                    await projectionRepository.GetProjectionsForDepartment(departmentId));
            }

            foreach (Item item in expiredItems)
            {
                if (!existingProjections.Any(projection => projection.ItemId == item.Id))
                {
                    newExpiredItems.Add(item);
                }
            }

            itemNotificationProjections = newExpiredItems.Select(item => new ItemNotificationProjection
            {
                DepartmentId = item.DepartmentId,
                ItemId = item.Id,
                DisplayName = item.Name.Display,
                LotNumber = item.LotNumber.LotNumber,
                IsCurrent = item.LotNumber.IsCurrent,
                IsNew = item.LotNumber.IsNew,
                IsDeactive = item.LotNumber.IsDeactive,
                Warning = item.Par.Warning,
                Critical = item.Par.Critical,
                Expiration = item.ExpirationDate,
                NotificationType = ENotificationTypes.ItemExpired,
                NotificationPreviewMessage = GetNotificationPreviewMessage(item),
                NotificationFullMessage = GetNotificationFullMessage(item)
            }).ToList();

            var itemsByDepartment = itemNotificationProjections.GroupBy(projection => projection.DepartmentId);
            foreach (var group in itemsByDepartment)
            {
                await projectionRepository.SaveAsync(group.ToList());
            }

            return itemNotificationProjections;
        }

        private string GetNotificationPreviewMessage(Item item)
        {
            return $"{item.Name.Display} (Lot Number: {item.LotNumber.LotNumber}) - Expired {item.ExpirationDate?.ToShortDateString()}";
        }

        private string GetNotificationFullMessage(Item item)
        {
            DateTimeOffset now;

            now = DateTimeOffset.UtcNow;
            return $"During a scheduled automated check on {now}, it was determined that {item.Name.Display} " +
                   $"(Lot Number: {item.LotNumber.LotNumber}) had expired on {item.ExpirationDate?.ToShortDateString()}.";
        }

        private string CreateEmailContent(IEnumerable<ItemNotificationProjection> expiredItemNotifications)
        {
            string output;
            string itemsSingleOrPlural;
            string expiredItemsListItems;
            DateTimeOffset now;

            expiredItemsListItems = string.Empty;
            now = DateTimeOffset.UtcNow;

            if (expiredItemNotifications.TryGetNonEnumeratedCount(out int projectionsCount) 
                && projectionsCount > 0)
            {
                itemsSingleOrPlural = "items";
            }
            else
            {
                itemsSingleOrPlural = "item";
            }            

            foreach (ItemNotificationProjection projection in expiredItemNotifications)
            {
                expiredItemsListItems += 
                    $"<li>{projection.DisplayName} ({projection.LotNumber}) - " +
                    $"Expired on {projection.Expiration})</li>";
            }

            output = 
                $"<h2>Expired Items Found</h2>" +
                $"<p>During a scheduled automated check on {now}, " +
                $"it was determined that the following {itemsSingleOrPlural} had expired:</p>" +
                $"<ul>{expiredItemsListItems}</ul>";            

            return output;
        }
    }
}
