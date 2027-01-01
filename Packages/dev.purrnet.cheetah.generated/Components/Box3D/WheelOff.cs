// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.WheelOff: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A wheel whose entity is off, until it's on again: it's out of its car as a body that's off is out of the world, and
    /// what holds the car up is the others. Kept beside it, so that a wheel that never is costs nothing
    /// <para>Purr's component Box3D.WheelOff, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    // Its package's own (its unity.json): no GameObject is given it in Unity
    [global::UnityEngine.AddComponentMenu("")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class WheelOff : global::PurrNet.Cheetah.Unity.PurrComponent
    {

        public override string PurrName => "Box3D.WheelOff";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
        }

        // Purr's component Box3D.WheelOff, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.WheelOff")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
        public unsafe partial struct Value
        {
        }
    }
}
