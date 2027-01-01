// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.JointDrive: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A drive, beside a PrismaticJoint, a RevoluteJoint, a SphericalJoint or a DistanceJoint and in place of its spring, as
    /// PhysX's joints, Godot's and Unreal's constraints have them: it pulls to the joint's target (targetTranslation,
    /// targetAngle, targetRotation, length) by `stiffness` times how far that is, and to its speed by `damping` times how far
    /// that is, with `maxForce` at the most.
    /// <para>Purr's component Box3D.JointDrive, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/JointDrive")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class JointDrive : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        /// <summary>Newtons a meter, or newton meters a radian; a ball's swing</summary>
        public float stiffness = 0f;
        /// <summary>Newton seconds a meter, or newton meter seconds a radian</summary>
        public float damping = 0f;
        public float maxForce = 9.99999996e+11f;
        /// <summary>A ball's twist</summary>
        public float twistStiffness = 0f;
        public float twistDamping = 0f;
        public float twistMaxForce = 9.99999996e+11f;
        /// <summary>A slider's and a distance's meters a second, a hinge's radians; a ball's of its twist, about b's own axis</summary>
        public float speed = 0f;
        /// <summary>A ball's radians a second beside that, in a's joint frame</summary>
        public global::UnityEngine.Vector3 velocity = new global::UnityEngine.Vector3(0f, 0f, 0f);
        /// <summary>Each of the numbers is for a kilogram (or kilogram square meter) of what it moves</summary>
        public bool acceleration = false;
        /// <summary>...but maxForce and twistMaxForce, which are of force even so</summary>
        public bool forceLimit = false;

        public override string PurrName => "Box3D.JointDrive";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.stiffness = v.stiffness;
            this.damping = v.damping;
            this.maxForce = v.maxForce;
            this.twistStiffness = v.twistStiffness;
            this.twistDamping = v.twistDamping;
            this.twistMaxForce = v.twistMaxForce;
            this.speed = v.speed;
            this.velocity = v.velocity;
            this.acceleration = v.acceleration;
            this.forceLimit = v.forceLimit;
        }

        // Purr's component Box3D.JointDrive, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.JointDrive")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 44)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float stiffness;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float damping;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float maxForce;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public float twistStiffness;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public float twistDamping;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public float twistMaxForce;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float speed;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public global::UnityEngine.Vector3 velocity;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public bool acceleration;
            [global::System.Runtime.InteropServices.FieldOffset(41)] public bool forceLimit;
        }
    }
}
