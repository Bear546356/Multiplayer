// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.Capsule: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A capsule on the entity's body, standing along its y: `height` from end to
    /// end, round ends included, around `offset`, and turned by `rotation` around it
    /// (a quarter turn about z lays it along x, as Unity's Direction X does).
    /// <para>Purr's component Box3D.Capsule, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/Capsule")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    [global::PurrNet.Cheetah.Unity.PurrShape("capsule", "radius", "offset", "height")]
    public sealed partial class Capsule : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public float radius = 0.5f;
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public float height = 2f;
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public global::UnityEngine.Vector3 offset = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public global::UnityEngine.Quaternion rotation = new global::UnityEngine.Quaternion(0f, 0f, 0f, 1f);
        public float density = 1000f;
        public float friction = 0.600000024f;
        public float bounce = 0f;
        public bool sensor = false;
        public bool off = false;

        public override string PurrName => "Box3D.Capsule";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.radius = v.radius;
            this.radius = global::PurrNet.Cheetah.Unity.PurrScale.Unscale(this.radius, transform, global::PurrNet.Cheetah.Unity.PurrScale.By.LargestScaleXZ);
            this.height = v.height;
            this.height = global::PurrNet.Cheetah.Unity.PurrScale.Unscale(this.height, transform, global::PurrNet.Cheetah.Unity.PurrScale.By.ScaleY);
            this.offset = v.offset;
            this.offset = global::PurrNet.Cheetah.Unity.PurrParts.Placed(this.offset, this, global::PurrNet.Cheetah.Unity.PurrScale.By.Scale);
            this.rotation = v.rotation;
            this.density = v.density;
            this.friction = v.friction;
            this.bounce = v.bounce;
            this.sensor = v.sensor;
            this.off = v.off;
        }

        // Purr's component Box3D.Capsule, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Capsule")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 56)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float radius;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float height;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::UnityEngine.Vector3 offset;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public global::UnityEngine.Quaternion rotation;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public float density;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public float friction;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public float bounce;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public bool sensor;
            [global::System.Runtime.InteropServices.FieldOffset(49)] public bool off;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public int cache;
        }
    }
}
