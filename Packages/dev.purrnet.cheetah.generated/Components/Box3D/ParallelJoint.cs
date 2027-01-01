// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.ParallelJoint: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// <para>Purr's component Box3D.ParallelJoint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/ParallelJoint")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class ParallelJoint : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public float hertz = 1f;
        public float dampingRatio = 1f;
        public float maxTorque = 9.99999996e+11f;

        public override string PurrName => "Box3D.ParallelJoint";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.hertz = v.hertz;
            this.dampingRatio = v.dampingRatio;
            this.maxTorque = v.maxTorque;
        }

        // Purr's component Box3D.ParallelJoint, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.ParallelJoint")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 12)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float hertz;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float dampingRatio;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float maxTorque;
        }
    }
}
