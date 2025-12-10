using System;
using System.Collections.Generic;
using System.Text;
using Umbrella.Enums;

namespace Umbrella.Users
{
    public class MyLoginResult
    {
        public MyLoginResult(LoginResultTypes result)
        {
            Result = result;
        }

        public LoginResultTypes Result { get; }

        public string Description => Result.ToString();

        public LoginOutputDto ResultModel { get; set; }
    }

    public class LoginOutputDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string UserName { get; set; }

        public string Desc { get; set; }

        public string AccessToken { get; set; }

        public string RefreshToken { get; set; }

        public List<string> Roles { get; set; } = new List<string>();
    }
}
