// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.CollisionFilter: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// Shared by the shapes on this entity, including a Part's shapes. Categories
    /// and masks are bit sets. Equal nonzero groups override the masks: positive
    /// groups collide and negative groups do not. Sensors never see other sensors.
    /// <para>Purr's component Box3D.CollisionFilter, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/CollisionFilter")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class CollisionFilter : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public long category = 1L;
        public long mask = -1L;
        public int group = 0;

        public override string PurrName => "Box3D.CollisionFilter";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.category = v.category;
            this.mask = v.mask;
            this.group = v.group;
        }

        // Purr's component Box3D.CollisionFilter, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.CollisionFilter")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long category;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long mask;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public int group;
        }
    }
}
