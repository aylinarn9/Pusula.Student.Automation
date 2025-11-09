using Microsoft.Extensions.Logging;
using Pusula.Student.Automation.Teachers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities.Events;
using Volo.Abp.EventBus;
using Volo.Abp.Identity;

namespace Pusula.Student.Automation.Identity
{
    public class IdentityUserUpdatedHandler :
        ILocalEventHandler<EntityUpdatedEventData<IdentityUser>>,
        ITransientDependency
    {
        private readonly UserDomainSyncService _syncService;
        private readonly ILogger<IdentityUserUpdatedHandler> _logger;

        public IdentityUserUpdatedHandler(
            UserDomainSyncService syncService,
            ILogger<IdentityUserUpdatedHandler> logger)
        {
            _syncService = syncService;
            _logger = logger;
        }
        //ILocalEventHandler<EntityUpdatedEventData<IdentityUser>> arayüzü, ABP’nin yerel olay sistemi için bir dinleyicidir.
        // IdentityUserUpdatedHandler  IdentityUser güncellendiğinde event’i dinler
        // UserDomainSyncService Güncellenen kullanıcıyı Teacher veya Student tablosuna yansıtır
        public async Task HandleEventAsync(EntityUpdatedEventData<IdentityUser> eventData)
        {
            var user = eventData.Entity;

            // Domain tablolarını senkronize et
            await _syncService.SyncUserToDomainAsync(user);

            _logger.LogInformation($"✅ Synced IdentityUser ({user.Email}) to domain (Teacher/Student).");
        }
    }
}
