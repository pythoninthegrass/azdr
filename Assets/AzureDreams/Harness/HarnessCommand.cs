#if AZDR_HARNESS
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AzureDreams.Harness
{
    // One parsed harness request: the command name plus the whole JSON object as its arguments.
    public sealed class HarnessCommand
    {
        public string Name { get; }

        public JObject Args { get; }

        private HarnessCommand(string name, JObject args)
        {
            Name = name;
            Args = args;
        }

        public static bool TryParse(string json, out HarnessCommand command, out string error)
        {
            command = null;
            if (string.IsNullOrWhiteSpace(json))
            {
                error = "command JSON is empty";
                return false;
            }

            JObject root;
            try
            {
                root = JToken.Parse(json) as JObject;
            }
            catch (JsonException ex)
            {
                error = "malformed command JSON: " + ex.Message;
                return false;
            }

            if (root == null)
            {
                error = "command JSON must be an object";
                return false;
            }

            if (!(root["command"] is JValue { Type: JTokenType.String } name) || string.IsNullOrEmpty((string)name.Value))
            {
                error = "command JSON needs a non-empty string \"command\" field";
                return false;
            }

            command = new HarnessCommand((string)name.Value, root);
            error = null;
            return true;
        }
    }
}
#endif
