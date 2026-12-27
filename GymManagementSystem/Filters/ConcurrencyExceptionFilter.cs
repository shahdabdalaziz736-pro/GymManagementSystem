using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Filters
{
    public class ConcurrencyExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<ConcurrencyExceptionFilter> _logger;
        private readonly ITempDataDictionaryFactory _tempDataFactory;

        public ConcurrencyExceptionFilter(ILogger<ConcurrencyExceptionFilter> logger,
                                          ITempDataDictionaryFactory tempDataFactory)
        {
            _logger = logger;
            _tempDataFactory = tempDataFactory;
        }

        public void OnException(ExceptionContext context)
        {
            if (context.Exception is not DbUpdateConcurrencyException)
                return;

            _logger.LogWarning(context.Exception, "Concurrency conflict on {Path}", context.HttpContext.Request.Path);

            var tempData = _tempDataFactory.GetTempData(context.HttpContext);
            tempData["ErrorMessage"] = "Someone else changed this data at the same moment. Nothing was saved, please check the latest data and try again";
            tempData.Save();

            context.Result = new RedirectResult(GetSafeRedirectTarget(context.HttpContext.Request));
            context.ExceptionHandled = true;
        }

        private static string GetSafeRedirectTarget(HttpRequest request)
        {
            var referer = request.Headers.Referer.ToString();

            if (Uri.TryCreate(referer, UriKind.Absolute, out var uri) &&
                string.Equals(uri.Authority, request.Host.ToUriComponent(), StringComparison.OrdinalIgnoreCase))
            {
                return uri.PathAndQuery;
            }

            return "/";
        }
    }
}
