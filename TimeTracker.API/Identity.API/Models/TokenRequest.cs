using System.ComponentModel.DataAnnotations;

namespace GVEX.API.Models
{
    public class TokenRequest
    {
        [Required]
        public string username { get; set; }
        [Required]
        public string password { get; set; }
    }

    public class TokenModel
    {
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
    }



}
