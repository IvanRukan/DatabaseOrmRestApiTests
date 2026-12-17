namespace DatabaseOrmRestApiTests.Framework.Models
{
    public class GenerationConfig
    {
        public required int TitleMinLength { get; set; }
        public required int TitleMaxLength { get; set; }
        public required int BodyMinLength { get; set; }
        public required int BodyMaxLength { get; set; }
    }
}
