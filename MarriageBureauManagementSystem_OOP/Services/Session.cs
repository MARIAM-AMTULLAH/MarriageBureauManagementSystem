namespace MarriageBureauManagementSystem_OOP
{
    /// <summary>
    /// Remembers who is logged in while the app is running.
    /// </summary>
    public static class Session
    {
        public static Client Current { get; private set; }

        public static bool IsLoggedIn
        {
            get { return Current != null; }
        }

        public static void Start(Client client)
        {
            Current = client;
        }

        public static void End()
        {
            Current = null;
        }
    }
}
