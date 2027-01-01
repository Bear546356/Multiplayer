// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.HullCollider: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A convex hull of points, on any body: its own points, or those of a mesh the Unity editor exported (`baked`;
    /// its triangles aren't read), not both. Scale, then rotation, then offset apply in body
    /// space. Box3D keeps at most 128 corners, 128 faces and 128 edges, the furthest out.
    ///
    /// The hull cooked is then moved as a whole, without cooking it again: scaled by `moveScale`, turned by
    /// `moveRotation`, then moved by `moveOffset`. What changes every tick goes there (a collider on an animated bone:
    /// the hull cooked in the bone's frame, moved where the bone is), and costs a few numbers a corner and a face.
    /// <para>Purr's component Box3D.HullCollider, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/HullCollider")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class HullCollider : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertices = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
        /// <summary>An asset's, whose ID is all a step compares</summary>
        public global::System.Collections.Generic.List<byte> baked = new global::System.Collections.Generic.List<byte>();
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public global::UnityEngine.Vector3 scale = new global::UnityEngine.Vector3(1f, 1f, 1f);
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public global::UnityEngine.Vector3 offset = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public global::UnityEngine.Quaternion rotation = new global::UnityEngine.Quaternion(0f, 0f, 0f, 1f);
        public global::UnityEngine.Vector3 moveScale = new global::UnityEngine.Vector3(1f, 1f, 1f);
        public global::UnityEngine.Quaternion moveRotation = new global::UnityEngine.Quaternion(0f, 0f, 0f, 1f);
        public global::UnityEngine.Vector3 moveOffset = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public float density = 1000f;
        public float friction = 0.600000024f;
        public float bounce = 0f;
        public bool sensor = false;
        public bool off = false;

        public override string PurrName => "Box3D.HullCollider";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.vertices = global::PurrNet.Cheetah.Unity.PurrRead.List<global::UnityEngine.Vector3, global::UnityEngine.Vector3>(packet, runner, v.vertices.handle, (e0, p0, r0) => e0, this.vertices);
            this.baked = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v.baked.handle, (e0, p0, r0) => e0, this.baked);
            this.scale = v.scale;
            this.scale = global::PurrNet.Cheetah.Unity.PurrScale.Unscale(this.scale, transform, global::PurrNet.Cheetah.Unity.PurrScale.By.Scale);
            this.offset = v.offset;
            this.offset = global::PurrNet.Cheetah.Unity.PurrParts.Placed(this.offset, this, global::PurrNet.Cheetah.Unity.PurrScale.By.Scale);
            this.rotation = v.rotation;
            this.moveScale = v.moveScale;
            this.moveRotation = v.moveRotation;
            this.moveOffset = v.moveOffset;
            this.density = v.density;
            this.friction = v.friction;
            this.bounce = v.bounce;
            this.sensor = v.sensor;
            this.off = v.off;
        }

        // Purr's component Box3D.HullCollider, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.HullCollider")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 120)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrList vertices;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::PurrNet.Cheetah.Unity.PurrList baked;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::UnityEngine.Vector3 scale;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public global::UnityEngine.Vector3 offset;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public global::UnityEngine.Quaternion rotation;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public global::UnityEngine.Vector3 moveScale;
            [global::System.Runtime.InteropServices.FieldOffset(68)] public global::UnityEngine.Quaternion moveRotation;
            [global::System.Runtime.InteropServices.FieldOffset(84)] public global::UnityEngine.Vector3 moveOffset;
            [global::System.Runtime.InteropServices.FieldOffset(96)] public float density;
            [global::System.Runtime.InteropServices.FieldOffset(100)] public float friction;
            [global::System.Runtime.InteropServices.FieldOffset(104)] public float bounce;
            [global::System.Runtime.InteropServices.FieldOffset(108)] public bool sensor;
            [global::System.Runtime.InteropServices.FieldOffset(109)] public bool off;
            [global::System.Runtime.InteropServices.FieldOffset(112)] public int cache;
        }
    }
}
