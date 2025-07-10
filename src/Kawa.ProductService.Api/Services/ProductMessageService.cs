using Kawa.ProductService.Api.Models;


namespace Kawa.ProductService.Api.Services;

/// <summary>
/// Implémentation du gestionnaire de messages clients
/// </summary>
public class ProductMessageHandler : IMessageHandler<ProductMessage>
{
    private readonly ILogger<ProductMessageHandler> _logger;

    public ProductMessageHandler(ILogger<ProductMessageHandler> logger)
    {
        _logger = logger;
    }

    public Task HandleMessageAsync(ProductMessage message, string routingKey)
    {
        _logger.LogInformation("Traitement du message: ID={Id}, Action={Action}, Contenu={Content}",
            message.Id, message.Action, message.Content);

        // Implémentez votre logique métier ici
        // Par exemple:
        switch (message.Action?.ToLower())
        {
            case "create":
                _logger.LogInformation("Création d'un nouveau client");
                break;
            case "update":
                _logger.LogInformation("Mise à jour d'un client");
                break;
            case "delete":
                _logger.LogInformation("Suppression d'un client");
                break;
            default:
                _logger.LogWarning("Action inconnue: {Action}", message.Action);
                break;
        }

        return Task.CompletedTask;
    }
}
