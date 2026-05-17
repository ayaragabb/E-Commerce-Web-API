using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared.CommenResponses
{
    public class Erorr
    {
        private Erorr(string code, string description, ErrorTypes errorTypes)
        {
            Code = code;
            Description = description;
            ErrorTypes = errorTypes;
        }

        public string Code { get; set; }


        public string Description { get; set; }

        public ErrorTypes ErrorTypes { get; set; }

        public static Erorr Faliure (string code="General.Faliure", string description="A General Faliure has occurred")
        {
            return new Erorr(code,description,ErrorTypes.Faliure);
        }
        public static Erorr Validation(string code = "General.Validation", string description = "Validation Error has occurred")
        {
            return new Erorr(code, description, ErrorTypes.Validation);
        }

        public static Erorr UnAuthorized(string code = "General.UnAuthorized", string description = "A UnAuthorized Error has occurred")
        {
            return new Erorr(code, description, ErrorTypes.UnAuthorized);
        }

        public static Erorr NotFound(string code = "General.NotFound", string description = "A NotFound Error has occurred")
        {
            return new Erorr(code, description, ErrorTypes.NotFound);
        }

        public static Erorr InvaledCredintals(string code = "General.InvaledCredintals", string description = "A InvaledCredintals Error has occurred")
        {
            return new Erorr(code, description, ErrorTypes.InvaledCredintals);
        }

        public static Erorr Forbidden(string code = "General.Forbidden", string description = "A Forbidden Error has occurred")
        {
            return new Erorr(code, description, ErrorTypes.Forbidden);
        }
    }
}
