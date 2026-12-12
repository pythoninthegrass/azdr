#if AZDR_HARNESS
namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        string IHarnessGame.LeaveTower()
        {
            if (_area != Area.Tower) return HarnessTowerGuard();
            if (_returnMagicPlaying) return "return magic is already in progress";
            if (_quakeAscending) return "a quake ascent is in progress; try again";
            if (_elevatorAscending) return "an elevator ascent is in progress; try again";
            if (_beldoSkipping) return "the Beldo scene is fast-forwarding; try again";
            if (_beldoScene != BeldoScene.None) return "a Beldo scene is in progress; try again";
            if (_towerArrivalPlaying || _kewneSkipTransition) return "the tower arrival is in progress; try again";
            if (_goUpTransition || _goDownTransition || _towerRun?.CurrentState == TowerRunManager.State.FloorTransition)
                return "a floor transition is in progress; try again";
            if (_kohCollapsePlaying) return "the tower defeat sequence is already in progress";

            var guard = HarnessTowerGuard();
            if (guard != null) return guard;
            if (BeldoHomecomingPending) return "Beldo homecoming is pending; use the scripted return";

            ReturnToTown(true);
            return null;
        }
    }
}
#endif
