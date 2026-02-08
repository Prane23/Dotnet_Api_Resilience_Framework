using System.Text.Json.Nodes;


namespace Error_Handling.Utilities
{

    using System.Text.Json.Nodes;

    public static class JsonScrubber
    {
        private static readonly HashSet<string> SensitiveKeys = new()
    {
        "password", "pass", "pwd",
        "token", "access_token", "refresh_token",
        "secret",
        "creditcard", "cardnumber",
        "ssn",
        "email"
    };

        public static string Scrub(string json)
        {
            try
            {
                JsonNode? node = JsonNode.Parse(json);
                if (node != null)
                {
                    ScrubNode(node);
                    return node.ToJsonString();
                }
            }
            catch
            {
                // Not valid JSON → return raw
            }

            return json;
        }

        private static void ScrubNode(JsonNode node)
        {
            if (node is JsonObject obj)
            {
                // Iterate through key-value pairs safely
                foreach (var kvp in obj.ToList())
                {
                    var key = kvp.Key;
                    var value = kvp.Value;

                    if (SensitiveKeys.Contains(key.ToLower()))
                    {
                        obj[key] = "***MASKED***";
                    }
                    else if (value != null)
                    {
                        ScrubNode(value);
                    }
                }
            }
            else if (node is JsonArray arr)
            {
                foreach (JsonNode? item in arr)
                {
                    if (item != null)
                        ScrubNode(item);
                }
            }
        }
    }


}
