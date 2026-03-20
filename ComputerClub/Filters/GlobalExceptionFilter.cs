using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ComputerClub.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Произошла необработанная ошибка.");

        // Устанавливаем статус
        context.HttpContext.Response.StatusCode = 500;
        
        // Передаем сообщение об ошибке через TempData
        var factory = context.HttpContext.RequestServices.GetService<Microsoft.AspNetCore.Mvc.ViewFeatures.ITempDataDictionaryFactory>();
        if (factory != null)
        {
            var tempData = factory.GetTempData(context.HttpContext);
            tempData["Error"] = "Произошла внутренняя ошибка сервера. Пожалуйста, попробуйте позже.";
        }

        context.Result = new RedirectToActionResult("Error", "Home", new { statusCode = 500 });
        context.ExceptionHandled = true;
    }
}
