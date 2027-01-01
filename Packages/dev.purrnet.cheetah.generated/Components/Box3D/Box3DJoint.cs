// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.Joint: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// ---------------------------------------------------------------------------
    /// Joints are entities with Joint and exactly one type's settings component.
    /// Anchors and rotations are local to the corresponding body's origin.
    /// <para>Purr's component Box3D.Joint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/Joint")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    [global::PurrNet.Cheetah.Unity.PurrJoint("a", "b", "anchorA", "anchorB", "rotationA", "rotationB")]
    public sealed partial class Box3DJoint : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        /// <summary>The bodies it joins, which in a sharded world are kept on one shard with it</summary>
        public global::UnityEngine.GameObject a;
        public global::UnityEngine.GameObject b;
        public global::UnityEngine.Vector3 anchorA = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public global::UnityEngine.Vector3 anchorB = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public global::UnityEngine.Quaternion rotationA = new global::UnityEngine.Quaternion(0f, 0f, 0f, 1f);
        public global::UnityEngine.Quaternion rotationB = new global::UnityEngine.Quaternion(0f, 0f, 0f, 1f);
        public float constraintHertz = 60f;
        public float constraintDampingRatio = 2f;
        public bool enabled = true;
        public bool collideConnected = false;
        /// <summary>Read back after the step, in newtons</summary>
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public global::UnityEngine.Vector3 force;
        /// <summary>Read back after the step, in newton meters</summary>
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public global::UnityEngine.Vector3 torque;

        public override string PurrName => "Box3D.Joint";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.a = runner.GameObjectOf(v.a);
            this.b = runner.GameObjectOf(v.b);
            this.anchorA = v.anchorA;
            this.anchorB = v.anchorB;
            this.rotationA = v.rotationA;
            this.rotationB = v.rotationB;
            this.constraintHertz = v.constraintHertz;
            this.constraintDampingRatio = v.constraintDampingRatio;
            this.enabled = v.enabled;
            this.collideConnected = v.collideConnected;
            this.force = v.force;
            this.torque = v.torque;
        }

        // Purr's component Box3D.Joint, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Joint")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 136)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId a;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId b;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::UnityEngine.Vector3 anchorA;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public global::UnityEngine.Vector3 anchorB;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public global::UnityEngine.Quaternion rotationA;
            [global::System.Runtime.InteropServices.FieldOffset(72)] public global::UnityEngine.Quaternion rotationB;
            [global::System.Runtime.InteropServices.FieldOffset(88)] public float constraintHertz;
            [global::System.Runtime.InteropServices.FieldOffset(92)] public float constraintDampingRatio;
            [global::System.Runtime.InteropServices.FieldOffset(96)] public bool enabled;
            [global::System.Runtime.InteropServices.FieldOffset(97)] public bool collideConnected;
            [global::System.Runtime.InteropServices.FieldOffset(104)] public long id;
            [global::System.Runtime.InteropServices.FieldOffset(112)] public global::UnityEngine.Vector3 force;
            [global::System.Runtime.InteropServices.FieldOffset(124)] public global::UnityEngine.Vector3 torque;
        }
    }
}
