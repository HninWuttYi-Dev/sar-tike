using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SarTike.Domain.Events.LetterEvent.Dtos;
using SarTike.Domain.Events.LetterEvent.Tasks;
using SarTike.Domain.Features.AuditLog;
using SarTike.Domain.Features.Letters;
using SarTike.Domain.Features.People;

namespace SarTike.Domain;

public static class FeatureManager
{
    public static WebApplicationBuilder AddDomain(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=SarTike.db";

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        // WHY sequential MediatR publishing (default) instead of TaskWhenAllPublisher:
        // Notification handlers share ONE scoped AppDbContext, which is not thread-safe.
        // Running them sequentially keeps the unit-of-work ChangeTracker safe.
        builder.Services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(FeatureManager).Assembly));

        // Register LetterSentEvent handlers explicitly in Sent -> Delivered -> Notified order
        // rather than relying on assembly-scan order, so staged audit rows get deterministic
        // Sequence values. Handlers must still remain independent of order for correctness;
        // Sequence guarantees audit-log display order, not handler logic.
        builder.Services.RemoveAll<INotificationHandler<LetterSentEvent>>();
        builder.Services.AddTransient<INotificationHandler<LetterSentEvent>, LetterAuditHandler>();
        builder.Services.AddTransient<INotificationHandler<LetterSentEvent>, LetterDeliveryHandler>();
        builder.Services.AddTransient<INotificationHandler<LetterSentEvent>, LetterNotifyHandler>();

        builder.Services.AddScoped<IPostOfficeLookup, PostOfficeLookup>();
        builder.Services.AddScoped<IAuditService, AuditLogService>();
        builder.Services.AddScoped<ILetterService, LetterService>();
        builder.Services.AddScoped<IPeopleService, PeopleService>();
        builder.Services.AddScoped<LetterValidationPolicy>();

        return builder;
    }
}
