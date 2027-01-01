// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// A point where an entity's body touches another's, as the last step left it
    /// (Physics.Touching): the other, which shape of each touches as Touched names
    /// them (the entity itself for a shape of its own, or its part), where in the
    /// world, the way this entity is pushed there (from the other towards it), how
    /// far apart the two surfaces are (negative where they overlap), and how hard
    /// the step pushed the two apart there, over all its substeps, in newton
    /// seconds.
    /// <para>Purr's struct Box3D.TouchPoint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct TouchPoint
    {
        public global::PurrNet.Cheetah.Entity other;
        public global::PurrNet.Cheetah.Entity part;
        public global::PurrNet.Cheetah.Entity otherPart;
        public global::Unity.Mathematics.float3 point;
        public global::Unity.Mathematics.float3 normal;
        public float separation;
        public float impulse;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// What a ray or a shape that's cast met first: the body's entity, the part
    /// its shape is on (the entity itself, for a shape of its own), where, the
    /// shape's surface there, and how far along the way from 0 to 1.
    /// <para>Purr's struct Box3D.QueryFilter, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct QueryFilter
    {
        /// <summary>-1, every category, asks nothing of a shape's own mask</summary>
        public long category;
        public long mask;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's struct Box3D.RayHit, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct RayHit
    {
        public global::PurrNet.Cheetah.Entity entity;
        public global::PurrNet.Cheetah.Entity part;
        public global::Unity.Mathematics.float3 point;
        public global::Unity.Mathematics.float3 normal;
        public float fraction;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's struct Box3D.ShapeRecord, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct ShapeRecord
    {
        public global::PurrNet.Cheetah.Entity owner;
        public long body;
        public long shape;
        public global::System.Collections.Generic.List<byte> source;
        public int kind;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's struct Box3D.ShapeSlots, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct ShapeSlots
    {
        public int box;
        public int sphere;
        public int capsule;
        public int mesh;
        public int hull;
        public int heightField;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's struct Box3D.ShapeChange, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct ShapeChange
    {
        public global::PurrNet.Cheetah.Entity owner;
        public long body;
        public long before;
        public long after;
        public int kind;
        public bool sensor;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// The package's own: what its systems and its questions pass to C and back
    /// <para>Purr's struct Box3D.Contact, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Contact
    {
        public long a;
        public long b;
        public long shapeA;
        public long shapeB;
        public bool began;
        public bool sensor;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// A point where a body touches another, as C gives it (b3t_contacts)
    /// <para>Purr's struct Box3D.Contacted, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Contacted
    {
        public long other;
        public long shape;
        public long otherShape;
        public global::Unity.Mathematics.float3 point;
        public global::Unity.Mathematics.float3 normal;
        public float separation;
        public float impulse;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's struct Box3D.Strike, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Strike
    {
        public long a;
        public long b;
        public global::Unity.Mathematics.float3 point;
        public global::Unity.Mathematics.float3 normal;
        public float speed;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's struct Box3D.Found, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Found
    {
        public long body;
        public long shape;
        public global::Unity.Mathematics.float3 point;
        public global::Unity.Mathematics.float3 normal;
        public float fraction;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// A box along the world's axes, from its lowest corner to its highest
    /// <para>Purr's struct Box3D.Extent, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Extent
    {
        public global::Unity.Mathematics.float3 low;
        public global::Unity.Mathematics.float3 high;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// An entity's sensors: Box3D's handle to each of its shapes that is one
    /// <para>Purr's struct Box3D.Sensors, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Sensors
    {
        public long box;
        public long sphere;
        public long capsule;
        public long hull;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// A copy of another shard's body near this one's border, and when it was last seen
    /// <para>Purr's struct Box3D.Copy, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Copy
    {
        public long body;
        public int tick;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// ...and a part whose shapes are on a copy, and when it was last seen
    /// <para>Purr's struct Box3D.CopyPart, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct CopyPart
    {
        public global::PurrNet.Cheetah.Entity of;
        public long body;
        public int tick;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// The box a body's shapes cover, by Box's handle
    /// <para>Purr's struct Box3D.Span, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Span
    {
        public global::Unity.Mathematics.float3 lo;
        public global::Unity.Mathematics.float3 hi;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// Immutable geometry records: local shape points and the body's pose.
    /// <para>Purr's struct Box3D.Collider, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Collider
    {
        public long body;
        public long shape;
        public global::PurrNet.Cheetah.Entity entity;
        public global::PurrNet.Cheetah.Entity part;
        public int snaps;
        public global::Unity.Mathematics.float3 position;
        public global::Unity.Mathematics.quaternion rotation;
        [global::PurrNet.Cheetah.Length(8)] public global::Unity.Mathematics.float3[] points;
        public int count;
        public float radius;
        public bool sensor;
        /// <summary>One-based index in the accompanying hull geometry list; -1 for a mesh or a terrain, which Box3D's world answers for</summary>
        public int geometry;
        public long category;
        public long mask;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's struct Box3D.HullGeometry, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct HullGeometry
    {
        [global::PurrNet.Cheetah.Length(128)] public global::Unity.Mathematics.float3[] points;
        [global::PurrNet.Cheetah.Length(128)] public global::Unity.Mathematics.float4[] planes;
        public int count;
        public int faces;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's struct Box3D.HistoryFrame, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct HistoryFrame
    {
        public int tick;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box3D.Collider> colliders;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box3D.HullGeometry> hulls;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's struct Box3D.SceneBounds, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct SceneBounds
    {
        public global::Unity.Mathematics.float3 min;
        public global::Unity.Mathematics.float3 max;
        public bool valid;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's struct Box3D.SceneNode, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct SceneNode
    {
        public global::Unity.Mathematics.float3 min;
        public global::Unity.Mathematics.float3 max;
        public int collider;
        public int next;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// A read-only query scene, for the tick that prepared it. Preparing it never moves live bodies. All of it is its own
    /// but the triangles of meshes and terrains, which it asks Box3D's world for: kept longer, it still answers, and a mesh
    /// that's gone from the world since isn't met.
    /// <para>Purr's struct Box3D.Query, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Query
    {
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box3D.Collider> colliders;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box3D.SceneNode> nodes;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box3D.HullGeometry> hulls;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// Temporary query results retain the collider key while sorting. Adjacent
    /// candidates of a mesh share that key, so only its nearest triangle is kept.
    /// <para>Purr's struct Box3D.SceneHit, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct SceneHit
    {
        /// <summary>
        /// Temporary query results retain the collider key while sorting. Adjacent
        /// candidates of a mesh share that key, so only its nearest triangle is kept.
        /// </summary>
        public long shape;
        /// <summary>
        /// Temporary query results retain the collider key while sorting. Adjacent
        /// candidates of a mesh share that key, so only its nearest triangle is kept.
        /// </summary>
        public global::PurrNet.Cheetah.Game.Box3D.RayHit hit;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's struct Box3D.SceneLeaf, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct SceneLeaf
    {
        public global::PurrNet.Cheetah.Game.Box3D.SceneBounds bounds;
        public int collider;
        public float key;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's struct Box3D.SceneBranch, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct SceneBranch
    {
        public int first;
        public int count;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// What the step measured of a joint (b3t_read_measure)
    /// <para>Purr's struct Box3D.JointMeasure, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct JointMeasure
    {
        /// <summary>What the step measured of a joint (b3t_read_measure)</summary>
        public global::Unity.Mathematics.float3 force;
        /// <summary>What the step measured of a joint (b3t_read_measure)</summary>
        public global::Unity.Mathematics.float3 torque;
        /// <summary>What the step measured of a joint (b3t_read_measure)</summary>
        public bool solved;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// A CollisionFilter kept aside (ControllerApart)
    /// <para>Purr's struct Box3D.KeptFilter, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct KeptFilter
    {
        public long category;
        public long mask;
        public int group;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// What a character's move did: where it ends, and what it touched (mover.inc)
    /// <para>Purr's struct Box3D.Moved, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Moved
    {
        public global::Unity.Mathematics.float3 position;
        public int flags;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// How a wheel's tire grips, along the way it rolls or across it, by how far it slips: more and more up to
    /// `extremumSlip`, where each newton it's pressed by is worth `extremumValue`, then less, down to `asymptoteValue` from
    /// `asymptoteSlip` on. All of it times `stiffness`. Unity's WheelFrictionCurve.
    /// <para>Purr's struct Box3D.WheelFriction, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct WheelFriction
    {
        public float extremumSlip;
        public float extremumValue;
        public float asymptoteSlip;
        public float asymptoteValue;
        public float stiffness;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// How far a wheel is turned, in radians, and how much of that is the last step's
    /// <para>Purr's struct Box3D.WheelTurn, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct WheelTurn
    {
        /// <summary>Less than half a turn either way</summary>
        public float angle;
        public float by;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// What a wheel stands on (Physics.GroundOf): Unity's WheelHit
    /// <para>Purr's struct Box3D.WheelGround, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct WheelGround
    {
        /// <summary>The body, and the part its shape is on: the entity itself, for a shape of its own</summary>
        public global::PurrNet.Cheetah.Entity entity;
        public global::PurrNet.Cheetah.Entity part;
        public global::Unity.Mathematics.float3 point;
        public global::Unity.Mathematics.float3 normal;
        /// <summary>The way the wheel rolls, and the way across it, along the ground</summary>
        public global::Unity.Mathematics.float3 forward;
        public global::Unity.Mathematics.float3 sideways;
        public float force;
        public float forwardSlip;
        public float sidewaysSlip;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// What a car does in a step, worked out of its pedals: every wheel's share is for who asked to work out
    /// <para>Purr's struct Box3D.CarStep, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct CarStep
    {
        /// <summary>Newtons its driven wheels push it with together: forward where it's above 0</summary>
        public float push;
        /// <summary>Newtons its brakes hold it with, all its wheels together</summary>
        public float stop;
        /// <summary>Degrees its front wheels are turned by</summary>
        public float angle;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// What its wheels are, gathered before it's worked out
    /// <para>Purr's struct Box3D.CarWheels, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct CarWheels
    {
        public global::PurrNet.Cheetah.Game.Box3D.CarDrive drive;
        public bool handbrake;
        public int count;
        /// <summary>How many share the car's push</summary>
        public int pushing;
        /// <summary>The farthest ahead of the body one is, and the farthest back</summary>
        public float ahead;
        public float behind;
        /// <summary>The way they roll, in the body's frame</summary>
        public global::Unity.Mathematics.float3 forward;
        /// <summary>...and the way their suspension presses</summary>
        public global::Unity.Mathematics.float3 down;
        /// <summary>How much the springs' lean turns it back about that way, in newton meters</summary>
        public float leaning;
        public bool grounded;
        public bool moving;
        public global::PurrNet.Cheetah.Game.Box3D.CarStep step;
        /// <summary>Newtons the handbrake holds each of its wheels with: more than its tire can</summary>
        public float locked;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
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
    public partial struct Body : global::PurrNet.Cheetah.IComponent
    {
        /// <summary>Box3D's own handle: 0 until the body's first step, and on a shard it came to</summary>
        public long id;
        public global::PurrNet.Cheetah.Game.Box3D.BodyType type;
        /// <summary>Where it is: in a sharded world, which shard has it</summary>
        public global::Unity.Mathematics.float3 position;
        [global::PurrNet.Cheetah.Default(0f, 0f, 0f, 1f)] public global::Unity.Mathematics.quaternion rotation;
        public global::Unity.Mathematics.float3 velocity;
        /// <summary>Around each axis, in radians a second</summary>
        public global::Unity.Mathematics.float3 angularVelocity;
        /// <summary>Given to the body at the next step, once</summary>
        public global::Unity.Mathematics.float3 impulse;
        /// <summary>The same, around</summary>
        public global::Unity.Mathematics.float3 angularImpulse;
        [global::PurrNet.Cheetah.Default(1f)] public float gravityScale;
        public float linearDamping;
        public float angularDamping;
        /// <summary>
        /// The package's own: where the last step left the body, which is how
        /// what's written since is told, without asking Box3D
        /// </summary>
        public global::Unity.Mathematics.float3 stepPosition;
        [global::PurrNet.Cheetah.Default(0f, 0f, 0f, 1f)] public global::Unity.Mathematics.quaternion stepRotation;
        public global::Unity.Mathematics.float3 stepVelocity;
        public global::Unity.Mathematics.float3 stepAngularVelocity;
        public bool bullet;
        /// <summary>
        /// The package's own: what Box3D has of how the body is to be, which is how
        /// a type, a scale, a damping or a bullet that's written later is told
        /// </summary>
        public bool stepBullet;
        /// <summary>At rest, and not stepped until something wakes it: never so for a static body</summary>
        public bool asleep;
        /// <summary>
        /// The package's own: whether the last step left it asleep, which is how
        /// an `asleep` that code wrote since is told
        /// </summary>
        public bool stepAsleep;
        public global::PurrNet.Cheetah.Game.Box3D.BodyType stepType;
        [global::PurrNet.Cheetah.Default(1f)] public float stepGravityScale;
        public float stepLinearDamping;
        public float stepAngularDamping;
        /// <summary>Opt this body and all its shapes into bounded collider history</summary>
        public bool rewind;
        /// <summary>The package's own: restore defaults if BodySettings is removed</summary>
        public bool settingsApplied;
        /// <summary>
        /// How heavy it is and where its weight is centered, where code says so (Unity's Rigidbody.mass, centerOfMass
        /// and automaticCenterOfMass): otherwise its shapes' densities and volumes say. Its shapes still spread the
        /// weight, so it turns as they make it turn, as much heavier or lighter as `mass` makes it. Only a dynamic
        /// body has a mass.
        /// </summary>
        [global::PurrNet.Cheetah.Default(true)] public bool automaticCenterOfMass;
        /// <summary>The package's own: which of the two below Box3D has (Weigh)</summary>
        public byte weighed;
        /// <summary>In kilograms, whatever its shapes' volumes: 0 is what their densities make it</summary>
        public float mass;
        /// <summary>From where the body is, in its own frame, where automaticCenterOfMass is false</summary>
        public global::Unity.Mathematics.float3 centerOfMass;
        /// <summary>The package's own: -1 before its first step, then time still (for projections)</summary>
        [global::PurrNet.Cheetah.Default(-1f)] public float stepSleepTime;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// A box on the entity's body, `size` wide, high and deep around `offset`, and
    /// turned by `rotation` around it.
    /// <para>Purr's component Box3D.Box, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Box : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(1f, 1f, 1f)] public global::Unity.Mathematics.float3 size;
        public global::Unity.Mathematics.float3 offset;
        [global::PurrNet.Cheetah.Default(0f, 0f, 0f, 1f)] public global::Unity.Mathematics.quaternion rotation;
        /// <summary>Water's, in kilograms a cubic meter</summary>
        [global::PurrNet.Cheetah.Default(1000f)] public float density;
        [global::PurrNet.Cheetah.Default(0.600000024f)] public float friction;
        public float bounce;
        /// <summary>Bodies pass through it, and it sends Touched and Parted for the ones in it</summary>
        public bool sensor;
        /// <summary>Nothing meets it, no query finds it and it's no part of what its body weighs, until it's false again</summary>
        public bool off;
        /// <summary>The package's own attachment record</summary>
        public int cache;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// A sphere on the entity's body.
    /// <para>Purr's component Box3D.Sphere, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Sphere : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(0.5f)] public float radius;
        public global::Unity.Mathematics.float3 offset;
        [global::PurrNet.Cheetah.Default(1000f)] public float density;
        [global::PurrNet.Cheetah.Default(0.600000024f)] public float friction;
        public float bounce;
        public bool sensor;
        public bool off;
        /// <summary>The package's own attachment record</summary>
        public int cache;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// A capsule on the entity's body, standing along its y: `height` from end to
    /// end, round ends included, around `offset`, and turned by `rotation` around it
    /// (a quarter turn about z lays it along x, as Unity's Direction X does).
    /// <para>Purr's component Box3D.Capsule, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Capsule : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(0.5f)] public float radius;
        [global::PurrNet.Cheetah.Default(2f)] public float height;
        public global::Unity.Mathematics.float3 offset;
        [global::PurrNet.Cheetah.Default(0f, 0f, 0f, 1f)] public global::Unity.Mathematics.quaternion rotation;
        [global::PurrNet.Cheetah.Default(1000f)] public float density;
        [global::PurrNet.Cheetah.Default(0.600000024f)] public float friction;
        public float bounce;
        public bool sensor;
        public bool off;
        /// <summary>The package's own attachment record</summary>
        public int cache;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// Optional controls beyond Body's pose, speeds and impulses. Forces are world
    /// space, applied at the center of mass for one tick, and then cleared.
    /// <para>Purr's component Box3D.BodySettings, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct BodySettings : global::PurrNet.Cheetah.IComponent
    {
        public global::Unity.Mathematics.float3 force;
        public global::Unity.Mathematics.float3 torque;
        [global::PurrNet.Cheetah.Default(0.0500000007f)] public float sleepSpeed;
        [global::PurrNet.Cheetah.Default(0.5f)] public float safetyFactor;
        [global::PurrNet.Cheetah.Default(true)] public bool enabled;
        [global::PurrNet.Cheetah.Default(true)] public bool sleeping;
        public bool lockPositionX;
        public bool lockPositionY;
        public bool lockPositionZ;
        public bool lockRotationX;
        public bool lockRotationY;
        public bool lockRotationZ;
        public bool fastRotation;
        [global::PurrNet.Cheetah.Default(true)] public bool contactRecycling;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// An entity that is off (Unity's object turned off, `SetActive(false)`): its body is out of the world while it has
    /// this, as BodySettings.enabled false has it, and apart from that: out while either says so. Nothing meets it, no
    /// query finds it, nothing moves it, a Target sends it nowhere, and what it touched stops touching it. When it's in
    /// again it's where its component says, awake, with the speeds its component has (which Unity's 3D physics keeps
    /// through an object being off, a speed set while it was off among them), and what it touches starts touching it.
    /// On a Part, its own shapes are out of its body, which goes on without them (TakePartsOff).
    /// An entity that's never off pays nothing for it.
    /// <para>Purr's component Box3D.Off, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Off : global::PurrNet.Cheetah.IComponent
    {
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// Shared by the shapes on this entity, including a Part's shapes. Categories
    /// and masks are bit sets. Equal nonzero groups override the masks: positive
    /// groups collide and negative groups do not. Sensors never see other sensors.
    /// <para>Purr's component Box3D.CollisionFilter, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct CollisionFilter : global::PurrNet.Cheetah.IComponent
    {
        public long category;
        public long mask;
        public int group;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// On a Part whose CollisionFilter is its body's (a host where the body has the layers, as Godot's, whose shapes have
    /// none): the step has it say what the body's entity's says. A part without this has a filter of its own. On a wheel's
    /// Part, the wheel's `category` and `mask` do, but for the ones code gave the wheel itself (SetWheelCategory, SetWheelMask).
    /// <para>Purr's component Box3D.FiltersAsBody, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct FiltersAsBody : global::PurrNet.Cheetah.IComponent
    {
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// An indexed triangle surface on a static body: its points and triangles, or a mesh
    /// the engine's editor exported (`baked`), not both.
    /// Indices are zero-based triples, counterclockwise from the front. Scale, then
    /// rotation, then offset apply in body space. At most 1,048,576 points and as
    /// many triangles. Geometry and material changes apply at the next physics step.
    ///
    /// Another `moveScale` alone scales the mesh as it was cooked, about the body's own axes, without cooking it again: what
    /// code resizes as a match runs goes there. An axis nearer 0 than 0.01 counts as that.
    /// <para>Purr's component Box3D.MeshCollider, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct MeshCollider : global::PurrNet.Cheetah.IComponent
    {
        public global::System.Collections.Generic.List<global::Unity.Mathematics.float3> vertices;
        public global::System.Collections.Generic.List<int> indices;
        /// <summary>An asset's, whose ID is all a step compares</summary>
        public global::System.Collections.Generic.List<byte> baked;
        [global::PurrNet.Cheetah.Default(1f, 1f, 1f)] public global::Unity.Mathematics.float3 scale;
        public global::Unity.Mathematics.float3 offset;
        [global::PurrNet.Cheetah.Default(0f, 0f, 0f, 1f)] public global::Unity.Mathematics.quaternion rotation;
        [global::PurrNet.Cheetah.Default(1f, 1f, 1f)] public global::Unity.Mathematics.float3 moveScale;
        [global::PurrNet.Cheetah.Default(0.600000024f)] public float friction;
        public float bounce;
        public bool off;
        /// <summary>The package's own attachment record</summary>
        public int cache;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// A convex hull of points, on any body: its own points, or those of a mesh the Unity editor exported (`baked`;
    /// its triangles aren't read), not both. Scale, then rotation, then offset apply in body
    /// space. Box3D keeps at most 128 corners, 128 faces and 128 edges, the furthest out.
    ///
    /// The hull cooked is then moved as a whole, without cooking it again: scaled by `moveScale`, turned by
    /// `moveRotation`, then moved by `moveOffset`. What changes every tick goes there (a collider on an animated bone:
    /// the hull cooked in the bone's frame, moved where the bone is), and costs a few numbers a corner and a face.
    /// <para>Purr's component Box3D.HullCollider, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct HullCollider : global::PurrNet.Cheetah.IComponent
    {
        public global::System.Collections.Generic.List<global::Unity.Mathematics.float3> vertices;
        /// <summary>An asset's, whose ID is all a step compares</summary>
        public global::System.Collections.Generic.List<byte> baked;
        [global::PurrNet.Cheetah.Default(1f, 1f, 1f)] public global::Unity.Mathematics.float3 scale;
        public global::Unity.Mathematics.float3 offset;
        [global::PurrNet.Cheetah.Default(0f, 0f, 0f, 1f)] public global::Unity.Mathematics.quaternion rotation;
        [global::PurrNet.Cheetah.Default(1f, 1f, 1f)] public global::Unity.Mathematics.float3 moveScale;
        [global::PurrNet.Cheetah.Default(0f, 0f, 0f, 1f)] public global::Unity.Mathematics.quaternion moveRotation;
        public global::Unity.Mathematics.float3 moveOffset;
        [global::PurrNet.Cheetah.Default(1000f)] public float density;
        [global::PurrNet.Cheetah.Default(0.600000024f)] public float friction;
        public float bounce;
        public bool sensor;
        public bool off;
        /// <summary>The package's own attachment record</summary>
        public int cache;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's component Box3D.HeightFieldCollider, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct HeightFieldCollider : global::PurrNet.Cheetah.IComponent
    {
        /// <summary>Row major: x + z * columns</summary>
        public global::System.Collections.Generic.List<float> heights;
        /// <summary>Optional: one byte per cell; nonzero means a hole</summary>
        public global::System.Collections.Generic.List<byte> holes;
        /// <summary>
        /// Or, not both, a terrain the engine's editor exported: its heights, holes, columns,
        /// rows and the spacing of its grid, which `scale` multiplies
        /// </summary>
        public global::System.Collections.Generic.List<byte> baked;
        public int columns;
        public int rows;
        [global::PurrNet.Cheetah.Default(1f, 1f, 1f)] public global::Unity.Mathematics.float3 scale;
        public float minimumHeight;
        [global::PurrNet.Cheetah.Default(1f)] public float maximumHeight;
        [global::PurrNet.Cheetah.Default(0.600000024f)] public float friction;
        public float bounce;
        public bool off;
        /// <summary>The package's own attachment record</summary>
        public int cache;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// The entity's shapes are on another entity's body: `of`'s. An entity has one
    /// shape of each kind at most, so a body of several boxes is a body and a part
    /// for each box past its first. A part is an entity of its own: destroying it
    /// takes its shapes off the body, and it's destroyed with the body. One whose
    /// `of` has no body when its shapes would be made is destroyed too.
    /// <para>Purr's component Box3D.Part, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Part : global::PurrNet.Cheetah.IComponent
    {
        /// <summary>The body it's part of</summary>
        public global::PurrNet.Cheetah.Entity of;
        /// <summary>The package's own: Box3D's handles to the shapes made for this entity</summary>
        public long box;
        /// <summary>The package's own: Box3D's handles to the shapes made for this entity</summary>
        public long sphere;
        /// <summary>The package's own: Box3D's handles to the shapes made for this entity</summary>
        public long capsule;
        /// <summary>The package's own: Box3D's handles to the shapes made for this entity</summary>
        public long mesh;
        /// <summary>The package's own: Box3D's handles to the shapes made for this entity</summary>
        public long hull;
        /// <summary>The package's own: Box3D's handles to the shapes made for this entity</summary>
        public long heightField;
        /// <summary>The package's own: Box3D's handles to the shapes made for this entity</summary>
        public long body;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// ---------------------------------------------------------------------------
    /// Joints are entities with Joint and exactly one type's settings component.
    /// Anchors and rotations are local to the corresponding body's origin.
    /// <para>Purr's component Box3D.Joint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Joint : global::PurrNet.Cheetah.IComponent
    {
        /// <summary>The bodies it joins, which in a sharded world are kept on one shard with it</summary>
        public global::PurrNet.Cheetah.Entity a;
        public global::PurrNet.Cheetah.Entity b;
        public global::Unity.Mathematics.float3 anchorA;
        public global::Unity.Mathematics.float3 anchorB;
        [global::PurrNet.Cheetah.Default(0f, 0f, 0f, 1f)] public global::Unity.Mathematics.quaternion rotationA;
        [global::PurrNet.Cheetah.Default(0f, 0f, 0f, 1f)] public global::Unity.Mathematics.quaternion rotationB;
        [global::PurrNet.Cheetah.Default(60f)] public float constraintHertz;
        [global::PurrNet.Cheetah.Default(2f)] public float constraintDampingRatio;
        [global::PurrNet.Cheetah.Default(true)] public bool enabled;
        public bool collideConnected;
        /// <summary>The package's own native handle, zero before attachment</summary>
        public long id;
        /// <summary>Read back after the step, in newtons</summary>
        public global::Unity.Mathematics.float3 force;
        /// <summary>Read back after the step, in newton meters</summary>
        public global::Unity.Mathematics.float3 torque;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's component Box3D.DistanceJoint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct DistanceJoint : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(1f)] public float length;
        [global::PurrNet.Cheetah.Default(-9.99999996e+11f)] public float lowerSpringForce;
        [global::PurrNet.Cheetah.Default(9.99999996e+11f)] public float upperSpringForce;
        public float hertz;
        public float dampingRatio;
        public float minLength;
        [global::PurrNet.Cheetah.Default(1000000f)] public float maxLength;
        public float maxMotorForce;
        public float motorSpeed;
        public bool enableSpring;
        public bool enableLimit;
        public bool enableMotor;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's component Box3D.MotorJoint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct MotorJoint : global::PurrNet.Cheetah.IComponent
    {
        public global::Unity.Mathematics.float3 linearVelocity;
        public global::Unity.Mathematics.float3 angularVelocity;
        public float maxVelocityForce;
        public float maxVelocityTorque;
        public float linearHertz;
        public float linearDampingRatio;
        public float maxSpringForce;
        public float angularHertz;
        public float angularDampingRatio;
        public float maxSpringTorque;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's component Box3D.FilterJoint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct FilterJoint : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(true)] public bool enabled;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's component Box3D.ParallelJoint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct ParallelJoint : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(1f)] public float hertz;
        [global::PurrNet.Cheetah.Default(1f)] public float dampingRatio;
        [global::PurrNet.Cheetah.Default(9.99999996e+11f)] public float maxTorque;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's component Box3D.PrismaticJoint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct PrismaticJoint : global::PurrNet.Cheetah.IComponent
    {
        public float hertz;
        public float dampingRatio;
        public float targetTranslation;
        public float lowerTranslation;
        public float upperTranslation;
        public float maxMotorForce;
        public float motorSpeed;
        public bool enableSpring;
        public bool enableLimit;
        public bool enableMotor;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's component Box3D.RevoluteJoint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct RevoluteJoint : global::PurrNet.Cheetah.IComponent
    {
        public float targetAngle;
        public float hertz;
        public float dampingRatio;
        public float lowerAngle;
        public float upperAngle;
        public float maxMotorTorque;
        public float motorSpeed;
        public bool enableSpring;
        public bool enableLimit;
        public bool enableMotor;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's component Box3D.SphericalJoint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct SphericalJoint : global::PurrNet.Cheetah.IComponent
    {
        public float hertz;
        public float dampingRatio;
        [global::PurrNet.Cheetah.Default(0f, 0f, 0f, 1f)] public global::Unity.Mathematics.quaternion targetRotation;
        public float coneAngle;
        public float lowerTwistAngle;
        public float upperTwistAngle;
        public float maxMotorTorque;
        public global::Unity.Mathematics.float3 motorVelocity;
        public bool enableSpring;
        public bool enableConeLimit;
        public bool enableTwistLimit;
        public bool enableMotor;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's component Box3D.WeldJoint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct WeldJoint : global::PurrNet.Cheetah.IComponent
    {
        public float linearHertz;
        public float angularHertz;
        public float linearDampingRatio;
        public float angularDampingRatio;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// A drive, beside a PrismaticJoint, a RevoluteJoint, a SphericalJoint or a DistanceJoint and in place of its spring, as
    /// PhysX's joints, Godot's and Unreal's constraints have them: it pulls to the joint's target (targetTranslation,
    /// targetAngle, targetRotation, length) by `stiffness` times how far that is, and to its speed by `damping` times how far
    /// that is, with `maxForce` at the most.
    /// <para>Purr's component Box3D.JointDrive, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct JointDrive : global::PurrNet.Cheetah.IComponent
    {
        /// <summary>Newtons a meter, or newton meters a radian; a ball's swing</summary>
        public float stiffness;
        /// <summary>Newton seconds a meter, or newton meter seconds a radian</summary>
        public float damping;
        [global::PurrNet.Cheetah.Default(9.99999996e+11f)] public float maxForce;
        /// <summary>A ball's twist</summary>
        public float twistStiffness;
        public float twistDamping;
        [global::PurrNet.Cheetah.Default(9.99999996e+11f)] public float twistMaxForce;
        /// <summary>A slider's and a distance's meters a second, a hinge's radians; a ball's of its twist, about b's own axis</summary>
        public float speed;
        /// <summary>A ball's radians a second beside that, in a's joint frame</summary>
        public global::Unity.Mathematics.float3 velocity;
        /// <summary>Each of the numbers is for a kilogram (or kilogram square meter) of what it moves</summary>
        public bool acceleration;
        /// <summary>...but maxForce and twistMaxForce, which are of force even so</summary>
        public bool forceLimit;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's component Box3D.WheelJoint, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct WheelJoint : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(1f)] public float suspensionHertz;
        [global::PurrNet.Cheetah.Default(0.699999988f)] public float suspensionDampingRatio;
        public float lowerSuspensionLimit;
        public float upperSuspensionLimit;
        public float maxSpinTorque;
        public float spinSpeed;
        [global::PurrNet.Cheetah.Default(1f)] public float steeringHertz;
        [global::PurrNet.Cheetah.Default(0.699999988f)] public float steeringDampingRatio;
        public float targetSteeringAngle;
        public float maxSteeringTorque;
        public float lowerSteeringLimit;
        public float upperSteeringLimit;
        [global::PurrNet.Cheetah.Default(true)] public bool enableSuspensionSpring;
        public bool enableSuspensionLimit;
        public bool enableSpinMotor;
        public bool enableSteering;
        public bool enableSteeringLimit;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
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
    public partial struct Measured : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(3.40282347e+38f)] public float breakForce;
        [global::PurrNet.Cheetah.Default(3.40282347e+38f)] public float breakTorque;
        public global::Unity.Mathematics.float3 force;
        public global::Unity.Mathematics.float3 torque;
        /// <summary>The world's joint those were measured of (Joint.id), whose steps `steps` counts</summary>
        public long joint;
        /// <summary>...up to SETTLE_STEPS + 1</summary>
        public int steps;
        /// <summary>`b`'s own joint, as Unity has one on the object it holds: `b` alone is sent JointBroke</summary>
        public bool own;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// Where a body is to be after the next step, which takes it there (Unity's Rigidbody.MovePosition and MoveRotation):
    /// a kinematic body goes there over the step, as fast as that takes, so it carries what rides it and pushes what's in
    /// its way, and is left there, to the bit, with no speed; any other is put there as the step starts, as writing its
    /// place would. `moves` and `turns` say which of the two the code set, and the step spends them: one it doesn't say
    /// stays as it is. An entity that's to be moved this way is spawned with one, set when it's to move: an entity that
    /// has none pays nothing for any of it, and one that has one moves to no other archetype for it.
    /// <para>Purr's component Box3D.Target, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Target : global::PurrNet.Cheetah.IComponent
    {
        public global::Unity.Mathematics.float3 position;
        [global::PurrNet.Cheetah.Default(0f, 0f, 0f, 1f)] public global::Unity.Mathematics.quaternion rotation;
        /// <summary>`position` is where the body is to be</summary>
        public bool moves;
        /// <summary>`rotation` is how it's to be turned</summary>
        public bool turns;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// A mark for a host whose objects have bodies and colliders apart, as Unity's do: a collider with no Rigidbody is in the
    /// match on a Static body all the same, and a character on a kinematic one. An object whose own code asks whether it has
    /// a body and that has none of its own has this. Nothing here reads it.
    /// <para>Purr's component Box3D.ColliderOnly, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct ColliderOnly : global::PurrNet.Cheetah.IComponent
    {
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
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
    public partial struct CharacterController : global::PurrNet.Cheetah.IComponent
    {
        /// <summary>In degrees: ground steeper than this is a wall</summary>
        [global::PurrNet.Cheetah.Default(45f)] public float slopeLimit;
        /// <summary>A step up to this high is climbed</summary>
        [global::PurrNet.Cheetah.Default(0.300000012f)] public float stepOffset;
        /// <summary>How far the capsule is kept from what it touches</summary>
        [global::PurrNet.Cheetah.Default(0.0799999982f)] public float skinWidth;
        /// <summary>A shorter motion doesn't move it</summary>
        [global::PurrNet.Cheetah.Default(0.00100000005f)] public float minMoveDistance;
        /// <summary>Its object's in the world, which its Capsule was sized by where the host sizes it so</summary>
        [global::PurrNet.Cheetah.Default(1f, 1f, 1f)] public global::Unity.Mathematics.float3 scale;
        /// <summary>The last Move's, in meters a second</summary>
        public global::Unity.Mathematics.float3 velocity;
        /// <summary>What the last Move touched: 1 on its sides, 2 above, 4 below (Unity's CollisionFlags)</summary>
        public int collisionFlags;
        /// <summary>Off, a move doesn't move it, and nothing meets it or finds it</summary>
        [global::PurrNet.Cheetah.Default(true)] public bool enabled;
        /// <summary>Off, bodies pass through it and queries don't find it; its own moves still meet them</summary>
        [global::PurrNet.Cheetah.Default(true)] public bool detectCollisions;
        /// <summary>SimpleMove's: how fast it falls, which gravity adds to and the ground it lands on stops</summary>
        public float fallSpeed;
        /// <summary>The package's own: whether its CollisionFilter is kept aside in `kept`, as nothing meets it (ControllerApart)</summary>
        public bool apart;
        public global::PurrNet.Cheetah.Game.Box3D.KeptFilter kept;
        /// <summary>The package's own: its entity's body's handle, which its moves pass by (KnowOwnBody)</summary>
        public long body;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// A part whose entity is off (Off) while its body isn't, until it's on again: its shapes are turned off by their own `off`,
    /// so nothing meets them, no query finds them and they weigh nothing in the body. Kept beside it with which of them were on,
    /// a bit each, so that one the game had off stays off, and a part that never is costs nothing. A part of a body that's off
    /// is out of the world with it, its shapes as they are
    /// <para>Purr's component Box3D.PartOff, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct PartOff : global::PurrNet.Cheetah.IComponent
    {
        /// <summary>
        /// A part whose entity is off (Off) while its body isn't, until it's on again: its shapes are turned off by their own `off`,
        /// so nothing meets them, no query finds them and they weigh nothing in the body. Kept beside it with which of them were on,
        /// a bit each, so that one the game had off stays off, and a part that never is costs nothing. A part of a body that's off
        /// is out of the world with it, its shapes as they are
        /// </summary>
        public int shapes;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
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
    public partial struct Wheel : global::PurrNet.Cheetah.IComponent
    {
        /// <summary>The top of its travel, from where its body is, in the body's own frame</summary>
        public global::Unity.Mathematics.float3 center;
        /// <summary>Its frame in its body's: its suspension is along its y, and it rolls along its z</summary>
        [global::PurrNet.Cheetah.Default(0f, 0f, 0f, 1f)] public global::Unity.Mathematics.quaternion rotation;
        [global::PurrNet.Cheetah.Default(0.5f)] public float radius;
        /// <summary>Only what it takes to spin it: the body weighs what the body weighs</summary>
        [global::PurrNet.Cheetah.Default(20f)] public float mass;
        /// <summary>How its spin dies down by itself</summary>
        [global::PurrNet.Cheetah.Default(0.25f)] public float dampingRate;
        /// <summary>How far it goes, from the top of its travel to hanging</summary>
        [global::PurrNet.Cheetah.Default(0.300000012f)] public float suspensionDistance;
        /// <summary>How far above the bottom of the wheel, at rest, what it gives its body is given</summary>
        public float forceAppPointDistance;
        /// <summary>Newtons a meter</summary>
        [global::PurrNet.Cheetah.Default(35000f)] public float spring;
        [global::PurrNet.Cheetah.Default(4500f)] public float damper;
        /// <summary>Where it rests in its travel: 0 hanging, 1 at the top</summary>
        [global::PurrNet.Cheetah.Default(0.5f)] public float targetPosition;
        public global::PurrNet.Cheetah.Game.Box3D.WheelFriction forwardFriction;
        public global::PurrNet.Cheetah.Game.Box3D.WheelFriction sidewaysFriction;
        /// <summary>How much of its body it holds up, where code says: below 0, its share of the weight</summary>
        [global::PurrNet.Cheetah.Default(-1f)] public float ownSprungMass;
        /// <summary>
        /// The step's wheels are taken in smaller steps: this many while the body goes slower than `substepSpeed` along
        /// itself, and this many above it. All of a body's wheels have the same (ConfigureWheels)
        /// </summary>
        [global::PurrNet.Cheetah.Default(5f)] public float substepSpeed;
        [global::PurrNet.Cheetah.Default(5)] public int substepsBelow;
        [global::PurrNet.Cheetah.Default(1)] public int substepsAbove;
        /// <summary>Newton meters, forward where it's above 0</summary>
        public float motorTorque;
        /// <summary>Newton meters, against the way it turns</summary>
        public float brakeTorque;
        /// <summary>Degrees about its y</summary>
        public float steerAngle;
        /// <summary>What its ray meets, as a QueryFilter says it</summary>
        public long category;
        public long mask;
        /// <summary>Off, it finds no ground and holds nothing up</summary>
        [global::PurrNet.Cheetah.Default(true)] public bool enabled;
        /// <summary>It falls away from its body no faster than its spring and its weight take it</summary>
        public bool expansionLimited;
        /// <summary>
        /// The package's own: what code asked of all its body's wheels (1, 2 and 4: ConfigureWheels, ShareWeight), which of
        /// `category` (8) and `mask` (16) is the wheel's own, where it's FiltersAsBody, and what a Car says of it (32 and 64: DriveCars)
        /// </summary>
        public byte asks;
        /// <summary>...and whether its entity is (Off), which its wheel is then too</summary>
        public bool off;
        /// <summary>
        /// A Firm wheel is Bullet's raycast vehicle's, which Godot's VehicleWheel3D is, and not Unity's. Its spring starts from
        /// nothing where it hangs, so how far it sinks is what the body weighs. Its tire doesn't slip to grip: a motor pushes
        /// the body itself, a brake stops the body and not the wheel, and it's held sideways, up to what its friction is worth
        /// (extremumValue * stiffness, each way). Its forceAppPointDistance is how much of the way from the ground up to its
        /// body's position it's held sideways at: 1 is level with that, where a turn doesn't lean the body. Of its slips it
        /// says how much of what was asked of its friction it didn't give. packages/vehicles has a car of them
        /// </summary>
        public global::PurrNet.Cheetah.Game.Box3D.WheelTire tire;
        /// <summary>Its damper while it falls away from its body</summary>
        [global::PurrNet.Cheetah.Default(4500f)] public float rebound;
        /// <summary>The most its spring and damper push with: 0 for any</summary>
        public float mostForce;
        /// <summary>How much of its body's momentum it's held sideways by in a step, from 0 to 1: less is softer</summary>
        [global::PurrNet.Cheetah.Default(0.400000006f)] public float sidewaysGrip;
        /// <summary>As the last step left it</summary>
        public global::PurrNet.Cheetah.Game.Box3D.WheelTurn turned;
        /// <summary>The package's own, as are `rolled` and `holds`</summary>
        public int settled;
        public long groundBody;
        public long groundShape;
        public bool grounded;
        /// <summary>It has a compression to go on from</summary>
        public bool rolled;
        public byte holds;
        /// <summary>How fast it turns, in radians a second, and code's to write</summary>
        public float spin;
        /// <summary>How far above where it rests it is, in meters: below 0 where it hangs lower</summary>
        public float compression;
        /// <summary>How much of its body it holds up</summary>
        public float sprungMass;
        /// <summary>The package's own: how long its tire has stood still each way, and what's held against</summary>
        public float forwardStill;
        public float sidewaysStill;
        public float forwardHold;
        public float sidewaysHold;
        /// <summary>Where on the ground, and the ground's normal there</summary>
        public global::Unity.Mathematics.float3 point;
        public global::Unity.Mathematics.float3 normal;
        /// <summary>The way it rolls along the ground</summary>
        public global::Unity.Mathematics.float3 forward;
        /// <summary>How hard it presses on the ground, over the step</summary>
        public float force;
        public float forwardSlip;
        public float sidewaysSlip;
        /// <summary>The entity of what it stands on, or the part of it its shape is on</summary>
        public global::PurrNet.Cheetah.Entity ground;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// A wheel whose entity is off, until it's on again: it's out of its car as a body that's off is out of the world, and
    /// what holds the car up is the others. Kept beside it, so that a wheel that never is costs nothing
    /// <para>Purr's component Box3D.WheelOff, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct WheelOff : global::PurrNet.Cheetah.IComponent
    {
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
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
    public partial struct Car : global::PurrNet.Cheetah.IComponent
    {
        /// <summary>What the driver does, until code says something else</summary>
        public float throttle;
        /// <summary>1 all the way to the right, -1 to the left</summary>
        public float steer;
        /// <summary>0 to 1</summary>
        public float brake;
        public bool handbrake;
        /// <summary>How the car is</summary>
        public global::PurrNet.Cheetah.Game.Box3D.CarDrive drive;
        /// <summary>Meters a second</summary>
        [global::PurrNet.Cheetah.Default(40f)] public float topSpeed;
        [global::PurrNet.Cheetah.Default(10f)] public float reverseSpeed;
        /// <summary>Meters a second, each second, while its tires hold. Less and less near its top speed</summary>
        [global::PurrNet.Cheetah.Default(6f)] public float acceleration;
        /// <summary>The same, of the brakes at 1</summary>
        [global::PurrNet.Cheetah.Default(9f)] public float brakeForce;
        /// <summary>Degrees, standing still</summary>
        [global::PurrNet.Cheetah.Default(35f)] public float steerAngle;
        /// <summary>...and at its top speed: in between, by how fast it goes</summary>
        [global::PurrNet.Cheetah.Default(8f)] public float steerAngleAtTopSpeed;
        /// <summary>Degrees a second its wheels are turned by</summary>
        [global::PurrNet.Cheetah.Default(120f)] public float steerSpeed;
        /// <summary>How much stiffer than its springs it is against leaning: 0 for its springs alone</summary>
        [global::PurrNet.Cheetah.Default(0.5f)] public float antiRoll;
        /// <summary>How much heavier it's pressed on the road at its top speed: 0.3 is by three tenths of its weight</summary>
        [global::PurrNet.Cheetah.Default(0.300000012f)] public float downforce;
        /// <summary>As the last step left it</summary>
        public float speed;
        /// <summary>Degrees its front wheels are turned by</summary>
        public float steered;
        /// <summary>An engine's own bake says these</summary>
        [global::PurrNet.Cheetah.Default(1f)] public float meter;
        /// <summary>Its right is the other way about its up: +x is a car's left that faces +z (Three.js)</summary>
        public bool rightHanded;
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// Box3D's world. In a sharded world each shard keeps its own ([Native]) of
    /// the bodies it owns, and a body that goes to another shard is made there anew
    /// from its Body; the settings are the world's, as a game sets them.
    /// <para>Purr's singleton Box3D.Physics, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public partial struct Physics : global::PurrNet.Cheetah.ISingleton
    {
        public global::Unity.Mathematics.float3 gravity;
        public int substeps;
        /// <summary>
        /// How the world steps, as Box3D has it unless a game says: how stiff two
        /// bodies that touch are held apart, in cycles a second, how fast that
        /// springing dies down (1 just stops it), and how fast two that overlap are
        /// pushed apart at most, in meters a second
        /// </summary>
        public float contactStiffness;
        public float contactDamping;
        public float contactSpeed;
        /// <summary>Slower than this, in meters a second, nothing bounces</summary>
        public float bounceSpeed;
        /// <summary>Faster than this, two bodies that meet are sent Hit</summary>
        public float hitSpeed;
        /// <summary>Bodies at rest fall asleep</summary>
        public bool sleeping;
        /// <summary>Made so far</summary>
        public int bodies;
        public int shapes;
        /// <summary>Which state `state` is, by all that was ever done to the world: what C's world is told apart by</summary>
        public long stamp;
        /// <summary>Box3D's whole state after the last step, as pages of the world's (purr/resident.h): C's alone</summary>
        public global::PurrNet.Cheetah.Resident state;
        /// <summary>The last tick stepped the world: nothing awake and nothing done to it, and it doesn't</summary>
        public bool moved;
        /// <summary>Bodies whose entities were destroyed, until the next step</summary>
        public global::System.Collections.Generic.List<long> gone;
        /// <summary>Each body's entity</summary>
        public global::System.Collections.Generic.Dictionary<long, global::PurrNet.Cheetah.Entity> owners;
        /// <summary>Parts' shapes whose entities were destroyed, until the next step</summary>
        public global::System.Collections.Generic.List<long> goneShapes;
        /// <summary>Each part's shape's entity</summary>
        public global::System.Collections.Generic.Dictionary<long, global::PurrNet.Cheetah.Entity> parts;
        /// <summary>The sensors of each entity that has any</summary>
        public global::System.Collections.Generic.Dictionary<global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box3D.Sensors> sensors;
        /// <summary>Native joints and their owning entities</summary>
        public global::System.Collections.Generic.Dictionary<long, global::PurrNet.Cheetah.Entity> joints;
        public float historyDt;
        public float historyLimit;
        public int historyTick;
        public global::System.Collections.Generic.Dictionary<long, bool> selected;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box3D.Collider> pending;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box3D.HistoryFrame> history;
        /// <summary>Native attachment records; the package's own</summary>
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box3D.ShapeRecord> colliders;
        public global::System.Collections.Generic.Dictionary<global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box3D.ShapeSlots> colliderIndex;
        public global::System.Collections.Generic.List<int> freeColliders;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box3D.HullGeometry> pendingHulls;
        public global::System.Collections.Generic.List<byte> topology;
        /// <summary>Entities changed, or came or went: what's Box3D's is looked over</summary>
        public bool topologyChanged;
        /// <summary>How many entities came to this shard or left it, as the last tick had it (purr_shard_moves_now)</summary>
        public long shardMoves;
        /// <summary>
        /// In a sharded world: Box3D's copies of other shards' bodies near this
        /// one's border, by entity, and whose each copy is (CopyBodies)
        /// </summary>
        public global::System.Collections.Generic.Dictionary<global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box3D.Copy> copies;
        /// <summary>
        /// In a sharded world: Box3D's copies of other shards' bodies near this
        /// one's border, by entity, and whose each copy is (CopyBodies)
        /// </summary>
        public global::System.Collections.Generic.Dictionary<long, global::PurrNet.Cheetah.Entity> copyOf;
        /// <summary>
        /// In a sharded world: Box3D's copies of other shards' bodies near this
        /// one's border, by entity, and whose each copy is (CopyBodies)
        /// </summary>
        public global::System.Collections.Generic.Dictionary<global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box3D.CopyPart> copiedParts;
    }
}
namespace PurrNet.Cheetah.Game.SceneLoads
{
    public partial struct Scenes : global::PurrNet.Cheetah.ISingleton
    {
        public int current;
        public float loadedAt;
        public global::System.Collections.Generic.Dictionary<int, global::PurrNet.Cheetah.Entity> loaded;
        public global::PurrNet.PlayerID starter;
        public bool started;
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // What reads each data struct from the schema's bytes (PurrTypes.Data)
    static unsafe class PurrGameData
    {
        internal static global::PurrNet.Cheetah.Game.Box3D.TouchPoint Read0(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.TouchPoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.TouchPoint.Value*)bytes;
            var into = had;
            into.other = new global::PurrNet.Cheetah.Entity(v->other.birth, v->other.lineage);
            into.part = new global::PurrNet.Cheetah.Entity(v->part.birth, v->part.lineage);
            into.otherPart = new global::PurrNet.Cheetah.Entity(v->otherPart.birth, v->otherPart.lineage);
            into.point = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->point);
            into.normal = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->normal);
            into.separation = v->separation;
            into.impulse = v->impulse;
            return into;
        }

        internal static void Put0(in global::PurrNet.Cheetah.Game.Box3D.TouchPoint value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.other.birth, lineage = value.other.lineage };
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.part.birth, lineage = value.part.lineage };
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 32) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.otherPart.birth, lineage = value.otherPart.lineage };
            *(global::UnityEngine.Vector3*)(into + 48) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.point);
            *(global::UnityEngine.Vector3*)(into + 60) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.normal);
            *(float*)(into + 72) = value.separation;
            *(float*)(into + 76) = value.impulse;
        }

        internal static bool Same0(in global::PurrNet.Cheetah.Game.Box3D.TouchPoint a, in global::PurrNet.Cheetah.Game.Box3D.TouchPoint b)
        {
            if (!(a.other == b.other)) return false;
            if (!(a.part == b.part)) return false;
            if (!(a.otherPart == b.otherPart)) return false;
            if (!(a.point.Equals(b.point))) return false;
            if (!(a.normal.Equals(b.normal))) return false;
            if (!(a.separation.Equals(b.separation))) return false;
            if (!(a.impulse.Equals(b.impulse))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.QueryFilter Read1(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.QueryFilter had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.QueryFilter.Value*)bytes;
            var into = had;
            into.category = v->category;
            into.mask = v->mask;
            return into;
        }

        internal static void Put1(in global::PurrNet.Cheetah.Game.Box3D.QueryFilter value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.category;
            *(long*)(into + 8) = value.mask;
        }

        internal static bool Same1(in global::PurrNet.Cheetah.Game.Box3D.QueryFilter a, in global::PurrNet.Cheetah.Game.Box3D.QueryFilter b)
        {
            if (!(a.category.Equals(b.category))) return false;
            if (!(a.mask.Equals(b.mask))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.RayHit Read2(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.RayHit had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.RayHit.Value*)bytes;
            var into = had;
            into.entity = new global::PurrNet.Cheetah.Entity(v->entity.birth, v->entity.lineage);
            into.part = new global::PurrNet.Cheetah.Entity(v->part.birth, v->part.lineage);
            into.point = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->point);
            into.normal = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->normal);
            into.fraction = v->fraction;
            return into;
        }

        internal static void Put2(in global::PurrNet.Cheetah.Game.Box3D.RayHit value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.entity.birth, lineage = value.entity.lineage };
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.part.birth, lineage = value.part.lineage };
            *(global::UnityEngine.Vector3*)(into + 32) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.point);
            *(global::UnityEngine.Vector3*)(into + 44) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.normal);
            *(float*)(into + 56) = value.fraction;
        }

        internal static bool Same2(in global::PurrNet.Cheetah.Game.Box3D.RayHit a, in global::PurrNet.Cheetah.Game.Box3D.RayHit b)
        {
            if (!(a.entity == b.entity)) return false;
            if (!(a.part == b.part)) return false;
            if (!(a.point.Equals(b.point))) return false;
            if (!(a.normal.Equals(b.normal))) return false;
            if (!(a.fraction.Equals(b.fraction))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.ShapeRecord Read3(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.ShapeRecord had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.ShapeRecord.Value*)bytes;
            var into = had;
            into.owner = new global::PurrNet.Cheetah.Entity(v->owner.birth, v->owner.lineage);
            into.body = v->body;
            into.shape = v->shape;
            into.source = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v->source.handle, (e0, p0, r0) => e0, into.source);
            into.kind = v->kind;
            return into;
        }

        internal static void Put3(in global::PurrNet.Cheetah.Game.Box3D.ShapeRecord value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.owner.birth, lineage = value.owner.lineage };
            *(long*)(into + 16) = value.body;
            *(long*)(into + 24) = value.shape;
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 32) = writer.List<byte>(value.source);
            *(int*)(into + 40) = value.kind;
        }

        internal static bool Same3(in global::PurrNet.Cheetah.Game.Box3D.ShapeRecord a, in global::PurrNet.Cheetah.Game.Box3D.ShapeRecord b)
        {
            if (!(a.owner == b.owner)) return false;
            if (!(a.body.Equals(b.body))) return false;
            if (!(a.shape.Equals(b.shape))) return false;
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.List(a.source, b.source, (x0, y0) => x0.Equals(y0)))) return false;
            if (!(a.kind.Equals(b.kind))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.ShapeSlots Read4(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.ShapeSlots had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.ShapeSlots.Value*)bytes;
            var into = had;
            into.box = v->box;
            into.sphere = v->sphere;
            into.capsule = v->capsule;
            into.mesh = v->mesh;
            into.hull = v->hull;
            into.heightField = v->heightField;
            return into;
        }

        internal static void Put4(in global::PurrNet.Cheetah.Game.Box3D.ShapeSlots value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(int*)(into + 0) = value.box;
            *(int*)(into + 4) = value.sphere;
            *(int*)(into + 8) = value.capsule;
            *(int*)(into + 12) = value.mesh;
            *(int*)(into + 16) = value.hull;
            *(int*)(into + 20) = value.heightField;
        }

        internal static bool Same4(in global::PurrNet.Cheetah.Game.Box3D.ShapeSlots a, in global::PurrNet.Cheetah.Game.Box3D.ShapeSlots b)
        {
            if (!(a.box.Equals(b.box))) return false;
            if (!(a.sphere.Equals(b.sphere))) return false;
            if (!(a.capsule.Equals(b.capsule))) return false;
            if (!(a.mesh.Equals(b.mesh))) return false;
            if (!(a.hull.Equals(b.hull))) return false;
            if (!(a.heightField.Equals(b.heightField))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.ShapeChange Read5(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.ShapeChange had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.ShapeChange.Value*)bytes;
            var into = had;
            into.owner = new global::PurrNet.Cheetah.Entity(v->owner.birth, v->owner.lineage);
            into.body = v->body;
            into.before = v->before;
            into.after = v->after;
            into.kind = v->kind;
            into.sensor = v->sensor;
            return into;
        }

        internal static void Put5(in global::PurrNet.Cheetah.Game.Box3D.ShapeChange value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.owner.birth, lineage = value.owner.lineage };
            *(long*)(into + 16) = value.body;
            *(long*)(into + 24) = value.before;
            *(long*)(into + 32) = value.after;
            *(int*)(into + 40) = value.kind;
            *(bool*)(into + 44) = value.sensor;
        }

        internal static bool Same5(in global::PurrNet.Cheetah.Game.Box3D.ShapeChange a, in global::PurrNet.Cheetah.Game.Box3D.ShapeChange b)
        {
            if (!(a.owner == b.owner)) return false;
            if (!(a.body.Equals(b.body))) return false;
            if (!(a.before.Equals(b.before))) return false;
            if (!(a.after.Equals(b.after))) return false;
            if (!(a.kind.Equals(b.kind))) return false;
            if (!(a.sensor.Equals(b.sensor))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Contact Read6(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Contact had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Contact.Value*)bytes;
            var into = had;
            into.a = v->a;
            into.b = v->b;
            into.shapeA = v->shapeA;
            into.shapeB = v->shapeB;
            into.began = v->began;
            into.sensor = v->sensor;
            return into;
        }

        internal static void Put6(in global::PurrNet.Cheetah.Game.Box3D.Contact value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.a;
            *(long*)(into + 8) = value.b;
            *(long*)(into + 16) = value.shapeA;
            *(long*)(into + 24) = value.shapeB;
            *(bool*)(into + 32) = value.began;
            *(bool*)(into + 33) = value.sensor;
        }

        internal static bool Same6(in global::PurrNet.Cheetah.Game.Box3D.Contact a, in global::PurrNet.Cheetah.Game.Box3D.Contact b)
        {
            if (!(a.a.Equals(b.a))) return false;
            if (!(a.b.Equals(b.b))) return false;
            if (!(a.shapeA.Equals(b.shapeA))) return false;
            if (!(a.shapeB.Equals(b.shapeB))) return false;
            if (!(a.began.Equals(b.began))) return false;
            if (!(a.sensor.Equals(b.sensor))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Contacted Read7(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Contacted had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Contacted.Value*)bytes;
            var into = had;
            into.other = v->other;
            into.shape = v->shape;
            into.otherShape = v->otherShape;
            into.point = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->point);
            into.normal = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->normal);
            into.separation = v->separation;
            into.impulse = v->impulse;
            return into;
        }

        internal static void Put7(in global::PurrNet.Cheetah.Game.Box3D.Contacted value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.other;
            *(long*)(into + 8) = value.shape;
            *(long*)(into + 16) = value.otherShape;
            *(global::UnityEngine.Vector3*)(into + 24) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.point);
            *(global::UnityEngine.Vector3*)(into + 36) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.normal);
            *(float*)(into + 48) = value.separation;
            *(float*)(into + 52) = value.impulse;
        }

        internal static bool Same7(in global::PurrNet.Cheetah.Game.Box3D.Contacted a, in global::PurrNet.Cheetah.Game.Box3D.Contacted b)
        {
            if (!(a.other.Equals(b.other))) return false;
            if (!(a.shape.Equals(b.shape))) return false;
            if (!(a.otherShape.Equals(b.otherShape))) return false;
            if (!(a.point.Equals(b.point))) return false;
            if (!(a.normal.Equals(b.normal))) return false;
            if (!(a.separation.Equals(b.separation))) return false;
            if (!(a.impulse.Equals(b.impulse))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Strike Read8(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Strike had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Strike.Value*)bytes;
            var into = had;
            into.a = v->a;
            into.b = v->b;
            into.point = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->point);
            into.normal = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->normal);
            into.speed = v->speed;
            return into;
        }

        internal static void Put8(in global::PurrNet.Cheetah.Game.Box3D.Strike value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.a;
            *(long*)(into + 8) = value.b;
            *(global::UnityEngine.Vector3*)(into + 16) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.point);
            *(global::UnityEngine.Vector3*)(into + 28) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.normal);
            *(float*)(into + 40) = value.speed;
        }

        internal static bool Same8(in global::PurrNet.Cheetah.Game.Box3D.Strike a, in global::PurrNet.Cheetah.Game.Box3D.Strike b)
        {
            if (!(a.a.Equals(b.a))) return false;
            if (!(a.b.Equals(b.b))) return false;
            if (!(a.point.Equals(b.point))) return false;
            if (!(a.normal.Equals(b.normal))) return false;
            if (!(a.speed.Equals(b.speed))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Found Read9(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Found had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Found.Value*)bytes;
            var into = had;
            into.body = v->body;
            into.shape = v->shape;
            into.point = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->point);
            into.normal = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->normal);
            into.fraction = v->fraction;
            return into;
        }

        internal static void Put9(in global::PurrNet.Cheetah.Game.Box3D.Found value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.body;
            *(long*)(into + 8) = value.shape;
            *(global::UnityEngine.Vector3*)(into + 16) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.point);
            *(global::UnityEngine.Vector3*)(into + 28) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.normal);
            *(float*)(into + 40) = value.fraction;
        }

        internal static bool Same9(in global::PurrNet.Cheetah.Game.Box3D.Found a, in global::PurrNet.Cheetah.Game.Box3D.Found b)
        {
            if (!(a.body.Equals(b.body))) return false;
            if (!(a.shape.Equals(b.shape))) return false;
            if (!(a.point.Equals(b.point))) return false;
            if (!(a.normal.Equals(b.normal))) return false;
            if (!(a.fraction.Equals(b.fraction))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Extent Read10(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Extent had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Extent.Value*)bytes;
            var into = had;
            into.low = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->low);
            into.high = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->high);
            return into;
        }

        internal static void Put10(in global::PurrNet.Cheetah.Game.Box3D.Extent value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.low);
            *(global::UnityEngine.Vector3*)(into + 12) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.high);
        }

        internal static bool Same10(in global::PurrNet.Cheetah.Game.Box3D.Extent a, in global::PurrNet.Cheetah.Game.Box3D.Extent b)
        {
            if (!(a.low.Equals(b.low))) return false;
            if (!(a.high.Equals(b.high))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Sensors Read11(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Sensors had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Sensors.Value*)bytes;
            var into = had;
            into.box = v->box;
            into.sphere = v->sphere;
            into.capsule = v->capsule;
            into.hull = v->hull;
            return into;
        }

        internal static void Put11(in global::PurrNet.Cheetah.Game.Box3D.Sensors value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.box;
            *(long*)(into + 8) = value.sphere;
            *(long*)(into + 16) = value.capsule;
            *(long*)(into + 24) = value.hull;
        }

        internal static bool Same11(in global::PurrNet.Cheetah.Game.Box3D.Sensors a, in global::PurrNet.Cheetah.Game.Box3D.Sensors b)
        {
            if (!(a.box.Equals(b.box))) return false;
            if (!(a.sphere.Equals(b.sphere))) return false;
            if (!(a.capsule.Equals(b.capsule))) return false;
            if (!(a.hull.Equals(b.hull))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Copy Read12(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Copy had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Copy.Value*)bytes;
            var into = had;
            into.body = v->body;
            into.tick = v->tick;
            return into;
        }

        internal static void Put12(in global::PurrNet.Cheetah.Game.Box3D.Copy value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.body;
            *(int*)(into + 8) = value.tick;
        }

        internal static bool Same12(in global::PurrNet.Cheetah.Game.Box3D.Copy a, in global::PurrNet.Cheetah.Game.Box3D.Copy b)
        {
            if (!(a.body.Equals(b.body))) return false;
            if (!(a.tick.Equals(b.tick))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.CopyPart Read13(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.CopyPart had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.CopyPart.Value*)bytes;
            var into = had;
            into.of = new global::PurrNet.Cheetah.Entity(v->of.birth, v->of.lineage);
            into.body = v->body;
            into.tick = v->tick;
            return into;
        }

        internal static void Put13(in global::PurrNet.Cheetah.Game.Box3D.CopyPart value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.of.birth, lineage = value.of.lineage };
            *(long*)(into + 16) = value.body;
            *(int*)(into + 24) = value.tick;
        }

        internal static bool Same13(in global::PurrNet.Cheetah.Game.Box3D.CopyPart a, in global::PurrNet.Cheetah.Game.Box3D.CopyPart b)
        {
            if (!(a.of == b.of)) return false;
            if (!(a.body.Equals(b.body))) return false;
            if (!(a.tick.Equals(b.tick))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Span Read14(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Span had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Span.Value*)bytes;
            var into = had;
            into.lo = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->lo);
            into.hi = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->hi);
            return into;
        }

        internal static void Put14(in global::PurrNet.Cheetah.Game.Box3D.Span value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.lo);
            *(global::UnityEngine.Vector3*)(into + 12) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.hi);
        }

        internal static bool Same14(in global::PurrNet.Cheetah.Game.Box3D.Span a, in global::PurrNet.Cheetah.Game.Box3D.Span b)
        {
            if (!(a.lo.Equals(b.lo))) return false;
            if (!(a.hi.Equals(b.hi))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Collider Read15(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Collider had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Collider.Value*)bytes;
            var into = had;
            into.body = v->body;
            into.shape = v->shape;
            into.entity = new global::PurrNet.Cheetah.Entity(v->entity.birth, v->entity.lineage);
            into.part = new global::PurrNet.Cheetah.Entity(v->part.birth, v->part.lineage);
            into.snaps = v->snaps;
            into.position = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->position);
            into.rotation = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Quaternion, global::Unity.Mathematics.quaternion>(v->rotation);
            into.points = global::PurrNet.Cheetah.Unity.PurrRead.Array<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(packet, runner, v->points, 8, (e0, p0, r0) => global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(e0), into.points);
            into.count = v->count;
            into.radius = v->radius;
            into.sensor = v->sensor;
            into.geometry = v->geometry;
            into.category = v->category;
            into.mask = v->mask;
            return into;
        }

        internal static void Put15(in global::PurrNet.Cheetah.Game.Box3D.Collider value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.body;
            *(long*)(into + 8) = value.shape;
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.entity.birth, lineage = value.entity.lineage };
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 32) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.part.birth, lineage = value.part.lineage };
            *(int*)(into + 48) = value.snaps;
            *(global::UnityEngine.Vector3*)(into + 52) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.position);
            *(global::UnityEngine.Quaternion*)(into + 64) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.quaternion, global::UnityEngine.Quaternion>(value.rotation);
            writer.Array<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.points, (into + 80), 8, (e0, w0) => { var x0 = default(global::UnityEngine.Vector3); *(global::UnityEngine.Vector3*)(byte*)&x0 = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(e0); return x0; });
            *(int*)(into + 176) = value.count;
            *(float*)(into + 180) = value.radius;
            *(bool*)(into + 184) = value.sensor;
            *(int*)(into + 188) = value.geometry;
            *(long*)(into + 192) = value.category;
            *(long*)(into + 200) = value.mask;
        }

        internal static bool Same15(in global::PurrNet.Cheetah.Game.Box3D.Collider a, in global::PurrNet.Cheetah.Game.Box3D.Collider b)
        {
            if (!(a.body.Equals(b.body))) return false;
            if (!(a.shape.Equals(b.shape))) return false;
            if (!(a.entity == b.entity)) return false;
            if (!(a.part == b.part)) return false;
            if (!(a.snaps.Equals(b.snaps))) return false;
            if (!(a.position.Equals(b.position))) return false;
            if (!(a.rotation.Equals(b.rotation))) return false;
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.Array(a.points, b.points, (x0, y0) => x0.Equals(y0)))) return false;
            if (!(a.count.Equals(b.count))) return false;
            if (!(a.radius.Equals(b.radius))) return false;
            if (!(a.sensor.Equals(b.sensor))) return false;
            if (!(a.geometry.Equals(b.geometry))) return false;
            if (!(a.category.Equals(b.category))) return false;
            if (!(a.mask.Equals(b.mask))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.HullGeometry Read16(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.HullGeometry had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry.Value*)bytes;
            var into = had;
            into.points = global::PurrNet.Cheetah.Unity.PurrRead.Array<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(packet, runner, v->points, 128, (e0, p0, r0) => global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(e0), into.points);
            into.planes = global::PurrNet.Cheetah.Unity.PurrRead.Array<global::UnityEngine.Vector4, global::Unity.Mathematics.float4>(packet, runner, v->planes, 128, (e0, p0, r0) => global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector4, global::Unity.Mathematics.float4>(e0), into.planes);
            into.count = v->count;
            into.faces = v->faces;
            return into;
        }

        internal static void Put16(in global::PurrNet.Cheetah.Game.Box3D.HullGeometry value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            writer.Array<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.points, (into + 0), 128, (e0, w0) => { var x0 = default(global::UnityEngine.Vector3); *(global::UnityEngine.Vector3*)(byte*)&x0 = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(e0); return x0; });
            writer.Array<global::Unity.Mathematics.float4, global::UnityEngine.Vector4>(value.planes, (into + 1536), 128, (e0, w0) => { var x0 = default(global::UnityEngine.Vector4); *(global::UnityEngine.Vector4*)(byte*)&x0 = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float4, global::UnityEngine.Vector4>(e0); return x0; });
            *(int*)(into + 3584) = value.count;
            *(int*)(into + 3588) = value.faces;
        }

        internal static bool Same16(in global::PurrNet.Cheetah.Game.Box3D.HullGeometry a, in global::PurrNet.Cheetah.Game.Box3D.HullGeometry b)
        {
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.Array(a.points, b.points, (x0, y0) => x0.Equals(y0)))) return false;
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.Array(a.planes, b.planes, (x0, y0) => x0.Equals(y0)))) return false;
            if (!(a.count.Equals(b.count))) return false;
            if (!(a.faces.Equals(b.faces))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.HistoryFrame Read17(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.HistoryFrame had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.HistoryFrame.Value*)bytes;
            var into = had;
            into.tick = v->tick;
            into.colliders = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box3D.Collider.Value, global::PurrNet.Cheetah.Game.Box3D.Collider>(packet, runner, v->colliders.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read15((byte*)&e0, p0, r0, h0), into.colliders);
            into.hulls = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry.Value, global::PurrNet.Cheetah.Game.Box3D.HullGeometry>(packet, runner, v->hulls.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read16((byte*)&e0, p0, r0, h0), into.hulls);
            return into;
        }

        internal static void Put17(in global::PurrNet.Cheetah.Game.Box3D.HistoryFrame value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(int*)(into + 0) = value.tick;
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 8) = writer.List<global::PurrNet.Cheetah.Game.Box3D.Collider, global::PurrNet.Cheetah.Authoring.Box3D.Collider.Value>(value.colliders, (e0, w0) => { var x0 = default(global::PurrNet.Cheetah.Authoring.Box3D.Collider.Value); global::PurrNet.Cheetah.Authoring.PurrGameData.Put15(e0, (byte*)&x0, w0); return x0; });
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 16) = writer.List<global::PurrNet.Cheetah.Game.Box3D.HullGeometry, global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry.Value>(value.hulls, (e0, w0) => { var x0 = default(global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry.Value); global::PurrNet.Cheetah.Authoring.PurrGameData.Put16(e0, (byte*)&x0, w0); return x0; });
        }

        internal static bool Same17(in global::PurrNet.Cheetah.Game.Box3D.HistoryFrame a, in global::PurrNet.Cheetah.Game.Box3D.HistoryFrame b)
        {
            if (!(a.tick.Equals(b.tick))) return false;
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.List(a.colliders, b.colliders, (x0, y0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Same15(x0, y0)))) return false;
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.List(a.hulls, b.hulls, (x0, y0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Same16(x0, y0)))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.SceneBounds Read18(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.SceneBounds had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.SceneBounds.Value*)bytes;
            var into = had;
            into.min = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->min);
            into.max = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->max);
            into.valid = v->valid;
            return into;
        }

        internal static void Put18(in global::PurrNet.Cheetah.Game.Box3D.SceneBounds value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.min);
            *(global::UnityEngine.Vector3*)(into + 12) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.max);
            *(bool*)(into + 24) = value.valid;
        }

        internal static bool Same18(in global::PurrNet.Cheetah.Game.Box3D.SceneBounds a, in global::PurrNet.Cheetah.Game.Box3D.SceneBounds b)
        {
            if (!(a.min.Equals(b.min))) return false;
            if (!(a.max.Equals(b.max))) return false;
            if (!(a.valid.Equals(b.valid))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.SceneNode Read19(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.SceneNode had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.SceneNode.Value*)bytes;
            var into = had;
            into.min = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->min);
            into.max = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->max);
            into.collider = v->collider;
            into.next = v->next;
            return into;
        }

        internal static void Put19(in global::PurrNet.Cheetah.Game.Box3D.SceneNode value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.min);
            *(global::UnityEngine.Vector3*)(into + 12) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.max);
            *(int*)(into + 24) = value.collider;
            *(int*)(into + 28) = value.next;
        }

        internal static bool Same19(in global::PurrNet.Cheetah.Game.Box3D.SceneNode a, in global::PurrNet.Cheetah.Game.Box3D.SceneNode b)
        {
            if (!(a.min.Equals(b.min))) return false;
            if (!(a.max.Equals(b.max))) return false;
            if (!(a.collider.Equals(b.collider))) return false;
            if (!(a.next.Equals(b.next))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Query Read20(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Query had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Query.Value*)bytes;
            var into = had;
            into.colliders = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box3D.Collider.Value, global::PurrNet.Cheetah.Game.Box3D.Collider>(packet, runner, v->colliders.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read15((byte*)&e0, p0, r0, h0), into.colliders);
            into.nodes = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box3D.SceneNode.Value, global::PurrNet.Cheetah.Game.Box3D.SceneNode>(packet, runner, v->nodes.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read19((byte*)&e0, p0, r0, h0), into.nodes);
            into.hulls = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry.Value, global::PurrNet.Cheetah.Game.Box3D.HullGeometry>(packet, runner, v->hulls.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read16((byte*)&e0, p0, r0, h0), into.hulls);
            return into;
        }

        internal static void Put20(in global::PurrNet.Cheetah.Game.Box3D.Query value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 0) = writer.List<global::PurrNet.Cheetah.Game.Box3D.Collider, global::PurrNet.Cheetah.Authoring.Box3D.Collider.Value>(value.colliders, (e0, w0) => { var x0 = default(global::PurrNet.Cheetah.Authoring.Box3D.Collider.Value); global::PurrNet.Cheetah.Authoring.PurrGameData.Put15(e0, (byte*)&x0, w0); return x0; });
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 8) = writer.List<global::PurrNet.Cheetah.Game.Box3D.SceneNode, global::PurrNet.Cheetah.Authoring.Box3D.SceneNode.Value>(value.nodes, (e0, w0) => { var x0 = default(global::PurrNet.Cheetah.Authoring.Box3D.SceneNode.Value); global::PurrNet.Cheetah.Authoring.PurrGameData.Put19(e0, (byte*)&x0, w0); return x0; });
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 16) = writer.List<global::PurrNet.Cheetah.Game.Box3D.HullGeometry, global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry.Value>(value.hulls, (e0, w0) => { var x0 = default(global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry.Value); global::PurrNet.Cheetah.Authoring.PurrGameData.Put16(e0, (byte*)&x0, w0); return x0; });
        }

        internal static bool Same20(in global::PurrNet.Cheetah.Game.Box3D.Query a, in global::PurrNet.Cheetah.Game.Box3D.Query b)
        {
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.List(a.colliders, b.colliders, (x0, y0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Same15(x0, y0)))) return false;
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.List(a.nodes, b.nodes, (x0, y0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Same19(x0, y0)))) return false;
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.List(a.hulls, b.hulls, (x0, y0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Same16(x0, y0)))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.SceneHit Read21(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.SceneHit had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.SceneHit.Value*)bytes;
            var into = had;
            into.shape = v->shape;
            into.hit = global::PurrNet.Cheetah.Authoring.PurrGameData.Read2((byte*)&v->hit, packet, runner, into.hit);
            return into;
        }

        internal static void Put21(in global::PurrNet.Cheetah.Game.Box3D.SceneHit value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.shape;
            global::PurrNet.Cheetah.Authoring.PurrGameData.Put2(value.hit, (into + 8), writer);
        }

        internal static bool Same21(in global::PurrNet.Cheetah.Game.Box3D.SceneHit a, in global::PurrNet.Cheetah.Game.Box3D.SceneHit b)
        {
            if (!(a.shape.Equals(b.shape))) return false;
            if (!(global::PurrNet.Cheetah.Authoring.PurrGameData.Same2(a.hit, b.hit))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.SceneLeaf Read22(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.SceneLeaf had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.SceneLeaf.Value*)bytes;
            var into = had;
            into.bounds = global::PurrNet.Cheetah.Authoring.PurrGameData.Read18((byte*)&v->bounds, packet, runner, into.bounds);
            into.collider = v->collider;
            into.key = v->key;
            return into;
        }

        internal static void Put22(in global::PurrNet.Cheetah.Game.Box3D.SceneLeaf value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            global::PurrNet.Cheetah.Authoring.PurrGameData.Put18(value.bounds, (into + 0), writer);
            *(int*)(into + 28) = value.collider;
            *(float*)(into + 32) = value.key;
        }

        internal static bool Same22(in global::PurrNet.Cheetah.Game.Box3D.SceneLeaf a, in global::PurrNet.Cheetah.Game.Box3D.SceneLeaf b)
        {
            if (!(global::PurrNet.Cheetah.Authoring.PurrGameData.Same18(a.bounds, b.bounds))) return false;
            if (!(a.collider.Equals(b.collider))) return false;
            if (!(a.key.Equals(b.key))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.SceneBranch Read23(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.SceneBranch had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.SceneBranch.Value*)bytes;
            var into = had;
            into.first = v->first;
            into.count = v->count;
            return into;
        }

        internal static void Put23(in global::PurrNet.Cheetah.Game.Box3D.SceneBranch value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(int*)(into + 0) = value.first;
            *(int*)(into + 4) = value.count;
        }

        internal static bool Same23(in global::PurrNet.Cheetah.Game.Box3D.SceneBranch a, in global::PurrNet.Cheetah.Game.Box3D.SceneBranch b)
        {
            if (!(a.first.Equals(b.first))) return false;
            if (!(a.count.Equals(b.count))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.JointMeasure Read24(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.JointMeasure had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.JointMeasure.Value*)bytes;
            var into = had;
            into.force = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->force);
            into.torque = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->torque);
            into.solved = v->solved;
            return into;
        }

        internal static void Put24(in global::PurrNet.Cheetah.Game.Box3D.JointMeasure value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.force);
            *(global::UnityEngine.Vector3*)(into + 12) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.torque);
            *(bool*)(into + 24) = value.solved;
        }

        internal static bool Same24(in global::PurrNet.Cheetah.Game.Box3D.JointMeasure a, in global::PurrNet.Cheetah.Game.Box3D.JointMeasure b)
        {
            if (!(a.force.Equals(b.force))) return false;
            if (!(a.torque.Equals(b.torque))) return false;
            if (!(a.solved.Equals(b.solved))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.KeptFilter Read25(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.KeptFilter had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.KeptFilter.Value*)bytes;
            var into = had;
            into.category = v->category;
            into.mask = v->mask;
            into.group = v->group;
            return into;
        }

        internal static void Put25(in global::PurrNet.Cheetah.Game.Box3D.KeptFilter value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.category;
            *(long*)(into + 8) = value.mask;
            *(int*)(into + 16) = value.group;
        }

        internal static bool Same25(in global::PurrNet.Cheetah.Game.Box3D.KeptFilter a, in global::PurrNet.Cheetah.Game.Box3D.KeptFilter b)
        {
            if (!(a.category.Equals(b.category))) return false;
            if (!(a.mask.Equals(b.mask))) return false;
            if (!(a.group.Equals(b.group))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Moved Read26(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Moved had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Moved.Value*)bytes;
            var into = had;
            into.position = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->position);
            into.flags = v->flags;
            return into;
        }

        internal static void Put26(in global::PurrNet.Cheetah.Game.Box3D.Moved value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.position);
            *(int*)(into + 12) = value.flags;
        }

        internal static bool Same26(in global::PurrNet.Cheetah.Game.Box3D.Moved a, in global::PurrNet.Cheetah.Game.Box3D.Moved b)
        {
            if (!(a.position.Equals(b.position))) return false;
            if (!(a.flags.Equals(b.flags))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.WheelFriction Read27(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.WheelFriction had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.WheelFriction.Value*)bytes;
            var into = had;
            into.extremumSlip = v->extremumSlip;
            into.extremumValue = v->extremumValue;
            into.asymptoteSlip = v->asymptoteSlip;
            into.asymptoteValue = v->asymptoteValue;
            into.stiffness = v->stiffness;
            return into;
        }

        internal static void Put27(in global::PurrNet.Cheetah.Game.Box3D.WheelFriction value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(float*)(into + 0) = value.extremumSlip;
            *(float*)(into + 4) = value.extremumValue;
            *(float*)(into + 8) = value.asymptoteSlip;
            *(float*)(into + 12) = value.asymptoteValue;
            *(float*)(into + 16) = value.stiffness;
        }

        internal static bool Same27(in global::PurrNet.Cheetah.Game.Box3D.WheelFriction a, in global::PurrNet.Cheetah.Game.Box3D.WheelFriction b)
        {
            if (!(a.extremumSlip.Equals(b.extremumSlip))) return false;
            if (!(a.extremumValue.Equals(b.extremumValue))) return false;
            if (!(a.asymptoteSlip.Equals(b.asymptoteSlip))) return false;
            if (!(a.asymptoteValue.Equals(b.asymptoteValue))) return false;
            if (!(a.stiffness.Equals(b.stiffness))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.WheelTurn Read28(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.WheelTurn had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.WheelTurn.Value*)bytes;
            var into = had;
            into.angle = v->angle;
            into.by = v->by;
            return into;
        }

        internal static void Put28(in global::PurrNet.Cheetah.Game.Box3D.WheelTurn value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(float*)(into + 0) = value.angle;
            *(float*)(into + 4) = value.by;
        }

        internal static bool Same28(in global::PurrNet.Cheetah.Game.Box3D.WheelTurn a, in global::PurrNet.Cheetah.Game.Box3D.WheelTurn b)
        {
            if (!(a.angle.Equals(b.angle))) return false;
            if (!(a.by.Equals(b.by))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.WheelGround Read29(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.WheelGround had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.WheelGround.Value*)bytes;
            var into = had;
            into.entity = new global::PurrNet.Cheetah.Entity(v->entity.birth, v->entity.lineage);
            into.part = new global::PurrNet.Cheetah.Entity(v->part.birth, v->part.lineage);
            into.point = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->point);
            into.normal = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->normal);
            into.forward = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->forward);
            into.sideways = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->sideways);
            into.force = v->force;
            into.forwardSlip = v->forwardSlip;
            into.sidewaysSlip = v->sidewaysSlip;
            return into;
        }

        internal static void Put29(in global::PurrNet.Cheetah.Game.Box3D.WheelGround value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.entity.birth, lineage = value.entity.lineage };
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.part.birth, lineage = value.part.lineage };
            *(global::UnityEngine.Vector3*)(into + 32) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.point);
            *(global::UnityEngine.Vector3*)(into + 44) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.normal);
            *(global::UnityEngine.Vector3*)(into + 56) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.forward);
            *(global::UnityEngine.Vector3*)(into + 68) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.sideways);
            *(float*)(into + 80) = value.force;
            *(float*)(into + 84) = value.forwardSlip;
            *(float*)(into + 88) = value.sidewaysSlip;
        }

        internal static bool Same29(in global::PurrNet.Cheetah.Game.Box3D.WheelGround a, in global::PurrNet.Cheetah.Game.Box3D.WheelGround b)
        {
            if (!(a.entity == b.entity)) return false;
            if (!(a.part == b.part)) return false;
            if (!(a.point.Equals(b.point))) return false;
            if (!(a.normal.Equals(b.normal))) return false;
            if (!(a.forward.Equals(b.forward))) return false;
            if (!(a.sideways.Equals(b.sideways))) return false;
            if (!(a.force.Equals(b.force))) return false;
            if (!(a.forwardSlip.Equals(b.forwardSlip))) return false;
            if (!(a.sidewaysSlip.Equals(b.sidewaysSlip))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.CarStep Read30(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.CarStep had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.CarStep.Value*)bytes;
            var into = had;
            into.push = v->push;
            into.stop = v->stop;
            into.angle = v->angle;
            return into;
        }

        internal static void Put30(in global::PurrNet.Cheetah.Game.Box3D.CarStep value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(float*)(into + 0) = value.push;
            *(float*)(into + 4) = value.stop;
            *(float*)(into + 8) = value.angle;
        }

        internal static bool Same30(in global::PurrNet.Cheetah.Game.Box3D.CarStep a, in global::PurrNet.Cheetah.Game.Box3D.CarStep b)
        {
            if (!(a.push.Equals(b.push))) return false;
            if (!(a.stop.Equals(b.stop))) return false;
            if (!(a.angle.Equals(b.angle))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.CarWheels Read31(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.CarWheels had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.CarWheels.Value*)bytes;
            var into = had;
            into.drive = v->drive;
            into.handbrake = v->handbrake;
            into.count = v->count;
            into.pushing = v->pushing;
            into.ahead = v->ahead;
            into.behind = v->behind;
            into.forward = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->forward);
            into.down = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->down);
            into.leaning = v->leaning;
            into.grounded = v->grounded;
            into.moving = v->moving;
            into.step = global::PurrNet.Cheetah.Authoring.PurrGameData.Read30((byte*)&v->step, packet, runner, into.step);
            into.locked = v->locked;
            return into;
        }

        internal static void Put31(in global::PurrNet.Cheetah.Game.Box3D.CarWheels value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Game.Box3D.CarDrive*)(into + 0) = (global::PurrNet.Cheetah.Game.Box3D.CarDrive)value.drive;
            *(bool*)(into + 4) = value.handbrake;
            *(int*)(into + 8) = value.count;
            *(int*)(into + 12) = value.pushing;
            *(float*)(into + 16) = value.ahead;
            *(float*)(into + 20) = value.behind;
            *(global::UnityEngine.Vector3*)(into + 24) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.forward);
            *(global::UnityEngine.Vector3*)(into + 36) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float3, global::UnityEngine.Vector3>(value.down);
            *(float*)(into + 48) = value.leaning;
            *(bool*)(into + 52) = value.grounded;
            *(bool*)(into + 53) = value.moving;
            global::PurrNet.Cheetah.Authoring.PurrGameData.Put30(value.step, (into + 56), writer);
            *(float*)(into + 68) = value.locked;
        }

        internal static bool Same31(in global::PurrNet.Cheetah.Game.Box3D.CarWheels a, in global::PurrNet.Cheetah.Game.Box3D.CarWheels b)
        {
            if (!(a.drive == b.drive)) return false;
            if (!(a.handbrake.Equals(b.handbrake))) return false;
            if (!(a.count.Equals(b.count))) return false;
            if (!(a.pushing.Equals(b.pushing))) return false;
            if (!(a.ahead.Equals(b.ahead))) return false;
            if (!(a.behind.Equals(b.behind))) return false;
            if (!(a.forward.Equals(b.forward))) return false;
            if (!(a.down.Equals(b.down))) return false;
            if (!(a.leaning.Equals(b.leaning))) return false;
            if (!(a.grounded.Equals(b.grounded))) return false;
            if (!(a.moving.Equals(b.moving))) return false;
            if (!(global::PurrNet.Cheetah.Authoring.PurrGameData.Same30(a.step, b.step))) return false;
            if (!(a.locked.Equals(b.locked))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Body Read32(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Body had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Body.Value*)bytes;
            var into = had;
            into.id = v->id;
            into.type = v->type;
            into.position = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->position);
            into.rotation = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Quaternion, global::Unity.Mathematics.quaternion>(v->rotation);
            into.velocity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->velocity);
            into.angularVelocity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->angularVelocity);
            into.impulse = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->impulse);
            into.angularImpulse = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->angularImpulse);
            into.gravityScale = v->gravityScale;
            into.linearDamping = v->linearDamping;
            into.angularDamping = v->angularDamping;
            into.stepPosition = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->stepPosition);
            into.stepRotation = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Quaternion, global::Unity.Mathematics.quaternion>(v->stepRotation);
            into.stepVelocity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->stepVelocity);
            into.stepAngularVelocity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->stepAngularVelocity);
            into.bullet = v->bullet;
            into.stepBullet = v->stepBullet;
            into.asleep = v->asleep;
            into.stepAsleep = v->stepAsleep;
            into.stepType = v->stepType;
            into.stepGravityScale = v->stepGravityScale;
            into.stepLinearDamping = v->stepLinearDamping;
            into.stepAngularDamping = v->stepAngularDamping;
            into.rewind = v->rewind;
            into.settingsApplied = v->settingsApplied;
            into.automaticCenterOfMass = v->automaticCenterOfMass;
            into.weighed = v->weighed;
            into.mass = v->mass;
            into.centerOfMass = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->centerOfMass);
            into.stepSleepTime = v->stepSleepTime;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Box Read33(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Box had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Box.Value*)bytes;
            var into = had;
            into.size = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->size);
            into.offset = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->offset);
            into.rotation = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Quaternion, global::Unity.Mathematics.quaternion>(v->rotation);
            into.density = v->density;
            into.friction = v->friction;
            into.bounce = v->bounce;
            into.sensor = v->sensor;
            into.off = v->off;
            into.cache = v->cache;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Sphere Read34(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Sphere had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Sphere.Value*)bytes;
            var into = had;
            into.radius = v->radius;
            into.offset = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->offset);
            into.density = v->density;
            into.friction = v->friction;
            into.bounce = v->bounce;
            into.sensor = v->sensor;
            into.off = v->off;
            into.cache = v->cache;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Capsule Read35(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Capsule had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Capsule.Value*)bytes;
            var into = had;
            into.radius = v->radius;
            into.height = v->height;
            into.offset = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->offset);
            into.rotation = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Quaternion, global::Unity.Mathematics.quaternion>(v->rotation);
            into.density = v->density;
            into.friction = v->friction;
            into.bounce = v->bounce;
            into.sensor = v->sensor;
            into.off = v->off;
            into.cache = v->cache;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.BodySettings Read36(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.BodySettings had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.BodySettings.Value*)bytes;
            var into = had;
            into.force = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->force);
            into.torque = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->torque);
            into.sleepSpeed = v->sleepSpeed;
            into.safetyFactor = v->safetyFactor;
            into.enabled = v->enabled;
            into.sleeping = v->sleeping;
            into.lockPositionX = v->lockPositionX;
            into.lockPositionY = v->lockPositionY;
            into.lockPositionZ = v->lockPositionZ;
            into.lockRotationX = v->lockRotationX;
            into.lockRotationY = v->lockRotationY;
            into.lockRotationZ = v->lockRotationZ;
            into.fastRotation = v->fastRotation;
            into.contactRecycling = v->contactRecycling;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Off Read37(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Off had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Off.Value*)bytes;
            var into = had;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.CollisionFilter Read38(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.CollisionFilter had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.CollisionFilter.Value*)bytes;
            var into = had;
            into.category = v->category;
            into.mask = v->mask;
            into.group = v->group;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.FiltersAsBody Read39(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.FiltersAsBody had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.FiltersAsBody.Value*)bytes;
            var into = had;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.MeshCollider Read40(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.MeshCollider had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Box3DMeshCollider.Value*)bytes;
            var into = had;
            into.vertices = global::PurrNet.Cheetah.Unity.PurrRead.List<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(packet, runner, v->vertices.handle, (e0, p0, r0) => global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(e0), into.vertices);
            into.indices = global::PurrNet.Cheetah.Unity.PurrRead.List<int, int>(packet, runner, v->indices.handle, (e0, p0, r0) => e0, into.indices);
            into.baked = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v->baked.handle, (e0, p0, r0) => e0, into.baked);
            into.scale = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->scale);
            into.offset = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->offset);
            into.rotation = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Quaternion, global::Unity.Mathematics.quaternion>(v->rotation);
            into.moveScale = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->moveScale);
            into.friction = v->friction;
            into.bounce = v->bounce;
            into.off = v->off;
            into.cache = v->cache;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.HullCollider Read41(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.HullCollider had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.HullCollider.Value*)bytes;
            var into = had;
            into.vertices = global::PurrNet.Cheetah.Unity.PurrRead.List<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(packet, runner, v->vertices.handle, (e0, p0, r0) => global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(e0), into.vertices);
            into.baked = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v->baked.handle, (e0, p0, r0) => e0, into.baked);
            into.scale = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->scale);
            into.offset = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->offset);
            into.rotation = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Quaternion, global::Unity.Mathematics.quaternion>(v->rotation);
            into.moveScale = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->moveScale);
            into.moveRotation = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Quaternion, global::Unity.Mathematics.quaternion>(v->moveRotation);
            into.moveOffset = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->moveOffset);
            into.density = v->density;
            into.friction = v->friction;
            into.bounce = v->bounce;
            into.sensor = v->sensor;
            into.off = v->off;
            into.cache = v->cache;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.HeightFieldCollider Read42(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.HeightFieldCollider had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.HeightFieldCollider.Value*)bytes;
            var into = had;
            into.heights = global::PurrNet.Cheetah.Unity.PurrRead.List<float, float>(packet, runner, v->heights.handle, (e0, p0, r0) => e0, into.heights);
            into.holes = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v->holes.handle, (e0, p0, r0) => e0, into.holes);
            into.baked = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v->baked.handle, (e0, p0, r0) => e0, into.baked);
            into.columns = v->columns;
            into.rows = v->rows;
            into.scale = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->scale);
            into.minimumHeight = v->minimumHeight;
            into.maximumHeight = v->maximumHeight;
            into.friction = v->friction;
            into.bounce = v->bounce;
            into.off = v->off;
            into.cache = v->cache;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Part Read43(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Part had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Part.Value*)bytes;
            var into = had;
            into.of = new global::PurrNet.Cheetah.Entity(v->of.birth, v->of.lineage);
            into.box = v->box;
            into.sphere = v->sphere;
            into.capsule = v->capsule;
            into.mesh = v->mesh;
            into.hull = v->hull;
            into.heightField = v->heightField;
            into.body = v->body;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Joint Read44(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Joint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Box3DJoint.Value*)bytes;
            var into = had;
            into.a = new global::PurrNet.Cheetah.Entity(v->a.birth, v->a.lineage);
            into.b = new global::PurrNet.Cheetah.Entity(v->b.birth, v->b.lineage);
            into.anchorA = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->anchorA);
            into.anchorB = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->anchorB);
            into.rotationA = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Quaternion, global::Unity.Mathematics.quaternion>(v->rotationA);
            into.rotationB = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Quaternion, global::Unity.Mathematics.quaternion>(v->rotationB);
            into.constraintHertz = v->constraintHertz;
            into.constraintDampingRatio = v->constraintDampingRatio;
            into.enabled = v->enabled;
            into.collideConnected = v->collideConnected;
            into.id = v->id;
            into.force = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->force);
            into.torque = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->torque);
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.DistanceJoint Read45(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.DistanceJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.DistanceJoint.Value*)bytes;
            var into = had;
            into.length = v->length;
            into.lowerSpringForce = v->lowerSpringForce;
            into.upperSpringForce = v->upperSpringForce;
            into.hertz = v->hertz;
            into.dampingRatio = v->dampingRatio;
            into.minLength = v->minLength;
            into.maxLength = v->maxLength;
            into.maxMotorForce = v->maxMotorForce;
            into.motorSpeed = v->motorSpeed;
            into.enableSpring = v->enableSpring;
            into.enableLimit = v->enableLimit;
            into.enableMotor = v->enableMotor;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.MotorJoint Read46(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.MotorJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.MotorJoint.Value*)bytes;
            var into = had;
            into.linearVelocity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->linearVelocity);
            into.angularVelocity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->angularVelocity);
            into.maxVelocityForce = v->maxVelocityForce;
            into.maxVelocityTorque = v->maxVelocityTorque;
            into.linearHertz = v->linearHertz;
            into.linearDampingRatio = v->linearDampingRatio;
            into.maxSpringForce = v->maxSpringForce;
            into.angularHertz = v->angularHertz;
            into.angularDampingRatio = v->angularDampingRatio;
            into.maxSpringTorque = v->maxSpringTorque;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.FilterJoint Read47(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.FilterJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.FilterJoint.Value*)bytes;
            var into = had;
            into.enabled = v->enabled;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.ParallelJoint Read48(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.ParallelJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.ParallelJoint.Value*)bytes;
            var into = had;
            into.hertz = v->hertz;
            into.dampingRatio = v->dampingRatio;
            into.maxTorque = v->maxTorque;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.PrismaticJoint Read49(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.PrismaticJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.PrismaticJoint.Value*)bytes;
            var into = had;
            into.hertz = v->hertz;
            into.dampingRatio = v->dampingRatio;
            into.targetTranslation = v->targetTranslation;
            into.lowerTranslation = v->lowerTranslation;
            into.upperTranslation = v->upperTranslation;
            into.maxMotorForce = v->maxMotorForce;
            into.motorSpeed = v->motorSpeed;
            into.enableSpring = v->enableSpring;
            into.enableLimit = v->enableLimit;
            into.enableMotor = v->enableMotor;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.RevoluteJoint Read50(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.RevoluteJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.RevoluteJoint.Value*)bytes;
            var into = had;
            into.targetAngle = v->targetAngle;
            into.hertz = v->hertz;
            into.dampingRatio = v->dampingRatio;
            into.lowerAngle = v->lowerAngle;
            into.upperAngle = v->upperAngle;
            into.maxMotorTorque = v->maxMotorTorque;
            into.motorSpeed = v->motorSpeed;
            into.enableSpring = v->enableSpring;
            into.enableLimit = v->enableLimit;
            into.enableMotor = v->enableMotor;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.SphericalJoint Read51(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.SphericalJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.SphericalJoint.Value*)bytes;
            var into = had;
            into.hertz = v->hertz;
            into.dampingRatio = v->dampingRatio;
            into.targetRotation = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Quaternion, global::Unity.Mathematics.quaternion>(v->targetRotation);
            into.coneAngle = v->coneAngle;
            into.lowerTwistAngle = v->lowerTwistAngle;
            into.upperTwistAngle = v->upperTwistAngle;
            into.maxMotorTorque = v->maxMotorTorque;
            into.motorVelocity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->motorVelocity);
            into.enableSpring = v->enableSpring;
            into.enableConeLimit = v->enableConeLimit;
            into.enableTwistLimit = v->enableTwistLimit;
            into.enableMotor = v->enableMotor;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.WeldJoint Read52(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.WeldJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.WeldJoint.Value*)bytes;
            var into = had;
            into.linearHertz = v->linearHertz;
            into.angularHertz = v->angularHertz;
            into.linearDampingRatio = v->linearDampingRatio;
            into.angularDampingRatio = v->angularDampingRatio;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.JointDrive Read53(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.JointDrive had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.JointDrive.Value*)bytes;
            var into = had;
            into.stiffness = v->stiffness;
            into.damping = v->damping;
            into.maxForce = v->maxForce;
            into.twistStiffness = v->twistStiffness;
            into.twistDamping = v->twistDamping;
            into.twistMaxForce = v->twistMaxForce;
            into.speed = v->speed;
            into.velocity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->velocity);
            into.acceleration = v->acceleration;
            into.forceLimit = v->forceLimit;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.WheelJoint Read54(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.WheelJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.WheelJoint.Value*)bytes;
            var into = had;
            into.suspensionHertz = v->suspensionHertz;
            into.suspensionDampingRatio = v->suspensionDampingRatio;
            into.lowerSuspensionLimit = v->lowerSuspensionLimit;
            into.upperSuspensionLimit = v->upperSuspensionLimit;
            into.maxSpinTorque = v->maxSpinTorque;
            into.spinSpeed = v->spinSpeed;
            into.steeringHertz = v->steeringHertz;
            into.steeringDampingRatio = v->steeringDampingRatio;
            into.targetSteeringAngle = v->targetSteeringAngle;
            into.maxSteeringTorque = v->maxSteeringTorque;
            into.lowerSteeringLimit = v->lowerSteeringLimit;
            into.upperSteeringLimit = v->upperSteeringLimit;
            into.enableSuspensionSpring = v->enableSuspensionSpring;
            into.enableSuspensionLimit = v->enableSuspensionLimit;
            into.enableSpinMotor = v->enableSpinMotor;
            into.enableSteering = v->enableSteering;
            into.enableSteeringLimit = v->enableSteeringLimit;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Measured Read55(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Measured had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Measured.Value*)bytes;
            var into = had;
            into.breakForce = v->breakForce;
            into.breakTorque = v->breakTorque;
            into.force = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->force);
            into.torque = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->torque);
            into.joint = v->joint;
            into.steps = v->steps;
            into.own = v->own;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Target Read56(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Target had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Target.Value*)bytes;
            var into = had;
            into.position = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->position);
            into.rotation = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Quaternion, global::Unity.Mathematics.quaternion>(v->rotation);
            into.moves = v->moves;
            into.turns = v->turns;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.ColliderOnly Read57(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.ColliderOnly had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.ColliderOnly.Value*)bytes;
            var into = had;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.CharacterController Read58(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.CharacterController had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Box3DCharacterController.Value*)bytes;
            var into = had;
            into.slopeLimit = v->slopeLimit;
            into.stepOffset = v->stepOffset;
            into.skinWidth = v->skinWidth;
            into.minMoveDistance = v->minMoveDistance;
            into.scale = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->scale);
            into.velocity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->velocity);
            into.collisionFlags = v->collisionFlags;
            into.enabled = v->enabled;
            into.detectCollisions = v->detectCollisions;
            into.fallSpeed = v->fallSpeed;
            into.apart = v->apart;
            into.kept = global::PurrNet.Cheetah.Authoring.PurrGameData.Read25((byte*)&v->kept, packet, runner, into.kept);
            into.body = v->body;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.PartOff Read59(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.PartOff had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.PartOff.Value*)bytes;
            var into = had;
            into.shapes = v->shapes;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Wheel Read60(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Wheel had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Wheel.Value*)bytes;
            var into = had;
            into.center = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->center);
            into.rotation = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Quaternion, global::Unity.Mathematics.quaternion>(v->rotation);
            into.radius = v->radius;
            into.mass = v->mass;
            into.dampingRate = v->dampingRate;
            into.suspensionDistance = v->suspensionDistance;
            into.forceAppPointDistance = v->forceAppPointDistance;
            into.spring = v->spring;
            into.damper = v->damper;
            into.targetPosition = v->targetPosition;
            into.forwardFriction = global::PurrNet.Cheetah.Authoring.PurrGameData.Read27((byte*)&v->forwardFriction, packet, runner, into.forwardFriction);
            into.sidewaysFriction = global::PurrNet.Cheetah.Authoring.PurrGameData.Read27((byte*)&v->sidewaysFriction, packet, runner, into.sidewaysFriction);
            into.ownSprungMass = v->ownSprungMass;
            into.substepSpeed = v->substepSpeed;
            into.substepsBelow = v->substepsBelow;
            into.substepsAbove = v->substepsAbove;
            into.motorTorque = v->motorTorque;
            into.brakeTorque = v->brakeTorque;
            into.steerAngle = v->steerAngle;
            into.category = v->category;
            into.mask = v->mask;
            into.enabled = v->enabled;
            into.expansionLimited = v->expansionLimited;
            into.asks = v->asks;
            into.off = v->off;
            into.tire = v->tire;
            into.rebound = v->rebound;
            into.mostForce = v->mostForce;
            into.sidewaysGrip = v->sidewaysGrip;
            into.turned = global::PurrNet.Cheetah.Authoring.PurrGameData.Read28((byte*)&v->turned, packet, runner, into.turned);
            into.settled = v->settled;
            into.groundBody = v->groundBody;
            into.groundShape = v->groundShape;
            into.grounded = v->grounded;
            into.rolled = v->rolled;
            into.holds = v->holds;
            into.spin = v->spin;
            into.compression = v->compression;
            into.sprungMass = v->sprungMass;
            into.forwardStill = v->forwardStill;
            into.sidewaysStill = v->sidewaysStill;
            into.forwardHold = v->forwardHold;
            into.sidewaysHold = v->sidewaysHold;
            into.point = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->point);
            into.normal = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->normal);
            into.forward = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->forward);
            into.force = v->force;
            into.forwardSlip = v->forwardSlip;
            into.sidewaysSlip = v->sidewaysSlip;
            into.ground = new global::PurrNet.Cheetah.Entity(v->ground.birth, v->ground.lineage);
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.WheelOff Read61(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.WheelOff had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.WheelOff.Value*)bytes;
            var into = had;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Car Read62(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Car had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Car.Value*)bytes;
            var into = had;
            into.throttle = v->throttle;
            into.steer = v->steer;
            into.brake = v->brake;
            into.handbrake = v->handbrake;
            into.drive = v->drive;
            into.topSpeed = v->topSpeed;
            into.reverseSpeed = v->reverseSpeed;
            into.acceleration = v->acceleration;
            into.brakeForce = v->brakeForce;
            into.steerAngle = v->steerAngle;
            into.steerAngleAtTopSpeed = v->steerAngleAtTopSpeed;
            into.steerSpeed = v->steerSpeed;
            into.antiRoll = v->antiRoll;
            into.downforce = v->downforce;
            into.speed = v->speed;
            into.steered = v->steered;
            into.meter = v->meter;
            into.rightHanded = v->rightHanded;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box3D.Physics Read63(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box3D.Physics had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box3D.Physics.Value*)bytes;
            var into = had;
            into.gravity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->gravity);
            into.substeps = v->substeps;
            into.contactStiffness = v->contactStiffness;
            into.contactDamping = v->contactDamping;
            into.contactSpeed = v->contactSpeed;
            into.bounceSpeed = v->bounceSpeed;
            into.hitSpeed = v->hitSpeed;
            into.sleeping = v->sleeping;
            into.bodies = v->bodies;
            into.shapes = v->shapes;
            into.stamp = v->stamp;
            into.moved = v->moved;
            into.gone = global::PurrNet.Cheetah.Unity.PurrRead.List<long, long>(packet, runner, v->gone.handle, (e0, p0, r0) => e0, into.gone);
            into.owners = global::PurrNet.Cheetah.Unity.PurrRead.Map<long, global::PurrNet.Cheetah.Unity.PurrEntityId, long, global::PurrNet.Cheetah.Entity>(packet, runner, v->owners.handle, (k0, p0, r0) => k0, (e0, p0, r0) => new global::PurrNet.Cheetah.Entity(e0.birth, e0.lineage), into.owners);
            into.goneShapes = global::PurrNet.Cheetah.Unity.PurrRead.List<long, long>(packet, runner, v->goneShapes.handle, (e0, p0, r0) => e0, into.goneShapes);
            into.parts = global::PurrNet.Cheetah.Unity.PurrRead.Map<long, global::PurrNet.Cheetah.Unity.PurrEntityId, long, global::PurrNet.Cheetah.Entity>(packet, runner, v->parts.handle, (k0, p0, r0) => k0, (e0, p0, r0) => new global::PurrNet.Cheetah.Entity(e0.birth, e0.lineage), into.parts);
            into.sensors = global::PurrNet.Cheetah.Unity.PurrRead.Map<global::PurrNet.Cheetah.Unity.PurrEntityId, global::PurrNet.Cheetah.Authoring.Box3D.Sensors.Value, global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box3D.Sensors>(packet, runner, v->sensors.handle, (k0, p0, r0, hk0) => new global::PurrNet.Cheetah.Entity(k0.birth, k0.lineage), (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read11((byte*)&e0, p0, r0, h0), into.sensors);
            into.joints = global::PurrNet.Cheetah.Unity.PurrRead.Map<long, global::PurrNet.Cheetah.Unity.PurrEntityId, long, global::PurrNet.Cheetah.Entity>(packet, runner, v->joints.handle, (k0, p0, r0) => k0, (e0, p0, r0) => new global::PurrNet.Cheetah.Entity(e0.birth, e0.lineage), into.joints);
            into.historyDt = v->historyDt;
            into.historyLimit = v->historyLimit;
            into.historyTick = v->historyTick;
            into.selected = global::PurrNet.Cheetah.Unity.PurrRead.Map<long, bool, long, bool>(packet, runner, v->selected.handle, (k0, p0, r0) => k0, (e0, p0, r0) => e0, into.selected);
            into.pending = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box3D.Collider.Value, global::PurrNet.Cheetah.Game.Box3D.Collider>(packet, runner, v->pending.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read15((byte*)&e0, p0, r0, h0), into.pending);
            into.history = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box3D.HistoryFrame.Value, global::PurrNet.Cheetah.Game.Box3D.HistoryFrame>(packet, runner, v->history.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read17((byte*)&e0, p0, r0, h0), into.history);
            into.colliders = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box3D.ShapeRecord.Value, global::PurrNet.Cheetah.Game.Box3D.ShapeRecord>(packet, runner, v->colliders.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read3((byte*)&e0, p0, r0, h0), into.colliders);
            into.colliderIndex = global::PurrNet.Cheetah.Unity.PurrRead.Map<global::PurrNet.Cheetah.Unity.PurrEntityId, global::PurrNet.Cheetah.Authoring.Box3D.ShapeSlots.Value, global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box3D.ShapeSlots>(packet, runner, v->colliderIndex.handle, (k0, p0, r0, hk0) => new global::PurrNet.Cheetah.Entity(k0.birth, k0.lineage), (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read4((byte*)&e0, p0, r0, h0), into.colliderIndex);
            into.freeColliders = global::PurrNet.Cheetah.Unity.PurrRead.List<int, int>(packet, runner, v->freeColliders.handle, (e0, p0, r0) => e0, into.freeColliders);
            into.pendingHulls = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry.Value, global::PurrNet.Cheetah.Game.Box3D.HullGeometry>(packet, runner, v->pendingHulls.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read16((byte*)&e0, p0, r0, h0), into.pendingHulls);
            into.topology = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v->topology.handle, (e0, p0, r0) => e0, into.topology);
            into.topologyChanged = v->topologyChanged;
            into.shardMoves = v->shardMoves;
            into.copies = global::PurrNet.Cheetah.Unity.PurrRead.Map<global::PurrNet.Cheetah.Unity.PurrEntityId, global::PurrNet.Cheetah.Authoring.Box3D.Copy.Value, global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box3D.Copy>(packet, runner, v->copies.handle, (k0, p0, r0, hk0) => new global::PurrNet.Cheetah.Entity(k0.birth, k0.lineage), (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read12((byte*)&e0, p0, r0, h0), into.copies);
            into.copyOf = global::PurrNet.Cheetah.Unity.PurrRead.Map<long, global::PurrNet.Cheetah.Unity.PurrEntityId, long, global::PurrNet.Cheetah.Entity>(packet, runner, v->copyOf.handle, (k0, p0, r0) => k0, (e0, p0, r0) => new global::PurrNet.Cheetah.Entity(e0.birth, e0.lineage), into.copyOf);
            into.copiedParts = global::PurrNet.Cheetah.Unity.PurrRead.Map<global::PurrNet.Cheetah.Unity.PurrEntityId, global::PurrNet.Cheetah.Authoring.Box3D.CopyPart.Value, global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box3D.CopyPart>(packet, runner, v->copiedParts.handle, (k0, p0, r0, hk0) => new global::PurrNet.Cheetah.Entity(k0.birth, k0.lineage), (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read13((byte*)&e0, p0, r0, h0), into.copiedParts);
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.SceneLoads.Scenes Read64(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.SceneLoads.Scenes had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.SceneLoads.Scenes.Value*)bytes;
            var into = had;
            into.current = v->current;
            into.loadedAt = v->loadedAt;
            into.loaded = global::PurrNet.Cheetah.Unity.PurrRead.Map<int, global::PurrNet.Cheetah.Unity.PurrEntityId, int, global::PurrNet.Cheetah.Entity>(packet, runner, v->loaded.handle, (k0, p0, r0) => k0, (e0, p0, r0) => new global::PurrNet.Cheetah.Entity(e0.birth, e0.lineage), into.loaded);
            into.starter = global::PurrNet.Cheetah.Unity.PurrConvert.Player(v->starter, runner);
            into.started = v->started;
            return into;
        }

    }
}
