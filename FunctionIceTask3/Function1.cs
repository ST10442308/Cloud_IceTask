using Azure.Data.Tables;
using Azure.Storage.Queues.Models;
using FunctionIceTask3.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace FunctionIceTask3;

public class Function1
{
    private readonly ILogger<Function1> _logger;
   
    public Function1(ILogger<Function1> logger)
    {
        _logger = logger;
    }

    //[Function("Function1")]
    //public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    //{
    //    _logger.LogInformation("C# HTTP trigger function processed a request.");
    //    return new OkObjectResult("Welcome to Azure Functions!");
    //}

    [Function(nameof(Function1))]
   // [QueueOutput("product-queue", Connection = "AzureWebJobsStorage")]
    public string[] Run([QueueTrigger("product-queue", Connection = "AzureWebJobsStorage")] FunctionContext context, string queueMessage)
    {
        var log = context.GetLogger("Function1");

        
        var QueueItem = JsonConvert.DeserializeObject<Product>(queueMessage);
        if (QueueItem == null)
        {
            log.LogWarning("Queue message was empty or invalid.");
            return Array.Empty<string>();
        }
        string[] messages = {
            $"Product name = {QueueItem.Name}",
            $"Product price = {QueueItem.Price}",
            $"Product quantity = {QueueItem.Quantity}",
            $"On clearance = {QueueItem.Clearance}"
        };


        _logger.LogInformation("Stored product: {name}, {price}, {qty}, clearance={clearance}",
         QueueItem.Name, QueueItem.Price, QueueItem.Quantity, QueueItem.Clearance);


        return messages;
    }

}