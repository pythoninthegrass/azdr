#if AZDR_HARNESS
using Newtonsoft.Json.Linq;

namespace AzureDreams.Harness
{
    // The outcome of one harness command: {command, ok, result} on success, {command, ok, error} on failure.
    public readonly struct HarnessResult
    {
        public string Command { get; }

        public bool Ok { get; }

        public JObject Result { get; }

        public string Error { get; }

        private HarnessResult(string command, bool ok, JObject result, string error)
        {
            Command = command;
            Ok = ok;
            Result = result;
            Error = error;
        }

        public static HarnessResult Success(string command, JObject result) => new HarnessResult(command, true, result, null);

        public static HarnessResult Failure(string command, string error) => new HarnessResult(command, false, null, error);

        public string ToJson()
        {
            var root = new JObject { ["command"] = Command, ["ok"] = Ok };
            if (Ok)
            {
                root["result"] = Result == null ? JValue.CreateNull() : Result.DeepClone();
            }
            else
            {
                root["error"] = Error;
            }

            return root.ToString(Newtonsoft.Json.Formatting.None);
        }
    }
}
#endif
