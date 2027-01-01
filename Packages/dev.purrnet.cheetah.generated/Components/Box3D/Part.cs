// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.Part: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// The entity's shapes are on another entity's body: `of`'s. An entity has one
    /// shape of each kind at most, so a body of several boxes is a body and a part
    /// for each box past its first. A part is an entity of its own: destroying it
    /// takes its shapes off the body, and it's destroyed with the body. One whose
    /// `of` has no body when its shapes would be made is destroyed too.
    /// <para>Purr's component Box3D.Part, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/Part")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    [global::PurrNet.Cheetah.Unity.PurrPart("of")]
    public sealed partial class Part : global::PurrNet.Cheetah.Unity.PurrComponent, global::PurrNet.Cheetah.Unity.IPurrPart
    {
        /// <summary>The body it's part of</summary>
        public global::UnityEngine.GameObject of;

        public override string PurrName => "Box3D.Part";

        // The GameObject of the body its entity is a part of, for the shapes beside it (PurrParts)
        global::UnityEngine.GameObject global::PurrNet.Cheetah.Unity.IPurrPart.PurrPartOf => of;

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.of = runner.GameObjectOf(v.of);
        }

        // Purr's component Box3D.Part, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Part")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 72)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId of;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public long box;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public long sphere;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public long capsule;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public long mesh;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public long hull;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public long heightField;
            [global::System.Runtime.InteropServices.FieldOffset(64)] public long body;
        }
    }
}
