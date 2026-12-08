#if AZDR_HARNESS
using System;
using AzureDreamsReimagined;
using UnityEngine;

namespace AzureDreams.Harness
{
    // Finds the running game for the handlers; tests replace Provider with a fake.
    public static class HarnessGameLocator
    {
        public static Func<IHarnessGame> Provider = FindController;

        public static IHarnessGame Require() =>
            Provider() ?? throw new InvalidOperationException("no game controller in the scene (the harness needs the town or tower scene)");

        private static IHarnessGame FindController() => UnityEngine.Object.FindAnyObjectByType<TowerGameController>();
    }
}
#endif
