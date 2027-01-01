// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.MeshCollider: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// An indexed triangle surface on a static body: its points and triangles, or a mesh
    /// the engine's editor exported (`baked`), not both.
    /// Indices are zero-based triples, counterclockwise from the front. Scale, then
    /// rotation, then offset apply in body space. At most 1,048,576 points and as
    /// many triangles. Geometry and material changes apply at the next physics step.
    ///
    /// Another `moveScale` alone scales the mesh as it was cooked, about the body's own axes, without cooking it again: what
    /// code resizes as a match runs goes there. An axis nearer 0 than 0.01 counts as that.
    /// <para>Purr's component Box3D.MeshCollider, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/MeshCollider")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class Box3DMeshCollider : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertices = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
        public global::System.Collections.Generic.List<int> indices = new global::System.Collections.Generic.List<int>();
        /// <summary>An asset's, whose ID is all a step compares</summary>
        public global::System.Collections.Generic.List<byte> baked = new global::System.Collections.Generic.List<byte>();
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public global::UnityEngine.Vector3 scale = new global::UnityEngine.Vector3(1f, 1f, 1f);
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public global::UnityEngine.Vector3 offset = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public global::UnityEngine.Quaternion rotation = new global::UnityEngine.Quaternion(0f, 0f, 0f, 1f);
        public global::UnityEngine.Vector3 moveScale = new global::UnityEngine.Vector3(1f, 1f, 1f);
        public float friction = 0.600000024f;
        public float bounce = 0f;
        public bool off = false;

        public override string PurrName => "Box3D.MeshCollider";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.vertices = global::PurrNet.Cheetah.Unity.PurrRead.List<global::UnityEngine.Vector3, global::UnityEngine.Vector3>(packet, runner, v.vertices.handle, (e0, p0, r0) => e0, this.vertices);
            this.indices = global::PurrNet.Cheetah.Unity.PurrRead.List<int, int>(packet, runner, v.indices.handle, (e0, p0, r0) => e0, this.indices);
            this.baked = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v.baked.handle, (e0, p0, r0) => e0, this.baked);
            this.scale = v.scale;
            this.scale = global::PurrNet.Cheetah.Unity.PurrScale.Unscale(this.scale, transform, global::PurrNet.Cheetah.Unity.PurrScale.By.Scale);
            this.offset = v.offset;
            this.offset = global::PurrNet.Cheetah.Unity.PurrParts.Placed(this.offset, this, global::PurrNet.Cheetah.Unity.PurrScale.By.Scale);
            this.rotation = v.rotation;
            this.moveScale = v.moveScale;
            this.friction = v.friction;
            this.bounce = v.bounce;
            this.off = v.off;
        }

        // Purr's component Box3D.MeshCollider, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.MeshCollider")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 96)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrList vertices;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::PurrNet.Cheetah.Unity.PurrList indices;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrList baked;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public global::UnityEngine.Vector3 scale;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public global::UnityEngine.Vector3 offset;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public global::UnityEngine.Quaternion rotation;
            [global::System.Runtime.InteropServices.FieldOffset(64)] public global::UnityEngine.Vector3 moveScale;
            [global::System.Runtime.InteropServices.FieldOffset(76)] public float friction;
            [global::System.Runtime.InteropServices.FieldOffset(80)] public float bounce;
            [global::System.Runtime.InteropServices.FieldOffset(84)] public bool off;
            [global::System.Runtime.InteropServices.FieldOffset(88)] public int cache;
        }
    }
}
