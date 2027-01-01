// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.WheelJoint: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// <para>Purr's component Box3D.WheelJoint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/WheelJoint")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class WheelJoint : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public float suspensionHertz = 1f;
        public float suspensionDampingRatio = 0.699999988f;
        public float lowerSuspensionLimit = 0f;
        public float upperSuspensionLimit = 0f;
        public float maxSpinTorque = 0f;
        public float spinSpeed = 0f;
        public float steeringHertz = 1f;
        public float steeringDampingRatio = 0.699999988f;
        public float targetSteeringAngle = 0f;
        public float maxSteeringTorque = 0f;
        public float lowerSteeringLimit = 0f;
        public float upperSteeringLimit = 0f;
        public bool enableSuspensionSpring = true;
        public bool enableSuspensionLimit = false;
        public bool enableSpinMotor = false;
        public bool enableSteering = false;
        public bool enableSteeringLimit = false;

        public override string PurrName => "Box3D.WheelJoint";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.suspensionHertz = v.suspensionHertz;
            this.suspensionDampingRatio = v.suspensionDampingRatio;
            this.lowerSuspensionLimit = v.lowerSuspensionLimit;
            this.upperSuspensionLimit = v.upperSuspensionLimit;
            this.maxSpinTorque = v.maxSpinTorque;
            this.spinSpeed = v.spinSpeed;
            this.steeringHertz = v.steeringHertz;
            this.steeringDampingRatio = v.steeringDampingRatio;
            this.targetSteeringAngle = v.targetSteeringAngle;
            this.maxSteeringTorque = v.maxSteeringTorque;
            this.lowerSteeringLimit = v.lowerSteeringLimit;
            this.upperSteeringLimit = v.upperSteeringLimit;
            this.enableSuspensionSpring = v.enableSuspensionSpring;
            this.enableSuspensionLimit = v.enableSuspensionLimit;
            this.enableSpinMotor = v.enableSpinMotor;
            this.enableSteering = v.enableSteering;
            this.enableSteeringLimit = v.enableSteeringLimit;
        }

        // Purr's component Box3D.WheelJoint, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.WheelJoint")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 56)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float suspensionHertz;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float suspensionDampingRatio;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float lowerSuspensionLimit;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public float upperSuspensionLimit;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public float maxSpinTorque;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public float spinSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float steeringHertz;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public float steeringDampingRatio;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public float targetSteeringAngle;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public float maxSteeringTorque;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public float lowerSteeringLimit;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public float upperSteeringLimit;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public bool enableSuspensionSpring;
            [global::System.Runtime.InteropServices.FieldOffset(49)] public bool enableSuspensionLimit;
            [global::System.Runtime.InteropServices.FieldOffset(50)] public bool enableSpinMotor;
            [global::System.Runtime.InteropServices.FieldOffset(51)] public bool enableSteering;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public bool enableSteeringLimit;
        }
    }
}
