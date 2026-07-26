namespace ExpenseTrackerC_
{
    public static class Constants
    {
        public static class ConnectionStringPlaceHolders
        {
            public static readonly string Database = "<DATABASE>";
            public static readonly string Host = "<HOST>";
            public static readonly string Port = "<PORT>";
            public static readonly string Username = "<USERNAME>";
            public static readonly string Password = "<PASSWORD>";
        }

        public static class EnvVariables
        {
            public static readonly string Database = "DB_NAME";
            public static readonly string Host = "DB_HOST";
            public static readonly string Port = "DB_PORT";
            public static readonly string Username = "DB_USER";
            public static readonly string Password = "DB_PASSWORD";
        }

        public static class Supabase
        {
            public static readonly string Url = "SUPABASE_URL";
            public static readonly string JwtEndpoint = "/auth/v1/.well-known/jwks.json";
        }
    }
}
