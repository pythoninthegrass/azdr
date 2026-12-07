#if AZDR_HARNESS
using System;
using Newtonsoft.Json.Linq;

namespace AzureDreams.Harness
{
    public static class HarnessRunner
    {
        // Runs one handler and wraps the outcome in a result; a thrown handler exception becomes a failure.
        public static HarnessResult Run(HarnessCommand command, Func<HarnessCommand, JObject> execute)
        {
            try
            {
                return HarnessResult.Success(command.Name, execute(command));
            }
            catch (Exception ex)
            {
                return HarnessResult.Failure(command.Name, ex.Message);
            }
        }
    }
}
#endif
