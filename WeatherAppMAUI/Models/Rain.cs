using Newtonsoft.Json;

namespace WeatherAppMAUI.Models;

public class Rain
{
    [JsonProperty("1h")] public double? _1h { get; set; }
}
