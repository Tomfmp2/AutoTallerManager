using Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Filters;

public class PaginationHeaderFilter : ActionFilterAttribute
{
    public override void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Result is ObjectResult objectResult)
        {
            var valueType = objectResult.Value?.GetType();
            
            // Check if the result is a Result<PagedResult<T>>
            if (valueType != null && valueType.IsGenericType && valueType.GetGenericTypeDefinition() == typeof(Result<>))
            {
                var innerType = valueType.GetGenericArguments()[0];
                if (innerType.IsGenericType && innerType.GetGenericTypeDefinition() == typeof(PagedResult<>))
                {
                    var resultValue = objectResult.Value;
                    var dataProp = valueType.GetProperty("Data");
                    var dataValue = dataProp?.GetValue(resultValue);

                    if (dataValue != null)
                    {
                        var totalCountProp = innerType.GetProperty("TotalCount");
                        var totalCount = totalCountProp?.GetValue(dataValue);

                        // Add header X-Total-Count
                        context.HttpContext.Response.Headers.Add("X-Total-Count", totalCount?.ToString());

                        // Optionally, if we want to extract the Items and return just the array to strictly comply:
                        var itemsProp = innerType.GetProperty("Items");
                        var items = itemsProp?.GetValue(dataValue);

                        // We can modify the response to just be the Result<List<T>> but that might break existing frontend
                        // The requirement states "devolviendo X-Total-Count en encabezados para informar del número total de registros."
                        // It's safer to just inject the header and keep the body as is to avoid breaking the frontend which
                        // expects response.data.items or similar.
                    }
                }
            }
        }
        
        base.OnActionExecuted(context);
    }
}
