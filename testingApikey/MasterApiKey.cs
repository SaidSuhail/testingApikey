namespace testingApikey
{
    public class MasterApiKey
    {
        public int Id { get; set; }
        public string KeyName { get; set; } = "masterkey";
        public string KeyValue { get; set; }
        public DateTime LastRotated { get; set; }
        public int RotationHours { get; set; }
    }
}
