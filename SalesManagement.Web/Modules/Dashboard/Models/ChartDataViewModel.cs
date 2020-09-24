using Newtonsoft.Json;
using System.Collections.Generic;

namespace Dashboard.Models
{
    public class ChartDatasetViewModel
    {
        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("backgroundColor")]
        public string BackgroundColor { get; set; } = "transparent";

        [JsonProperty("borderColor")]
        public string BorderColor { get; set; }

        [JsonProperty("pointHoverBackgroundColor")]
        public string PointHoverBackgroundColor { get; set; } = "#fff";

        [JsonProperty("borderWidth")]
        public int BorderWidth { get; set; } = 2;

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("data")]
        public IList<long> Data { get; set; } = new List<long>();
    }

    public class ChartDataViewModel
    {
        [JsonProperty("labels")]
        public IEnumerable<string> Labels { get; set; }

        [JsonProperty("datasets")]
        public IList<ChartDatasetViewModel> Datasets { get; set; } = new List<ChartDatasetViewModel>();
    }
}
