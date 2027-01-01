// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.Measured: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A joint measured as PhysX measures one, over the whole step, and broken as Unity breaks one: Unity's
    /// currentForce, currentTorque, breakForce and breakTorque. `force`
    /// and `torque` are the mean, over the last step's substeps, of what the joint held `b` by after each (the torque
    /// about its anchor): the force the joint gave over the step, as a body stopped in one step from 1 m/s by a
    /// joint holding its kilogram reads 59.81 newtons, where Joint.force, the last substep's, reads 9.81. A step in
    /// which the joint isn't solved (its bodies asleep) leaves them as they were. Once its force is longer than
    /// `breakForce` newtons, or its torque than `breakTorque` newton meters, its bodies are sent JointBroke and the joint's
    /// entity is destroyed: the step it broke in held, as PhysX's does, and the next holds nothing. Not in the first
    /// SETTLE_STEPS steps of the joint the world made for it, while Box3D's joint settles: a hinge holding 9.81 newton
    /// meters reads 7.0, 13.2, 9.4 over its first steps and is within 1% from its sixth. A limit that isn't a number
    /// never breaks the joint; one below zero breaks it as soon as it's tested.
    /// <para>Purr's component Box3D.Measured, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/Measured")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class Measured : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public float breakForce = 3.40282347e+38f;
        public float breakTorque = 3.40282347e+38f;
        public global::UnityEngine.Vector3 force = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public global::UnityEngine.Vector3 torque = new global::UnityEngine.Vector3(0f, 0f, 0f);
        /// <summary>The world's joint those were measured of (Joint.id), whose steps `steps` counts</summary>
        public long joint = 0L;
        /// <summary>...up to SETTLE_STEPS + 1</summary>
        public int steps = 0;
        /// <summary>`b`'s own joint, as Unity has one on the object it holds: `b` alone is sent JointBroke</summary>
        public bool own = false;

        public override string PurrName => "Box3D.Measured";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.breakForce = v.breakForce;
            this.breakTorque = v.breakTorque;
            this.force = v.force;
            this.torque = v.torque;
            this.joint = v.joint;
            this.steps = v.steps;
            this.own = v.own;
        }

        // Purr's component Box3D.Measured, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Measured")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 48)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float breakForce;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float breakTorque;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::UnityEngine.Vector3 force;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public global::UnityEngine.Vector3 torque;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public long joint;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public int steps;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public bool own;
        }
    }
}
