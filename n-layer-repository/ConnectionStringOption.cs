namespace n_layer_repository
{
    public class ConnectionStringOption
    {
        public const string Key = "ConnectionStrings";
        public string SqlConnection { get; set; } = default!;
    }
}
