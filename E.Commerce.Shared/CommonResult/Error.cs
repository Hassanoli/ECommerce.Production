using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Shared.CommonResult
{
    public class Error
    {
        #region Constructor
        private Error(string code, string description, ErrorType errorType)
        {
            Code = code;
            Description = description;
            ErrorType = errorType;
        }
        #endregion

        #region Properties
        public string Code { get; }
        public string Description { get; }
        public ErrorType ErrorType { get; }

        // Static Factory Methods To Create Errors
        public static Error Failure(string code = "Genral.Failure", string description = "Genral Failure Has Occured")
        {
            return new Error(code, description, ErrorType.Failure);
        }
        public static Error Validation(string code = "Genral.Validation", string description = "Validation Error Has Occured")
        {
            return new Error(code, description, ErrorType.Validation);
        }
        public static Error NotFound(string code = "Genral.NotFound", string description = "Requested Resource Not Found")
        {
            return new Error(code, description, ErrorType.NotFound);
        }
        public static Error Unauthorized(string code = "Genral.Unauthorized", string description = "Unauthorized Access")
        {
            return new Error(code, description, ErrorType.Unauthorized);
        }
        public static Error Forbidden(string code = "Genral.Forbidden", string description = "Forbidden Access")
        {
            return new Error(code, description, ErrorType.forbidden);
        }

        public static Error InvalidCredentials(string code = "Genral.InvalidCredentials", string description = "Invalid Credentials Provided")
        {
            return new Error(code, description, ErrorType.InvalidCredentials);
        }


        #endregion
    }
}
