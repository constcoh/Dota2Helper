using System.Text.Json.Serialization;

namespace Dota2Helper.Core
{
    public class AbilitySettings
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("damage_type")]
        public string DamageType { get; set; }

        [JsonPropertyName("damage_count")]
        public int DamageCount { get; set; }

        [JsonPropertyName("is_hard_control_ability")]
        public bool IsHardControlAbility { get; set; }
    }
}
