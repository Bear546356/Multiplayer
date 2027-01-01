// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.Car: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// On a car's body, whose wheels are Parts of it: code says what the pedals and the steering wheel do, and before every
    /// step each wheel is given its motor, its brake and its angle, worked out of the car's mass and its wheels' radius
    /// (DriveCars). The wheels ahead of the middle of the car's are its front ones, which steer; the handbrake holds the
    /// others. What a car's wheels were given by anything else is overwritten.
    ///
    ///     Entity car = Spawn(Body { mass = 1500 }, Box { size = float3(1.6, 0.4, 3.6) }, Car { topSpeed = 50 });
    ///     ...
    ///     car.throttle = gas; car.steer = turn;
    /// <para>Purr's component Box3D.Car, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box3D/Car")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class Car : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        /// <summary>What the driver does, until code says something else</summary>
        public float throttle = 0f;
        /// <summary>1 all the way to the right, -1 to the left</summary>
        public float steer = 0f;
        /// <summary>0 to 1</summary>
        public float brake = 0f;
        public bool handbrake = false;
        /// <summary>How the car is</summary>
        public global::PurrNet.Cheetah.Game.Box3D.CarDrive drive = (global::PurrNet.Cheetah.Game.Box3D.CarDrive)0;
        /// <summary>Meters a second</summary>
        public float topSpeed = 40f;
        public float reverseSpeed = 10f;
        /// <summary>Meters a second, each second, while its tires hold. Less and less near its top speed</summary>
        public float acceleration = 6f;
        /// <summary>The same, of the brakes at 1</summary>
        public float brakeForce = 9f;
        /// <summary>Degrees, standing still</summary>
        public float steerAngle = 35f;
        /// <summary>...and at its top speed: in between, by how fast it goes</summary>
        public float steerAngleAtTopSpeed = 8f;
        /// <summary>Degrees a second its wheels are turned by</summary>
        public float steerSpeed = 120f;
        /// <summary>How much stiffer than its springs it is against leaning: 0 for its springs alone</summary>
        public float antiRoll = 0.5f;
        /// <summary>How much heavier it's pressed on the road at its top speed: 0.3 is by three tenths of its weight</summary>
        public float downforce = 0.300000012f;
        /// <summary>As the last step left it</summary>
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public float speed;
        /// <summary>Degrees its front wheels are turned by</summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public float steered = 0f;
        /// <summary>An engine's own bake says these</summary>
        public float meter = 1f;
        /// <summary>Its right is the other way about its up: +x is a car's left that faces +z (Three.js)</summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public bool rightHanded = false;

        public override string PurrName => "Box3D.Car";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.throttle = v.throttle;
            this.steer = v.steer;
            this.brake = v.brake;
            this.handbrake = v.handbrake;
            this.drive = v.drive;
            this.topSpeed = v.topSpeed;
            this.reverseSpeed = v.reverseSpeed;
            this.acceleration = v.acceleration;
            this.brakeForce = v.brakeForce;
            this.steerAngle = v.steerAngle;
            this.steerAngleAtTopSpeed = v.steerAngleAtTopSpeed;
            this.steerSpeed = v.steerSpeed;
            this.antiRoll = v.antiRoll;
            this.downforce = v.downforce;
            this.speed = v.speed;
            this.steered = v.steered;
            this.meter = v.meter;
            this.rightHanded = v.rightHanded;
        }

        // Purr's component Box3D.Car, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Car")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 72)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float throttle;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float steer;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float brake;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public bool handbrake;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Game.Box3D.CarDrive drive;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public float topSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float reverseSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public float acceleration;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public float brakeForce;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public float steerAngle;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public float steerAngleAtTopSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public float steerSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public float antiRoll;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public float downforce;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public float speed;
            [global::System.Runtime.InteropServices.FieldOffset(60)] public float steered;
            [global::System.Runtime.InteropServices.FieldOffset(64)] public float meter;
            [global::System.Runtime.InteropServices.FieldOffset(68)] public bool rightHanded;
        }
    }
}
