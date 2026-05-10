using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Library_management.AuthFilters
{
    public class AdminAccess : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var role = context.HttpContext.Session.GetString("role");

            if (role == null || role.Trim() != "Admin")
            {
                context.Result = new RedirectToActionResult("Index", "Book", null);
            }

            base.OnActionExecuting(context);
        }
    }
}