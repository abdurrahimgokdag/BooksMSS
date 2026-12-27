using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CORE.Authentication.Models
{
    public class JwtRequest
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }

        [JsonIgnore] // istemci göremez, controller doldurur
        public string SecurityKey { get; set; }

        [JsonIgnore]
        public string Issuer { get; set; } // token'ı veren

        [JsonIgnore]
        public string Audience { get; set; } // token'ın verildiği taraf
    }
}