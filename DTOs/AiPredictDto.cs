namespace SmartFarm.DTOs
{
    public class AiPredictDto
    {
        public string Prediction {  get; set; }=string.Empty;
        public float Confidence {  get; set; }
        public List<string> Recommendations { get; set; }
    }
}
