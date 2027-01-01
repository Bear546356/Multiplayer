// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.MotorJoint: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// <para>Purr's component Box3D.MotorJoint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/MotorJoint")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class MotorJoint : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public global::UnityEngine.Vector3 linearVelocity = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public global::UnityEngine.Vector3 angularVelocity = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public float maxVelocityForce = 0f;
        public float maxVelocityTorque = 0f;
        public float linearHertz = 0f;
        public float linearDampingRatio = 0f;
        public float maxSpringForce = 0f;
        public float angularHertz = 0f;
        public float angularDampingRatio = 0f;
        public float maxSpringTorque = 0f;

        public override string PurrName => "Box3D.MotorJoint";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.linearVelocity = v.linearVelocity;
            this.angularVelocity = v.angularVelocity;
            this.maxVelocityForce = v.maxVelocityForce;
            this.maxVelocityTorque = v.maxVelocityTorque;
            this.linearHertz = v.linearHertz;
            this.linearDampingRatio = v.linearDampingRatio;
            this.maxSpringForce = v.maxSpringForce;
            this.angularHertz = v.angularHertz;
            this.angularDampingRatio = v.angularDampingRatio;
            this.maxSpringTorque = v.maxSpringTorque;
        }

        // Purr's component Box3D.MotorJoint, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.MotorJoint")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 56)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 linearVelocity;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Vector3 angularVelocity;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float maxVelocityForce;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public float maxVelocityTorque;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public float linearHertz;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public float linearDampingRatio;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public float maxSpringForce;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public float angularHertz;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public float angularDampingRatio;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public float maxSpringTorque;
        }
    }
}
