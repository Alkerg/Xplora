namespace Xplora.Services
{
    public class AuthCookie
    {
        public const string Name = "xplora_session";

        public void Append(HttpResponse response, string jwt)
        {
            response.Cookies.Append(Name, jwt, BuildOptions());
        }

        public void Delete(HttpResponse response)
        {
            response.Cookies.Delete(Name, BuildOptions());
        }

        private CookieOptions BuildOptions() => new()
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/",
            IsEssential = true
        };
    }
}
