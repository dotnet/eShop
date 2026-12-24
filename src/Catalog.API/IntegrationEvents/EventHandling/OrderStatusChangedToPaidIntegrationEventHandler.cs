namespace eShop.Catalog.API.IntegrationEvents.EventHandling;

public class OrderStatusChangedToPaidIntegrationEventHandler(
    CatalogContext catalogContext,
    ILogger<OrderStatusChangedToPaidIntegrationEventHandler> logger) :
    IIntegrationEventHandler<OrderStatusChangedToPaidIntegrationEvent>
{
    public async Task Handle(OrderStatusChangedToPaidIntegrationEvent @event)
    {
        logger.LogInformation("Handling integration event: {IntegrationEventId} - ({@IntegrationEvent})", @event.Id, @event);

        if (await catalogContext.ProcessedIntegrationEvents.FindAsync(@event.Id) is not null)
        {
            logger.LogInformation("Integration event {IntegrationEventId} was already processed", @event.Id);
            return;
        }

        //we're not blocking stock/inventory
        foreach (var orderStockItem in @event.OrderStockItems)
        {
            var catalogItem = await catalogContext.CatalogItems.FindAsync(orderStockItem.ProductId);

            catalogItem?.RemoveStock(orderStockItem.Units);
        }

        catalogContext.ProcessedIntegrationEvents.Add(new ProcessedIntegrationEvent
        {
            EventId = @event.Id
        });

        await catalogContext.SaveChangesAsync();
    }
}
