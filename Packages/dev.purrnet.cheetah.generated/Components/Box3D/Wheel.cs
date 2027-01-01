// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.Wheel: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A wheel, as Unity's WheelCollider is one: a ray down from a body, a spring that holds up the wheel's share of it,
    /// and a tire that a motor turns, a brake stops and the ground drags. It's on its body's own entity, or on a Part of it,
    /// one wheel an entity; a car is a body and four parts. Every tick each wheel finds the ground under it and gives its
    /// body what its spring and its tire do (wheels.inc, which is Unity's model): it has no shape, so nothing touches it and
    /// no query finds it. Its settings and what drives it are code's to write at any time. What the last step left it as is
    /// below them, and `Physics.GroundOf` and `WheelPose` read that.
    ///
    /// What's moved from outside a wheel's ground wakes it as another body would: a body at rest on its wheels sleeps, and
    /// is woken by a motor that's on, by anything written into a wheel, and by ground that moves, changes or goes.
    /// <para>Purr's component Box3D.Wheel, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/Wheel")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class Wheel : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        /// <summary>The top of its travel, from where its body is, in the body's own frame</summary>
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public global::UnityEngine.Vector3 center = new global::UnityEngine.Vector3(0f, 0f, 0f);
        /// <summary>Its frame in its body's: its suspension is along its y, and it rolls along its z</summary>
        public global::UnityEngine.Quaternion rotation = new global::UnityEngine.Quaternion(0f, 0f, 0f, 1f);
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public float radius = 0.5f;
        /// <summary>Only what it takes to spin it: the body weighs what the body weighs</summary>
        public float mass = 20f;
        /// <summary>How its spin dies down by itself</summary>
        public float dampingRate = 0.25f;
        /// <summary>How far it goes, from the top of its travel to hanging</summary>
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public float suspensionDistance = 0.300000012f;
        /// <summary>How far above the bottom of the wheel, at rest, what it gives its body is given</summary>
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public float forceAppPointDistance = 0f;
        /// <summary>Newtons a meter</summary>
        public float spring = 35000f;
        public float damper = 4500f;
        /// <summary>Where it rests in its travel: 0 hanging, 1 at the top</summary>
        public float targetPosition = 0.5f;
        public global::PurrNet.Cheetah.Authoring.Box3D.WheelFriction forwardFriction = new global::PurrNet.Cheetah.Authoring.Box3D.WheelFriction { extremumSlip = 0.400000006f, extremumValue = 1f, asymptoteSlip = 0.800000012f, asymptoteValue = 0.5f, stiffness = 1f };
        public global::PurrNet.Cheetah.Authoring.Box3D.WheelFriction sidewaysFriction = new global::PurrNet.Cheetah.Authoring.Box3D.WheelFriction { extremumSlip = 0.200000003f, extremumValue = 1f, asymptoteSlip = 0.5f, asymptoteValue = 0.75f, stiffness = 1f };
        /// <summary>How much of its body it holds up, where code says: below 0, its share of the weight</summary>
        public float ownSprungMass = -1f;
        /// <summary>
        /// The step's wheels are taken in smaller steps: this many while the body goes slower than `substepSpeed` along
        /// itself, and this many above it. All of a body's wheels have the same (ConfigureWheels)
        /// </summary>
        public float substepSpeed = 5f;
        public int substepsBelow = 5;
        public int substepsAbove = 1;
        /// <summary>Newton meters, forward where it's above 0</summary>
        public float motorTorque = 0f;
        /// <summary>Newton meters, against the way it turns</summary>
        public float brakeTorque = 0f;
        /// <summary>Degrees about its y</summary>
        public float steerAngle = 0f;
        /// <summary>What its ray meets, as a QueryFilter says it</summary>
        public long category = -1L;
        public long mask = -1L;
        /// <summary>Off, it finds no ground and holds nothing up</summary>
        public bool enabled = true;
        /// <summary>It falls away from its body no faster than its spring and its weight take it</summary>
        public bool expansionLimited = false;
        /// <summary>
        /// The package's own: what code asked of all its body's wheels (1, 2 and 4: ConfigureWheels, ShareWeight), which of
        /// `category` (8) and `mask` (16) is the wheel's own, where it's FiltersAsBody, and what a Car says of it (32 and 64: DriveCars)
        /// </summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public byte asks = 0;
        /// <summary>...and whether its entity is (Off), which its wheel is then too</summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public bool off = false;
        /// <summary>
        /// A Firm wheel is Bullet's raycast vehicle's, which Godot's VehicleWheel3D is, and not Unity's. Its spring starts from
        /// nothing where it hangs, so how far it sinks is what the body weighs. Its tire doesn't slip to grip: a motor pushes
        /// the body itself, a brake stops the body and not the wheel, and it's held sideways, up to what its friction is worth
        /// (extremumValue * stiffness, each way). Its forceAppPointDistance is how much of the way from the ground up to its
        /// body's position it's held sideways at: 1 is level with that, where a turn doesn't lean the body. Of its slips it
        /// says how much of what was asked of its friction it didn't give. packages/vehicles has a car of them
        /// </summary>
        public global::PurrNet.Cheetah.Game.Box3D.WheelTire tire = (global::PurrNet.Cheetah.Game.Box3D.WheelTire)0;
        /// <summary>Its damper while it falls away from its body</summary>
        public float rebound = 4500f;
        /// <summary>The most its spring and damper push with: 0 for any</summary>
        public float mostForce = 0f;
        /// <summary>How much of its body's momentum it's held sideways by in a step, from 0 to 1: less is softer</summary>
        public float sidewaysGrip = 0.400000006f;
        /// <summary>As the last step left it</summary>
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public global::PurrNet.Cheetah.Authoring.Box3D.WheelTurn turned;
        /// <summary>The package's own, as are `rolled` and `holds`</summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public int settled = 0;
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public bool grounded;
        /// <summary>It has a compression to go on from</summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public bool rolled = false;
        [global::UnityEngine.HideInInspector] // Its package's own
        public byte holds = 0;
        /// <summary>How fast it turns, in radians a second, and code's to write</summary>
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public float spin;
        /// <summary>How far above where it rests it is, in meters: below 0 where it hangs lower</summary>
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public float compression;
        /// <summary>How much of its body it holds up</summary>
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public float sprungMass;
        /// <summary>The package's own: how long its tire has stood still each way, and what's held against</summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public float forwardStill = 0f;
        [global::UnityEngine.HideInInspector] // Its package's own
        public float sidewaysStill = 0f;
        [global::UnityEngine.HideInInspector] // Its package's own
        public float forwardHold = 0f;
        [global::UnityEngine.HideInInspector] // Its package's own
        public float sidewaysHold = 0f;
        /// <summary>Where on the ground, and the ground's normal there</summary>
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public global::UnityEngine.Vector3 point;
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public global::UnityEngine.Vector3 normal;
        /// <summary>The way it rolls along the ground</summary>
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public global::UnityEngine.Vector3 forward;
        /// <summary>How hard it presses on the ground, over the step</summary>
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public float force;
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public float forwardSlip;
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public float sidewaysSlip;
        /// <summary>The entity of what it stands on, or the part of it its shape is on</summary>
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public global::UnityEngine.GameObject ground;

        public override string PurrName => "Box3D.Wheel";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.center = v.center;
            this.center = global::PurrNet.Cheetah.Unity.PurrParts.Placed(this.center, this, global::PurrNet.Cheetah.Unity.PurrScale.By.Scale);
            this.rotation = v.rotation;
            this.radius = v.radius;
            this.radius = global::PurrNet.Cheetah.Unity.PurrScale.Unscale(this.radius, transform, global::PurrNet.Cheetah.Unity.PurrScale.By.ScaleY);
            this.mass = v.mass;
            this.dampingRate = v.dampingRate;
            this.suspensionDistance = v.suspensionDistance;
            this.suspensionDistance = global::PurrNet.Cheetah.Unity.PurrScale.Unscale(this.suspensionDistance, transform, global::PurrNet.Cheetah.Unity.PurrScale.By.ScaleY);
            this.forceAppPointDistance = v.forceAppPointDistance;
            this.forceAppPointDistance = global::PurrNet.Cheetah.Unity.PurrScale.Unscale(this.forceAppPointDistance, transform, global::PurrNet.Cheetah.Unity.PurrScale.By.ScaleY);
            this.spring = v.spring;
            this.damper = v.damper;
            this.targetPosition = v.targetPosition;
            this.forwardFriction = global::PurrNet.Cheetah.Authoring.Box3D.WheelFriction.From(v.forwardFriction, packet, runner, this.forwardFriction);
            this.sidewaysFriction = global::PurrNet.Cheetah.Authoring.Box3D.WheelFriction.From(v.sidewaysFriction, packet, runner, this.sidewaysFriction);
            this.ownSprungMass = v.ownSprungMass;
            this.substepSpeed = v.substepSpeed;
            this.substepsBelow = v.substepsBelow;
            this.substepsAbove = v.substepsAbove;
            this.motorTorque = v.motorTorque;
            this.brakeTorque = v.brakeTorque;
            this.steerAngle = v.steerAngle;
            this.category = v.category;
            this.mask = v.mask;
            this.enabled = v.enabled;
            this.expansionLimited = v.expansionLimited;
            this.asks = v.asks;
            this.off = v.off;
            this.tire = v.tire;
            this.rebound = v.rebound;
            this.mostForce = v.mostForce;
            this.sidewaysGrip = v.sidewaysGrip;
            this.turned = global::PurrNet.Cheetah.Authoring.Box3D.WheelTurn.From(v.turned, packet, runner, this.turned);
            this.settled = v.settled;
            this.grounded = v.grounded;
            this.rolled = v.rolled;
            this.holds = v.holds;
            this.spin = v.spin;
            this.compression = v.compression;
            this.sprungMass = v.sprungMass;
            this.forwardStill = v.forwardStill;
            this.sidewaysStill = v.sidewaysStill;
            this.forwardHold = v.forwardHold;
            this.sidewaysHold = v.sidewaysHold;
            this.point = v.point;
            this.normal = v.normal;
            this.forward = v.forward;
            this.force = v.force;
            this.forwardSlip = v.forwardSlip;
            this.sidewaysSlip = v.sidewaysSlip;
            this.ground = runner.GameObjectOf(v.ground);
        }

        // Purr's component Box3D.Wheel, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Wheel")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 288)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 center;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Quaternion rotation;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public float radius;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public float mass;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public float dampingRate;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public float suspensionDistance;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public float forceAppPointDistance;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public float spring;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public float damper;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public float targetPosition;
            [global::System.Runtime.InteropServices.FieldOffset(60)] public global::PurrNet.Cheetah.Authoring.Box3D.WheelFriction.Value forwardFriction;
            [global::System.Runtime.InteropServices.FieldOffset(80)] public global::PurrNet.Cheetah.Authoring.Box3D.WheelFriction.Value sidewaysFriction;
            [global::System.Runtime.InteropServices.FieldOffset(100)] public float ownSprungMass;
            [global::System.Runtime.InteropServices.FieldOffset(104)] public float substepSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(108)] public int substepsBelow;
            [global::System.Runtime.InteropServices.FieldOffset(112)] public int substepsAbove;
            [global::System.Runtime.InteropServices.FieldOffset(116)] public float motorTorque;
            [global::System.Runtime.InteropServices.FieldOffset(120)] public float brakeTorque;
            [global::System.Runtime.InteropServices.FieldOffset(124)] public float steerAngle;
            [global::System.Runtime.InteropServices.FieldOffset(128)] public long category;
            [global::System.Runtime.InteropServices.FieldOffset(136)] public long mask;
            [global::System.Runtime.InteropServices.FieldOffset(144)] public bool enabled;
            [global::System.Runtime.InteropServices.FieldOffset(145)] public bool expansionLimited;
            [global::System.Runtime.InteropServices.FieldOffset(146)] public byte asks;
            [global::System.Runtime.InteropServices.FieldOffset(147)] public bool off;
            [global::System.Runtime.InteropServices.FieldOffset(148)] public global::PurrNet.Cheetah.Game.Box3D.WheelTire tire;
            [global::System.Runtime.InteropServices.FieldOffset(152)] public float rebound;
            [global::System.Runtime.InteropServices.FieldOffset(156)] public float mostForce;
            [global::System.Runtime.InteropServices.FieldOffset(160)] public float sidewaysGrip;
            [global::System.Runtime.InteropServices.FieldOffset(164)] public global::PurrNet.Cheetah.Authoring.Box3D.WheelTurn.Value turned;
            [global::System.Runtime.InteropServices.FieldOffset(172)] public int settled;
            [global::System.Runtime.InteropServices.FieldOffset(176)] public long groundBody;
            [global::System.Runtime.InteropServices.FieldOffset(184)] public long groundShape;
            [global::System.Runtime.InteropServices.FieldOffset(192)] public bool grounded;
            [global::System.Runtime.InteropServices.FieldOffset(193)] public bool rolled;
            [global::System.Runtime.InteropServices.FieldOffset(194)] public byte holds;
            [global::System.Runtime.InteropServices.FieldOffset(196)] public float spin;
            [global::System.Runtime.InteropServices.FieldOffset(200)] public float compression;
            [global::System.Runtime.InteropServices.FieldOffset(204)] public float sprungMass;
            [global::System.Runtime.InteropServices.FieldOffset(208)] public float forwardStill;
            [global::System.Runtime.InteropServices.FieldOffset(212)] public float sidewaysStill;
            [global::System.Runtime.InteropServices.FieldOffset(216)] public float forwardHold;
            [global::System.Runtime.InteropServices.FieldOffset(220)] public float sidewaysHold;
            [global::System.Runtime.InteropServices.FieldOffset(224)] public global::UnityEngine.Vector3 point;
            [global::System.Runtime.InteropServices.FieldOffset(236)] public global::UnityEngine.Vector3 normal;
            [global::System.Runtime.InteropServices.FieldOffset(248)] public global::UnityEngine.Vector3 forward;
            [global::System.Runtime.InteropServices.FieldOffset(260)] public float force;
            [global::System.Runtime.InteropServices.FieldOffset(264)] public float forwardSlip;
            [global::System.Runtime.InteropServices.FieldOffset(268)] public float sidewaysSlip;
            [global::System.Runtime.InteropServices.FieldOffset(272)] public global::PurrNet.Cheetah.Unity.PurrEntityId ground;
        }
    }
}
