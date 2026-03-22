using InnovateTaskManagerApp.Application.Models;

namespace InnovateTaskManagerApp.Application.Session
{
    public class AuthSession
    {
        private string? _token;
        private MeResponse? _currentUser;

        public string? Token
        {
            get { return _token; }
        }

        public bool IsAuthenticated
        {
            get { return !string.IsNullOrWhiteSpace(_token); }
        }

        public MeResponse? CurrentUser
        {
            get { return _currentUser; }
        }

        public string? CurrentRole
        {
            get { return _currentUser?.Role; }
        }

        public int? CurrentUserId
        {
            get
            {
                if (int.TryParse(_currentUser?.UserId, out int id))
                {
                    return id;
                }

                return null;
            }
        }

        public void SetToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentException("Token is empty.");
            }

            _token = token;
        }

        public void SetCurrentUser(MeResponse currentUser)
        {
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
        }

        public void Clear()
        {
            _token = null;
            _currentUser = null;
        }
    }
}