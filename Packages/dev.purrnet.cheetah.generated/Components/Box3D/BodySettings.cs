// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.BodySettings: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// Optional controls beyond Body's pose, speeds and impulses. Forces are world
    /// space, applied at the center of mass for one tick, and then cleared.
    /// <para>Purr's component Box3D.BodySettings, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/BodySettings")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class BodySettings : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public global::UnityEngine.Vector3 force = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public global::UnityEngine.Vector3 torque = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public float sleepSpeed = 0.0500000007f;
        public float safetyFactor = 0.5f;
        public bool enabled = true;
        public bool sleeping = true;
        public bool lockPositionX = false;
        public bool lockPositionY = false;
        public bool lockPositionZ = false;
        public bool lockRotationX = false;
        public bool lockRotationY = false;
        public bool lockRotationZ = false;
        public bool fastRotation = false;
        public bool contactRecycling = true;

        public override string PurrName => "Box3D.BodySettings";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.force = v.force;
            this.torque = v.torque;
            this.sleepSpeed = v.sleepSpeed;
            this.safetyFactor = v.safetyFactor;
            this.enabled = v.enabled;
            this.sleeping = v.sleeping;
            this.lockPositionX = v.lockPositionX;
            this.lockPositionY = v.lockPositionY;
            this.lockPositionZ = v.lockPositionZ;
            this.lockRotationX = v.lockRotationX;
            this.lockRotationY = v.lockRotationY;
            this.lockRotationZ = v.lockRotationZ;
            this.fastRotation = v.fastRotation;
            this.contactRecycling = v.contactRecycling;
        }

        // Purr's component Box3D.BodySettings, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.BodySettings")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 44)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 force;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Vector3 torque;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float sleepSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public float safetyFactor;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public bool enabled;
            [global::System.Runtime.InteropServices.FieldOffset(33)] public bool sleeping;
            [global::System.Runtime.InteropServices.FieldOffset(34)] public bool lockPositionX;
            [global::System.Runtime.InteropServices.FieldOffset(35)] public bool lockPositionY;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public bool lockPositionZ;
            [global::System.Runtime.InteropServices.FieldOffset(37)] public bool lockRotationX;
            [global::System.Runtime.InteropServices.FieldOffset(38)] public bool lockRotationY;
            [global::System.Runtime.InteropServices.FieldOffset(39)] public bool lockRotationZ;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public bool fastRotation;
            [global::System.Runtime.InteropServices.FieldOffset(41)] public bool contactRecycling;
        }
    }
}
