namespace InnovateTaskManagerApp.Api
{
    public class TokenStore
    {
        private readonly object _syncRoot = new object();
        private string? _token;

        public string? Token
        {
            get
            {
                lock (_syncRoot)
                {
                    return _token;
                }
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    ClearToken();
                    return;
                }

                SetToken(value);
            }
        }

        public string? GetToken()
        {
            lock (_syncRoot)
            {
                return _token;
            }
        }

        public void SetToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentException("Token cannot be null or empty.", nameof(token));
            }

            lock (_syncRoot)
            {
                _token = token;
            }
        }

        public void ClearToken()
        {
            lock (_syncRoot)
            {
                _token = null;
            }
        }

        public bool HasToken()
        {
            lock (_syncRoot)
            {
                return !string.IsNullOrWhiteSpace(_token);
            }
        }
    }
}