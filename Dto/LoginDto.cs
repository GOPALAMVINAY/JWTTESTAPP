using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace JWTTESTAPP.Dto
{
    public class LoginDto
    {
        public string username { get; set; }
        public string password { get; set; }

        [ValidateNever]
        public string jwttoken { get; set; }
        [ValidateNever]
        public string errmsg { get; set; }
    }
}
