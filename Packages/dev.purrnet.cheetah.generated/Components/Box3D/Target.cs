// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.Target: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// Where a body is to be after the next step, which takes it there (Unity's Rigidbody.MovePosition and MoveRotation):
    /// a kinematic body goes there over the step, as fast as that takes, so it carries what rides it and pushes what's in
    /// its way, and is left there, to the bit, with no speed; any other is put there as the step starts, as writing its
    /// place would. `moves` and `turns` say which of the two the code set, and the step spends them: one it doesn't say
    /// stays as it is. An entity that's to be moved this way is spawned with one, set when it's to move: an entity that
    /// has none pays nothing for any of it, and one that has one moves to no other archetype for it.
    /// <para>Purr's component Box3D.Target, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/Target")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class Target : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public global::UnityEngine.Vector3 position = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public global::UnityEngine.Quaternion rotation = new global::UnityEngine.Quaternion(0f, 0f, 0f, 1f);
        /// <summary>`position` is where the body is to be</summary>
        public bool moves = false;
        /// <summary>`rotation` is how it's to be turned</summary>
        public bool turns = false;

        public override string PurrName => "Box3D.Target";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.position = v.position;
            this.rotation = v.rotation;
            this.moves = v.moves;
            this.turns = v.turns;
        }

        // Purr's component Box3D.Target, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Target")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 32)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 position;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Quaternion rotation;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public bool moves;
            [global::System.Runtime.InteropServices.FieldOffset(29)] public bool turns;
        }
    }
}
