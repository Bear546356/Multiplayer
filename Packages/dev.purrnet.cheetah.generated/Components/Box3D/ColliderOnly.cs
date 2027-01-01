// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.ColliderOnly: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A mark for a host whose objects have bodies and colliders apart, as Unity's do: a collider with no Rigidbody is in the
    /// match on a Static body all the same, and a character on a kinematic one. An object whose own code asks whether it has
    /// a body and that has none of its own has this. Nothing here reads it.
    /// <para>Purr's component Box3D.ColliderOnly, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/ColliderOnly")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class ColliderOnly : global::PurrNet.Cheetah.Unity.PurrComponent
    {

        public override string PurrName => "Box3D.ColliderOnly";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
        }

        // Purr's component Box3D.ColliderOnly, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.ColliderOnly")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
        public unsafe partial struct Value
        {
        }
    }
}
