#if AZDR_HARNESS
using System;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
using AOT;
using UnityEngine;
#endif

namespace AzureDreams.Harness
{
    // Exposes DevHarness.Run to page script as window.azdrHarness(json) -> json; azdrHarnessReady flips true once installed.
    // Synchronous only: the result is whatever the handler returns in the same call, so work that needs more than one frame must return a pending result and be polled by a later command.
    public static class HarnessBridge
    {
        public const string EntryPoint = "azdrHarness";

        public const string ReadyFlag = "azdrHarnessReady";

        // Never throws: the page call must always get a JSON string back.
        public static string Receive(string json)
        {
            try
            {
                return DevHarness.Run(json);
            }
            catch (Exception ex)
            {
                return HarnessResult.Failure(null, ex.Message).ToJson();
            }
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        private delegate void ReceiveCallback(IntPtr json);

        [DllImport("__Internal")] private static extern void AzureHarnessInstall(ReceiveCallback callback);

        [DllImport("__Internal")] private static extern void AzureHarnessSetResult(string result);

        [MonoPInvokeCallback(typeof(ReceiveCallback))]
        private static void OnReceive(IntPtr json) => AzureHarnessSetResult(Receive(Marshal.PtrToStringUTF8(json)));

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Install() => AzureHarnessInstall(OnReceive);
#endif
    }
}
#endif
