// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.SphericalJoint: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// <para>Purr's component Box3D.SphericalJoint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/SphericalJoint")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class SphericalJoint : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public float hertz = 0f;
        public float dampingRatio = 0f;
        public global::UnityEngine.Quaternion targetRotation = new global::UnityEngine.Quaternion(0f, 0f, 0f, 1f);
        public float coneAngle = 0f;
        public float lowerTwistAngle = 0f;
        public float upperTwistAngle = 0f;
        public float maxMotorTorque = 0f;
        public global::UnityEngine.Vector3 motorVelocity = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public bool enableSpring = false;
        public bool enableConeLimit = false;
        public bool enableTwistLimit = false;
        public bool enableMotor = false;

        public override string PurrName => "Box3D.SphericalJoint";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.hertz = v.hertz;
            this.dampingRatio = v.dampingRatio;
            this.targetRotation = v.targetRotation;
            this.coneAngle = v.coneAngle;
            this.lowerTwistAngle = v.lowerTwistAngle;
            this.upperTwistAngle = v.upperTwistAngle;
            this.maxMotorTorque = v.maxMotorTorque;
            this.motorVelocity = v.motorVelocity;
            this.enableSpring = v.enableSpring;
            this.enableConeLimit = v.enableConeLimit;
            this.enableTwistLimit = v.enableTwistLimit;
            this.enableMotor = v.enableMotor;
        }

        // Purr's component Box3D.SphericalJoint, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.SphericalJoint")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 56)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float hertz;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float dampingRatio;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::UnityEngine.Quaternion targetRotation;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float coneAngle;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public float lowerTwistAngle;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public float upperTwistAngle;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public float maxMotorTorque;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public global::UnityEngine.Vector3 motorVelocity;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public bool enableSpring;
            [global::System.Runtime.InteropServices.FieldOffset(53)] public bool enableConeLimit;
            [global::System.Runtime.InteropServices.FieldOffset(54)] public bool enableTwistLimit;
            [global::System.Runtime.InteropServices.FieldOffset(55)] public bool enableMotor;
        }
    }
}
