// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.Body: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A rigid body. Its place and speeds are Box3D's after each step, and a system
    /// that writes them moves the body: the next step starts from what they say.
    /// How it's to be (its type, how gravity pulls on it, how it slows and whether
    /// it's a bullet) is what code says, when it's spawned or later: the next step
    /// has it that way.
    ///
    /// Whether it's asleep is Box3D's after each step too: at rest, and stepped no
    /// more until something wakes it. A system that writes `asleep` puts the body
    /// to sleep or wakes it, at the next step, and one spawned with it starts
    /// asleep. Box3D sleeps and wakes bodies an island at a time, the bodies that
    /// touch each other, so a body that's put to sleep takes what it touches with
    /// it, and one that's woken wakes what it fell asleep with. What code puts to
    /// sleep in a tick is asleep as that tick's step starts, whatever else it wrote
    /// into it or into the others that tick.
    ///
    /// Where it is and how it's turned are said to be that, for views: when the
    /// server corrects where this machine had a body, they see it get there over a
    /// few frames, turning the short way. It changes nothing of the match.
    /// <para>Purr's component Box3D.Body, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/Body")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class Body : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public global::PurrNet.Cheetah.Game.Box3D.BodyType type = (global::PurrNet.Cheetah.Game.Box3D.BodyType)2;
        /// <summary>Where it is: in a sharded world, which shard has it</summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public global::UnityEngine.Vector3 position = new global::UnityEngine.Vector3(0f, 0f, 0f);
        [global::UnityEngine.HideInInspector] // Its package's own
        public global::UnityEngine.Quaternion rotation = new global::UnityEngine.Quaternion(0f, 0f, 0f, 1f);
        public global::UnityEngine.Vector3 velocity = new global::UnityEngine.Vector3(0f, 0f, 0f);
        /// <summary>Around each axis, in radians a second</summary>
        public global::UnityEngine.Vector3 angularVelocity = new global::UnityEngine.Vector3(0f, 0f, 0f);
        /// <summary>Given to the body at the next step, once</summary>
        public global::UnityEngine.Vector3 impulse = new global::UnityEngine.Vector3(0f, 0f, 0f);
        /// <summary>The same, around</summary>
        public global::UnityEngine.Vector3 angularImpulse = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public float gravityScale = 1f;
        public float linearDamping = 0f;
        public float angularDamping = 0f;
        /// <summary>
        /// The package's own: where the last step left the body, which is how
        /// what's written since is told, without asking Box3D
        /// </summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public global::UnityEngine.Vector3 stepPosition = new global::UnityEngine.Vector3(0f, 0f, 0f);
        [global::UnityEngine.HideInInspector] // Its package's own
        public global::UnityEngine.Quaternion stepRotation = new global::UnityEngine.Quaternion(0f, 0f, 0f, 1f);
        [global::UnityEngine.HideInInspector] // Its package's own
        public global::UnityEngine.Vector3 stepVelocity = new global::UnityEngine.Vector3(0f, 0f, 0f);
        [global::UnityEngine.HideInInspector] // Its package's own
        public global::UnityEngine.Vector3 stepAngularVelocity = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public bool bullet = false;
        /// <summary>
        /// The package's own: what Box3D has of how the body is to be, which is how
        /// a type, a scale, a damping or a bullet that's written later is told
        /// </summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public bool stepBullet = false;
        /// <summary>At rest, and not stepped until something wakes it: never so for a static body</summary>
        public bool asleep = false;
        /// <summary>
        /// The package's own: whether the last step left it asleep, which is how
        /// an `asleep` that code wrote since is told
        /// </summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public bool stepAsleep = false;
        [global::UnityEngine.HideInInspector] // Its package's own
        public global::PurrNet.Cheetah.Game.Box3D.BodyType stepType = (global::PurrNet.Cheetah.Game.Box3D.BodyType)2;
        [global::UnityEngine.HideInInspector] // Its package's own
        public float stepGravityScale = 1f;
        [global::UnityEngine.HideInInspector] // Its package's own
        public float stepLinearDamping = 0f;
        [global::UnityEngine.HideInInspector] // Its package's own
        public float stepAngularDamping = 0f;
        /// <summary>Opt this body and all its shapes into bounded collider history</summary>
        public bool rewind = false;
        /// <summary>
        /// How heavy it is and where its weight is centered, where code says so (Unity's Rigidbody.mass, centerOfMass
        /// and automaticCenterOfMass): otherwise its shapes' densities and volumes say. Its shapes still spread the
        /// weight, so it turns as they make it turn, as much heavier or lighter as `mass` makes it. Only a dynamic
        /// body has a mass.
        /// </summary>
        public bool automaticCenterOfMass = true;
        /// <summary>The package's own: which of the two below Box3D has (Weigh)</summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public byte weighed = 0;
        /// <summary>In kilograms, whatever its shapes' volumes: 0 is what their densities make it</summary>
        public float mass = 0f;
        /// <summary>From where the body is, in its own frame, where automaticCenterOfMass is false</summary>
        public global::UnityEngine.Vector3 centerOfMass = new global::UnityEngine.Vector3(0f, 0f, 0f);
        /// <summary>The package's own: -1 before its first step, then time still (for projections)</summary>
        public float stepSleepTime = -1f;

        public override string PurrName => "Box3D.Body";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.type = v.type;
            this.position = v.position;
            this.rotation = v.rotation;
            this.velocity = v.velocity;
            this.angularVelocity = v.angularVelocity;
            this.impulse = v.impulse;
            this.angularImpulse = v.angularImpulse;
            this.gravityScale = v.gravityScale;
            this.linearDamping = v.linearDamping;
            this.angularDamping = v.angularDamping;
            this.stepPosition = v.stepPosition;
            this.stepRotation = v.stepRotation;
            this.stepVelocity = v.stepVelocity;
            this.stepAngularVelocity = v.stepAngularVelocity;
            this.bullet = v.bullet;
            this.stepBullet = v.stepBullet;
            this.asleep = v.asleep;
            this.stepAsleep = v.stepAsleep;
            this.stepType = v.stepType;
            this.stepGravityScale = v.stepGravityScale;
            this.stepLinearDamping = v.stepLinearDamping;
            this.stepAngularDamping = v.stepAngularDamping;
            this.rewind = v.rewind;
            this.automaticCenterOfMass = v.automaticCenterOfMass;
            this.weighed = v.weighed;
            this.mass = v.mass;
            this.centerOfMass = v.centerOfMass;
            this.stepSleepTime = v.stepSleepTime;
        }

        // Purr's component Box3D.Body, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Body")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 200)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long id;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::PurrNet.Cheetah.Game.Box3D.BodyType type;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Vector3 position;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public global::UnityEngine.Quaternion rotation;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public global::UnityEngine.Vector3 velocity;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public global::UnityEngine.Vector3 angularVelocity;
            [global::System.Runtime.InteropServices.FieldOffset(64)] public global::UnityEngine.Vector3 impulse;
            [global::System.Runtime.InteropServices.FieldOffset(76)] public global::UnityEngine.Vector3 angularImpulse;
            [global::System.Runtime.InteropServices.FieldOffset(88)] public float gravityScale;
            [global::System.Runtime.InteropServices.FieldOffset(92)] public float linearDamping;
            [global::System.Runtime.InteropServices.FieldOffset(96)] public float angularDamping;
            [global::System.Runtime.InteropServices.FieldOffset(100)] public global::UnityEngine.Vector3 stepPosition;
            [global::System.Runtime.InteropServices.FieldOffset(112)] public global::UnityEngine.Quaternion stepRotation;
            [global::System.Runtime.InteropServices.FieldOffset(128)] public global::UnityEngine.Vector3 stepVelocity;
            [global::System.Runtime.InteropServices.FieldOffset(140)] public global::UnityEngine.Vector3 stepAngularVelocity;
            [global::System.Runtime.InteropServices.FieldOffset(152)] public bool bullet;
            [global::System.Runtime.InteropServices.FieldOffset(153)] public bool stepBullet;
            [global::System.Runtime.InteropServices.FieldOffset(154)] public bool asleep;
            [global::System.Runtime.InteropServices.FieldOffset(155)] public bool stepAsleep;
            [global::System.Runtime.InteropServices.FieldOffset(156)] public global::PurrNet.Cheetah.Game.Box3D.BodyType stepType;
            [global::System.Runtime.InteropServices.FieldOffset(160)] public float stepGravityScale;
            [global::System.Runtime.InteropServices.FieldOffset(164)] public float stepLinearDamping;
            [global::System.Runtime.InteropServices.FieldOffset(168)] public float stepAngularDamping;
            [global::System.Runtime.InteropServices.FieldOffset(172)] public bool rewind;
            [global::System.Runtime.InteropServices.FieldOffset(173)] public bool settingsApplied;
            [global::System.Runtime.InteropServices.FieldOffset(174)] public bool automaticCenterOfMass;
            [global::System.Runtime.InteropServices.FieldOffset(175)] public byte weighed;
            [global::System.Runtime.InteropServices.FieldOffset(176)] public float mass;
            [global::System.Runtime.InteropServices.FieldOffset(180)] public global::UnityEngine.Vector3 centerOfMass;
            [global::System.Runtime.InteropServices.FieldOffset(192)] public float stepSleepTime;
        }
    }
}
