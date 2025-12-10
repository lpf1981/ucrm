using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Umbrella.Users
{
    public class ChangeUserLanguageRequest
    {
        [Required]
        public string LanguageName { get; set; }
    }
}
