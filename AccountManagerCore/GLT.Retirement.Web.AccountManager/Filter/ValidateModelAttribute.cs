using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using Test.Retirement.Model.SysModels;

namespace Test.Retirement.Web.AccountManager.Filter
{
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var result = context.ModelState.Keys
                        .SelectMany(key => context.ModelState[key].Errors.Select(x => new ValidationError(key, x.ErrorMessage)))
                        .ToList();

                //context.Result = new ObjectResult(result);
                var mes = result.Select(it => it.Message).ToList();
                string res = mes.Aggregate((a, b) => a + "," + b);
                var message = new APIResult
                {
                    Succeed = false,
                    msg = res
                };

                // 设置结果
                context.Result = new JsonResult(message);
            }
        }
    }

    public class ValidationError
    {
        public ValidationError(string field, string message)
        {
            Field = field != string.Empty ? field : null;
            Message = message;
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Field { get; }

        public string Message { get; }
    }
}