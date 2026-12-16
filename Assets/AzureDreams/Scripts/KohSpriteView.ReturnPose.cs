using UnityEngine;
namespace AzureDreamsReimagined
{
    public sealed partial class KohSpriteView
    {
        private const int ReturnPoseColumns = 6;
        private const float ReturnPoseDefaultPivotY = 11f;
        // Lowest pixel with alpha >= 32, measured from the bottom of each extracted cel.
        private static readonly int[,] ReturnPoseSupportRows =
        {
            { 1, 0, 2, 19, 11, 9 },
            { 5, 5, 6, 17, 11, 9 },
            { 6, 6, 7, 17, 10, 9 },
            { 4, 9, 8, 12, 9, 9 },
            { 4, 7, 9, 13, 9, 9 },
        };

        private Sprite[] _returnPoseFrames;
        private int _returnPoseTick = -1, _returnPoseOctant = 4;
        // DUNGEON.BIN return_magic_frames (0x800DD0F8): groups54..58,
        // update_return_magic_ascent selects the directional sequence as ascent begins.
        internal void PresentReturnPose(int tick)
        {
            _returnPoseTick = tick;
            if (tick >= 0 && _renderer)
            {
                PresentReturnPoseFrame(_returnPoseOctant);
                if(_rightWeapon)_rightWeapon.enabled=false;
                if(_leftShield)_leftShield.enabled=false;
            }
        }
        private bool PresentReturnPoseFrame(int octant)
        {
            if (_returnPoseTick < 0) return false;
            int column = _returnPoseTick < 2 ? 0 : _returnPoseTick < 6 ? 1 : _returnPoseTick < 18 ? 2 :
                _returnPoseTick < 20 ? 3 : _returnPoseTick < 22 ? 4 : 5;
            return PresentReturnPoseCel(octant, column);
        }

        private bool PresentReturnPoseCel(int octant, int column)
        {
            if (_returnPoseFrames == null)
            {
                var atlas = AssetMode.Load<Texture2D>("Tower/KohReturnPose");
                if (!atlas || atlas.width != ReturnPoseColumns * CellSize || atlas.height != AtlasRows * CellSize)
                    return false;

                _returnPoseFrames = new Sprite[AtlasRows * ReturnPoseColumns];
                for (int row = 0; row < AtlasRows; row++)
                for (int col = 0; col < ReturnPoseColumns; col++)
                {
                    var rect = new Rect(col * CellSize, (AtlasRows - 1 - row) * CellSize, CellSize, CellSize);
                    // Clear the floor without pulling cels already above the old anchor downward.
                    float pivotY = Mathf.Clamp(ReturnPoseSupportRows[row, col] - 0.25f, 0f, ReturnPoseDefaultPivotY);
                    var pivot = new Vector2(0.5f, pivotY / CellSize);
                    _returnPoseFrames[row * ReturnPoseColumns + col] =
                        Sprite.Create(atlas, rect, pivot, RetailPixelsPerUnit, 0, SpriteMeshType.FullRect);
                }
            }

            int index = AtlasRowByOctant[octant] * ReturnPoseColumns + column;
            _renderer.sprite = HdPoseFrame("return", index, ReturnPoseColumns, AtlasRows, CellSize,
                RetailPixelsPerUnit, new Vector2(CellSize * 0.5f, ReturnPoseDefaultPivotY), _returnPoseFrames) ??
                _returnPoseFrames[index];
            _renderer.flipX = octant is >= 1 and <= 3;
            return true;
        }
        private void ReleaseReturnPoseFrames()
        {
            if(_returnPoseFrames==null)return;
            foreach(var frame in _returnPoseFrames)if(frame)Destroy(frame);
            _returnPoseFrames=null;
        }
    }
}
