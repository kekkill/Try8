namespace InnovateTaskManagerApp.Application.Session
{
    public class AuthSession
    {
        private string? _token;

        public string? Token
        {
            get
            {
                return _token;
            }
        }

        public bool IsAuthenticated
        {
            get
            {
                return !string.IsNullOrWhiteSpace(_token);
            }
        }

        public void SetToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentException("Token is empty");
            }

            _token = token;
        }

        public void Clear()
        {
            _token = null;
        }
    }
}