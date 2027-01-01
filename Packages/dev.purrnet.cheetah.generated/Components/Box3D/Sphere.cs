// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.Sphere: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A sphere on the entity's body.
    /// <para>Purr's component Box3D.Sphere, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/Sphere")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    [global::PurrNet.Cheetah.Unity.PurrShape("sphere", "radius", "offset", "")]
    public sealed partial class Sphere : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public float radius = 0.5f;
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public global::UnityEngine.Vector3 offset = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public float density = 1000f;
        public float friction = 0.600000024f;
        public float bounce = 0f;
        public bool sensor = false;
        public bool off = false;

        public override string PurrName => "Box3D.Sphere";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.radius = v.radius;
            this.radius = global::PurrNet.Cheetah.Unity.PurrScale.Unscale(this.radius, transform, global::PurrNet.Cheetah.Unity.PurrScale.By.LargestScale);
            this.offset = v.offset;
            this.offset = global::PurrNet.Cheetah.Unity.PurrParts.Placed(this.offset, this, global::PurrNet.Cheetah.Unity.PurrScale.By.Scale);
            this.density = v.density;
            this.friction = v.friction;
            this.bounce = v.bounce;
            this.sensor = v.sensor;
            this.off = v.off;
        }

        // Purr's component Box3D.Sphere, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Sphere")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 36)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float radius;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public global::UnityEngine.Vector3 offset;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public float density;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public float friction;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float bounce;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public bool sensor;
            [global::System.Runtime.InteropServices.FieldOffset(29)] public bool off;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public int cache;
        }
    }
}
