// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.HeightFieldCollider: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// <para>Purr's component Box3D.HeightFieldCollider, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/HeightFieldCollider")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class HeightFieldCollider : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        /// <summary>Row major: x + z * columns</summary>
        public global::System.Collections.Generic.List<float> heights = new global::System.Collections.Generic.List<float>();
        /// <summary>Optional: one byte per cell; nonzero means a hole</summary>
        public global::System.Collections.Generic.List<byte> holes = new global::System.Collections.Generic.List<byte>();
        /// <summary>
        /// Or, not both, a terrain the engine's editor exported: its heights, holes, columns,
        /// rows and the spacing of its grid, which `scale` multiplies
        /// </summary>
        public global::System.Collections.Generic.List<byte> baked = new global::System.Collections.Generic.List<byte>();
        public int columns = 0;
        public int rows = 0;
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public global::UnityEngine.Vector3 scale = new global::UnityEngine.Vector3(1f, 1f, 1f);
        public float minimumHeight = 0f;
        public float maximumHeight = 1f;
        public float friction = 0.600000024f;
        public float bounce = 0f;
        public bool off = false;

        public override string PurrName => "Box3D.HeightFieldCollider";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.heights = global::PurrNet.Cheetah.Unity.PurrRead.List<float, float>(packet, runner, v.heights.handle, (e0, p0, r0) => e0, this.heights);
            this.holes = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v.holes.handle, (e0, p0, r0) => e0, this.holes);
            this.baked = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v.baked.handle, (e0, p0, r0) => e0, this.baked);
            this.columns = v.columns;
            this.rows = v.rows;
            this.scale = v.scale;
            this.scale = global::PurrNet.Cheetah.Unity.PurrScale.Unscale(this.scale, transform, global::PurrNet.Cheetah.Unity.PurrScale.By.AbsScale);
            this.minimumHeight = v.minimumHeight;
            this.maximumHeight = v.maximumHeight;
            this.friction = v.friction;
            this.bounce = v.bounce;
            this.off = v.off;
        }

        // Purr's component Box3D.HeightFieldCollider, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.HeightFieldCollider")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 72)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrList heights;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::PurrNet.Cheetah.Unity.PurrList holes;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrList baked;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public int columns;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public int rows;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::UnityEngine.Vector3 scale;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public float minimumHeight;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public float maximumHeight;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public float friction;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public float bounce;
            [global::System.Runtime.InteropServices.FieldOffset(60)] public bool off;
            [global::System.Runtime.InteropServices.FieldOffset(64)] public int cache;
        }
    }
}
