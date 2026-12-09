using Newtonsoft.Json;
using OpenVkNetApi.Utils;

sealed class BoolProbe
{
    [JsonProperty("a")]
    [JsonConverter(typeof(BoolToIntConverter))]
    public bool? A { get; set; }

    [JsonProperty("b")]
    [JsonConverter(typeof(BoolToIntConverter))]
    public bool B { get; set; }

    [JsonProperty("c")]
    [JsonConverter(typeof(BoolToIntConverter))]
    public bool C { get; set; }

    [JsonProperty("d")]
    [JsonConverter(typeof(BoolToIntConverter))]
    public bool D { get; set; }

    [JsonProperty("after")]
    public string After { get; set; }
}
