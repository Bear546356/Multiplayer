// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.CharacterController: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A character moved by code, as Unity's CharacterController is: an upright capsule, the entity's Capsule on a kinematic
    /// Body, that Physics.Move takes along a motion through the world as the last step left it. It stops at what it meets
    /// and slides along it, climbs a step up to `stepOffset` high and ground up to `slopeLimit` steep, and is kept
    /// `skinWidth` from what it touches (mover.inc). The code that moves it places it where it got to, and its body there
    /// with a Target: in Unity, at its Transform at each step (unity.json). What it meets doesn't move it; what comes at it
    /// is stopped by its body, unless it's off or lets bodies through (`enabled`, `detectCollisions`), which its
    /// CollisionFilter says (ControllerApart).
    /// <para>Purr's component Box3D.CharacterController, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/CharacterController")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class Box3DCharacterController : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        /// <summary>In degrees: ground steeper than this is a wall</summary>
        public float slopeLimit = 45f;
        /// <summary>A step up to this high is climbed</summary>
        public float stepOffset = 0.300000012f;
        /// <summary>How far the capsule is kept from what it touches</summary>
        public float skinWidth = 0.0799999982f;
        /// <summary>A shorter motion doesn't move it</summary>
        public float minMoveDistance = 0.00100000005f;
        /// <summary>Its object's in the world, which its Capsule was sized by where the host sizes it so</summary>
        public global::UnityEngine.Vector3 scale = new global::UnityEngine.Vector3(1f, 1f, 1f);
        /// <summary>The last Move's, in meters a second</summary>
        public global::UnityEngine.Vector3 velocity = new global::UnityEngine.Vector3(0f, 0f, 0f);
        /// <summary>What the last Move touched: 1 on its sides, 2 above, 4 below (Unity's CollisionFlags)</summary>
        public int collisionFlags = 0;
        /// <summary>Off, a move doesn't move it, and nothing meets it or finds it</summary>
        public bool enabled = true;
        /// <summary>Off, bodies pass through it and queries don't find it; its own moves still meet them</summary>
        public bool detectCollisions = true;
        /// <summary>SimpleMove's: how fast it falls, which gravity adds to and the ground it lands on stops</summary>
        public float fallSpeed = 0f;
        /// <summary>The package's own: whether its CollisionFilter is kept aside in `kept`, as nothing meets it (ControllerApart)</summary>
        public bool apart = false;
        public global::PurrNet.Cheetah.Authoring.Box3D.KeptFilter kept = new global::PurrNet.Cheetah.Authoring.Box3D.KeptFilter { category = 0L, mask = 0L, group = 0 };

        public override string PurrName => "Box3D.CharacterController";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.slopeLimit = v.slopeLimit;
            this.stepOffset = v.stepOffset;
            this.skinWidth = v.skinWidth;
            this.minMoveDistance = v.minMoveDistance;
            this.scale = v.scale;
            this.velocity = v.velocity;
            this.collisionFlags = v.collisionFlags;
            this.enabled = v.enabled;
            this.detectCollisions = v.detectCollisions;
            this.fallSpeed = v.fallSpeed;
            this.apart = v.apart;
            this.kept = global::PurrNet.Cheetah.Authoring.Box3D.KeptFilter.From(v.kept, packet, runner, this.kept);
        }

        // Purr's component Box3D.CharacterController, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.CharacterController")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 88)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float slopeLimit;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float stepOffset;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float skinWidth;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public float minMoveDistance;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::UnityEngine.Vector3 scale;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public global::UnityEngine.Vector3 velocity;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public int collisionFlags;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public bool enabled;
            [global::System.Runtime.InteropServices.FieldOffset(45)] public bool detectCollisions;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public float fallSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public bool apart;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public global::PurrNet.Cheetah.Authoring.Box3D.KeptFilter.Value kept;
            [global::System.Runtime.InteropServices.FieldOffset(80)] public long body;
        }
    }
}
