// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
[assembly: global::UnityEngine.Scripting.AlwaysLinkAssembly]
namespace PurrNet.Cheetah.Game
{
    // What this game's C# was made from: a game of other types isn't read by it.
    public static class PurrGameSchema
    {
        public static string Hash => "A143AAB404850347";
        public const string Game = "";
        public static readonly string[] Scenes = {  };
        public static readonly string[] Prefabs = {  };
    }

    // The game's components, singletons and events as the package's classes, for the runner to read their values into
    static unsafe class PurrGameTypes
    {
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Register()
        {
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Owner", typeof(global::PurrNet.Cheetah.Authoring.Owner));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Body", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Body));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Box", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Box));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Sphere", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Sphere));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Capsule", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Capsule));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.BodySettings", typeof(global::PurrNet.Cheetah.Authoring.Box3D.BodySettings));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Off", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Off));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.CollisionFilter", typeof(global::PurrNet.Cheetah.Authoring.Box3D.CollisionFilter));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.FiltersAsBody", typeof(global::PurrNet.Cheetah.Authoring.Box3D.FiltersAsBody));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.MeshCollider", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Box3DMeshCollider));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.HullCollider", typeof(global::PurrNet.Cheetah.Authoring.Box3D.HullCollider));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.HeightFieldCollider", typeof(global::PurrNet.Cheetah.Authoring.Box3D.HeightFieldCollider));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Part", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Part));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Joint", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Box3DJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.DistanceJoint", typeof(global::PurrNet.Cheetah.Authoring.Box3D.DistanceJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.MotorJoint", typeof(global::PurrNet.Cheetah.Authoring.Box3D.MotorJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.FilterJoint", typeof(global::PurrNet.Cheetah.Authoring.Box3D.FilterJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.ParallelJoint", typeof(global::PurrNet.Cheetah.Authoring.Box3D.ParallelJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.PrismaticJoint", typeof(global::PurrNet.Cheetah.Authoring.Box3D.PrismaticJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.RevoluteJoint", typeof(global::PurrNet.Cheetah.Authoring.Box3D.RevoluteJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.SphericalJoint", typeof(global::PurrNet.Cheetah.Authoring.Box3D.SphericalJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.WeldJoint", typeof(global::PurrNet.Cheetah.Authoring.Box3D.WeldJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.JointDrive", typeof(global::PurrNet.Cheetah.Authoring.Box3D.JointDrive));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.WheelJoint", typeof(global::PurrNet.Cheetah.Authoring.Box3D.WheelJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Measured", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Measured));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Target", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Target));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.ColliderOnly", typeof(global::PurrNet.Cheetah.Authoring.Box3D.ColliderOnly));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.CharacterController", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Box3DCharacterController));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.PartOff", typeof(global::PurrNet.Cheetah.Authoring.Box3D.PartOff));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Wheel", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Wheel));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.WheelOff", typeof(global::PurrNet.Cheetah.Authoring.Box3D.WheelOff));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Car", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Car));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.LeftAt", typeof(global::PurrNet.Cheetah.Authoring.Box3D.LeftAt));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "purr_far", typeof(global::PurrNet.Cheetah.Authoring.purr_far));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Time", typeof(global::PurrNet.Cheetah.Authoring.Time), () => new global::PurrNet.Cheetah.Authoring.Time());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Physics", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Physics), () => new global::PurrNet.Cheetah.Authoring.Box3D.Physics());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "SceneLoads.Scenes", typeof(global::PurrNet.Cheetah.Authoring.SceneLoads.Scenes), () => new global::PurrNet.Cheetah.Authoring.SceneLoads.Scenes());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "PurrEmbedPlayers", typeof(global::PurrNet.Cheetah.Authoring.PurrEmbedPlayers), () => new global::PurrNet.Cheetah.Authoring.PurrEmbedPlayers());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Touched", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Touched), () => new global::PurrNet.Cheetah.Authoring.Box3D.Touched());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Parted", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Parted), () => new global::PurrNet.Cheetah.Authoring.Box3D.Parted());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.Hit", typeof(global::PurrNet.Cheetah.Authoring.Box3D.Hit), () => new global::PurrNet.Cheetah.Authoring.Box3D.Hit());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box3D.JointBroke", typeof(global::PurrNet.Cheetah.Authoring.Box3D.JointBroke), () => new global::PurrNet.Cheetah.Authoring.Box3D.JointBroke());
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.TouchPoint>("Box3D.TouchPoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read0);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.QueryFilter>("Box3D.QueryFilter", global::PurrNet.Cheetah.Authoring.PurrGameData.Read1);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.RayHit>("Box3D.RayHit", global::PurrNet.Cheetah.Authoring.PurrGameData.Read2);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.ShapeRecord>("Box3D.ShapeRecord", global::PurrNet.Cheetah.Authoring.PurrGameData.Read3);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.ShapeSlots>("Box3D.ShapeSlots", global::PurrNet.Cheetah.Authoring.PurrGameData.Read4);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.ShapeChange>("Box3D.ShapeChange", global::PurrNet.Cheetah.Authoring.PurrGameData.Read5);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Contact>("Box3D.Contact", global::PurrNet.Cheetah.Authoring.PurrGameData.Read6);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Contacted>("Box3D.Contacted", global::PurrNet.Cheetah.Authoring.PurrGameData.Read7);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Strike>("Box3D.Strike", global::PurrNet.Cheetah.Authoring.PurrGameData.Read8);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Found>("Box3D.Found", global::PurrNet.Cheetah.Authoring.PurrGameData.Read9);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Extent>("Box3D.Extent", global::PurrNet.Cheetah.Authoring.PurrGameData.Read10);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Sensors>("Box3D.Sensors", global::PurrNet.Cheetah.Authoring.PurrGameData.Read11);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Copy>("Box3D.Copy", global::PurrNet.Cheetah.Authoring.PurrGameData.Read12);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.CopyPart>("Box3D.CopyPart", global::PurrNet.Cheetah.Authoring.PurrGameData.Read13);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Span>("Box3D.Span", global::PurrNet.Cheetah.Authoring.PurrGameData.Read14);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Collider>("Box3D.Collider", global::PurrNet.Cheetah.Authoring.PurrGameData.Read15);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.HullGeometry>("Box3D.HullGeometry", global::PurrNet.Cheetah.Authoring.PurrGameData.Read16);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.HistoryFrame>("Box3D.HistoryFrame", global::PurrNet.Cheetah.Authoring.PurrGameData.Read17);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.SceneBounds>("Box3D.SceneBounds", global::PurrNet.Cheetah.Authoring.PurrGameData.Read18);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.SceneNode>("Box3D.SceneNode", global::PurrNet.Cheetah.Authoring.PurrGameData.Read19);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Query>("Box3D.Query", global::PurrNet.Cheetah.Authoring.PurrGameData.Read20);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.SceneHit>("Box3D.SceneHit", global::PurrNet.Cheetah.Authoring.PurrGameData.Read21);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.SceneLeaf>("Box3D.SceneLeaf", global::PurrNet.Cheetah.Authoring.PurrGameData.Read22);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.SceneBranch>("Box3D.SceneBranch", global::PurrNet.Cheetah.Authoring.PurrGameData.Read23);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.JointMeasure>("Box3D.JointMeasure", global::PurrNet.Cheetah.Authoring.PurrGameData.Read24);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.KeptFilter>("Box3D.KeptFilter", global::PurrNet.Cheetah.Authoring.PurrGameData.Read25);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Moved>("Box3D.Moved", global::PurrNet.Cheetah.Authoring.PurrGameData.Read26);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.WheelFriction>("Box3D.WheelFriction", global::PurrNet.Cheetah.Authoring.PurrGameData.Read27);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.WheelTurn>("Box3D.WheelTurn", global::PurrNet.Cheetah.Authoring.PurrGameData.Read28);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.WheelGround>("Box3D.WheelGround", global::PurrNet.Cheetah.Authoring.PurrGameData.Read29);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.CarStep>("Box3D.CarStep", global::PurrNet.Cheetah.Authoring.PurrGameData.Read30);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.CarWheels>("Box3D.CarWheels", global::PurrNet.Cheetah.Authoring.PurrGameData.Read31);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Body>("Box3D.Body", global::PurrNet.Cheetah.Authoring.PurrGameData.Read32);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Box>("Box3D.Box", global::PurrNet.Cheetah.Authoring.PurrGameData.Read33);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Sphere>("Box3D.Sphere", global::PurrNet.Cheetah.Authoring.PurrGameData.Read34);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Capsule>("Box3D.Capsule", global::PurrNet.Cheetah.Authoring.PurrGameData.Read35);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.BodySettings>("Box3D.BodySettings", global::PurrNet.Cheetah.Authoring.PurrGameData.Read36);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Off>("Box3D.Off", global::PurrNet.Cheetah.Authoring.PurrGameData.Read37);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.CollisionFilter>("Box3D.CollisionFilter", global::PurrNet.Cheetah.Authoring.PurrGameData.Read38);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.FiltersAsBody>("Box3D.FiltersAsBody", global::PurrNet.Cheetah.Authoring.PurrGameData.Read39);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.MeshCollider>("Box3D.MeshCollider", global::PurrNet.Cheetah.Authoring.PurrGameData.Read40);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.HullCollider>("Box3D.HullCollider", global::PurrNet.Cheetah.Authoring.PurrGameData.Read41);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.HeightFieldCollider>("Box3D.HeightFieldCollider", global::PurrNet.Cheetah.Authoring.PurrGameData.Read42);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Part>("Box3D.Part", global::PurrNet.Cheetah.Authoring.PurrGameData.Read43);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Joint>("Box3D.Joint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read44);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.DistanceJoint>("Box3D.DistanceJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read45);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.MotorJoint>("Box3D.MotorJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read46);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.FilterJoint>("Box3D.FilterJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read47);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.ParallelJoint>("Box3D.ParallelJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read48);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.PrismaticJoint>("Box3D.PrismaticJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read49);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.RevoluteJoint>("Box3D.RevoluteJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read50);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.SphericalJoint>("Box3D.SphericalJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read51);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.WeldJoint>("Box3D.WeldJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read52);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.JointDrive>("Box3D.JointDrive", global::PurrNet.Cheetah.Authoring.PurrGameData.Read53);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.WheelJoint>("Box3D.WheelJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read54);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Measured>("Box3D.Measured", global::PurrNet.Cheetah.Authoring.PurrGameData.Read55);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Target>("Box3D.Target", global::PurrNet.Cheetah.Authoring.PurrGameData.Read56);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.ColliderOnly>("Box3D.ColliderOnly", global::PurrNet.Cheetah.Authoring.PurrGameData.Read57);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.CharacterController>("Box3D.CharacterController", global::PurrNet.Cheetah.Authoring.PurrGameData.Read58);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.PartOff>("Box3D.PartOff", global::PurrNet.Cheetah.Authoring.PurrGameData.Read59);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Wheel>("Box3D.Wheel", global::PurrNet.Cheetah.Authoring.PurrGameData.Read60);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.WheelOff>("Box3D.WheelOff", global::PurrNet.Cheetah.Authoring.PurrGameData.Read61);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Car>("Box3D.Car", global::PurrNet.Cheetah.Authoring.PurrGameData.Read62);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box3D.Physics>("Box3D.Physics", global::PurrNet.Cheetah.Authoring.PurrGameData.Read63);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.SceneLoads.Scenes>("SceneLoads.Scenes", global::PurrNet.Cheetah.Authoring.PurrGameData.Read64);
        }
    }
}
namespace PurrNet.Cheetah.Game
{
    public enum Prediction : int
    {
        Rollback = 0,
        Delay = 1,
        Owned = 2,
    }
}
namespace PurrNet.Cheetah.Game
{
    public enum LateJoiners : int
    {
        Checked = 0,
        AlwaysChecked = 1,
        NeverChecked = 2,
    }
}
namespace PurrNet.Cheetah.Game
{
    public enum IOError : int
    {
        None = 0,
        NotFound = 1,
        AlreadyExists = 2,
        AccessDenied = 3,
        InvalidPath = 4,
        NotDirectory = 5,
        DirectoryNotEmpty = 6,
        OutOfSpace = 7,
        StorageUnavailable = 8,
        InvalidData = 9,
        Failed = 10,
    }
}
namespace PurrNet.Cheetah.Game
{
    public enum SessionState : int
    {
        Offline = 0,
        Connecting = 1,
        Connected = 2,
    }
}
namespace PurrNet.Cheetah.Game
{
    public enum DisconnectReason : int
    {
        Left = 0,
        TimedOut = 1,
        WrongBuild = 2,
        ServerLeft = 3,
        Failed = 4,
        Ended = 5,
        Kicked = 6,
        Banned = 7,
        Full = 8,
        Closed = 9,
        Denied = 10,
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// Where the package's systems are in a tick: all of them are one stage, in
    /// the order of their explicit stage offsets. A system of a game's that has to write
    /// into this tick's step says so with [Before(PhysicsStages.Step)]: it then
    /// runs before any of these, so what it writes into a body is what this tick
    /// steps from. Any other runs after them, as a package's files compile before
    /// the game's, and what it writes is the next tick's: but for the ones written
    /// above a system that's before the stage, which the default order then has
    /// before it too. [After(PhysicsStages.Step)] holds a system after.
    /// A [Tick] system, which a front end writes of a developer's method, needs
    /// neither: the components below that say [Before(PhysicsStages.Step)] put one
    /// that changes them before the step, as Physics puts one that asks for it.
    /// <para>Purr's enum Box3D.PhysicsStages, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public enum PhysicsStages : int
    {
        Step = 0,
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// <para>Purr's enum Box3D.BodyType, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public enum BodyType : int
    {
        Static = 0,
        Kinematic = 1,
        Dynamic = 2,
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// How a wheel holds the ground: a tire that slips to grip, Unity's, or one that's Firm, Bullet's raycast vehicle's
    /// <para>Purr's enum Box3D.WheelTire, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public enum WheelTire : int
    {
        /// <summary>How a wheel holds the ground: a tire that slips to grip, Unity's, or one that's Firm, Bullet's raycast vehicle's</summary>
        Slips = 0,
        /// <summary>How a wheel holds the ground: a tire that slips to grip, Unity's, or one that's Firm, Bullet's raycast vehicle's</summary>
        Firm = 1,
    }
}
namespace PurrNet.Cheetah.Game.Box3D
{
    /// <summary>
    /// Which of a car's wheels its engine turns
    /// <para>Purr's enum Box3D.CarDrive, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public enum CarDrive : int
    {
        /// <summary>Which of a car's wheels its engine turns</summary>
        Rear = 0,
        /// <summary>Which of a car's wheels its engine turns</summary>
        Front = 1,
        /// <summary>Which of a car's wheels its engine turns</summary>
        All = 2,
    }
}
namespace PurrNet.Cheetah.Game
{
    public enum Prefab : int
    {
        no_prefab = 0,
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct ViewTime, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct ViewTime
    {
        public int tick;
        public float alpha;
        public bool valid;

        public static ViewTime From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, ViewTime had = default)
        {
            var s = had;
            s.tick = v.tick;
            s.alpha = v.alpha;
            s.valid = v.valid;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.tick = tick;
            v.alpha = alpha;
            v.valid = valid;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(int*)(into + 0) = this.tick;
            *(float*)(into + 4) = this.alpha;
            *(bool*)(into + 8) = this.valid;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct ViewTime, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("ViewTime")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 12)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int tick;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float alpha;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public bool valid;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct Vertex, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct Vertex
    {
        public global::UnityEngine.Vector2 position;
        public global::UnityEngine.Vector2 uv;
        public global::UnityEngine.Color color;

        public static Vertex From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Vertex had = default)
        {
            var s = had;
            s.position = v.position;
            s.uv = v.uv;
            s.color = v.color;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.position = position;
            v.uv = uv;
            v.color = color;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector2*)(into + 0) = this.position;
            *(global::UnityEngine.Vector2*)(into + 8) = this.uv;
            *(global::UnityEngine.Color*)(into + 16) = this.color;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Vertex, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Vertex")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 32)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector2 position;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::UnityEngine.Vector2 uv;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::UnityEngine.Color color;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct Vertex3, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct Vertex3
    {
        public global::UnityEngine.Vector3 position;
        public global::UnityEngine.Vector2 uv;
        public global::UnityEngine.Color color;

        public static Vertex3 From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Vertex3 had = default)
        {
            var s = had;
            s.position = v.position;
            s.uv = v.uv;
            s.color = v.color;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.position = position;
            v.uv = uv;
            v.color = color;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = this.position;
            *(global::UnityEngine.Vector2*)(into + 12) = this.uv;
            *(global::UnityEngine.Color*)(into + 20) = this.color;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Vertex3, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Vertex3")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 36)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 position;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Vector2 uv;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public global::UnityEngine.Color color;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.TouchPoint, as Unity code has it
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
    [global::System.Serializable]
    public unsafe partial struct TouchPoint
    {
        public global::UnityEngine.GameObject other;
        public global::UnityEngine.GameObject part;
        public global::UnityEngine.GameObject otherPart;
        public global::UnityEngine.Vector3 point;
        public global::UnityEngine.Vector3 normal;
        public float separation;
        public float impulse;

        public static TouchPoint From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, TouchPoint had = default)
        {
            var s = had;
            s.other = runner.GameObjectOf(v.other);
            s.part = runner.GameObjectOf(v.part);
            s.otherPart = runner.GameObjectOf(v.otherPart);
            s.point = v.point;
            s.normal = v.normal;
            s.separation = v.separation;
            s.impulse = v.impulse;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.other = writer.Entity(other);
            v.part = writer.Entity(part);
            v.otherPart = writer.Entity(otherPart);
            v.point = point;
            v.normal = normal;
            v.separation = separation;
            v.impulse = impulse;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.other != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.other);
            if (this.part != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = writer.Entity(this.part);
            if (this.otherPart != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 32) = writer.Entity(this.otherPart);
            *(global::UnityEngine.Vector3*)(into + 48) = this.point;
            *(global::UnityEngine.Vector3*)(into + 60) = this.normal;
            *(float*)(into + 72) = this.separation;
            *(float*)(into + 76) = this.impulse;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.TouchPoint, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.TouchPoint")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 80)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId other;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::PurrNet.Cheetah.Unity.PurrEntityId otherPart;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public global::UnityEngine.Vector3 point;
            [global::System.Runtime.InteropServices.FieldOffset(60)] public global::UnityEngine.Vector3 normal;
            [global::System.Runtime.InteropServices.FieldOffset(72)] public float separation;
            [global::System.Runtime.InteropServices.FieldOffset(76)] public float impulse;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.QueryFilter, as Unity code has it
    /// <summary>
    /// What a ray or a shape that's cast met first: the body's entity, the part
    /// its shape is on (the entity itself, for a shape of its own), where, the
    /// shape's surface there, and how far along the way from 0 to 1.
    /// <para>Purr's struct Box3D.QueryFilter, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct QueryFilter
    {
        /// <summary>-1, every category, asks nothing of a shape's own mask</summary>
        public long category;
        public long mask;

        public static QueryFilter From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, QueryFilter had = default)
        {
            var s = had;
            s.category = v.category;
            s.mask = v.mask;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.category = category;
            v.mask = mask;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.category;
            *(long*)(into + 8) = this.mask;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.QueryFilter, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.QueryFilter")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 16)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long category;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long mask;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.RayHit, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box3D.RayHit, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct RayHit
    {
        public global::UnityEngine.GameObject entity;
        public global::UnityEngine.GameObject part;
        public global::UnityEngine.Vector3 point;
        public global::UnityEngine.Vector3 normal;
        public float fraction;

        public static RayHit From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, RayHit had = default)
        {
            var s = had;
            s.entity = runner.GameObjectOf(v.entity);
            s.part = runner.GameObjectOf(v.part);
            s.point = v.point;
            s.normal = v.normal;
            s.fraction = v.fraction;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.entity = writer.Entity(entity);
            v.part = writer.Entity(part);
            v.point = point;
            v.normal = normal;
            v.fraction = fraction;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.entity != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.entity);
            if (this.part != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = writer.Entity(this.part);
            *(global::UnityEngine.Vector3*)(into + 32) = this.point;
            *(global::UnityEngine.Vector3*)(into + 44) = this.normal;
            *(float*)(into + 56) = this.fraction;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.RayHit, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.RayHit")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 64)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId entity;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::UnityEngine.Vector3 point;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public global::UnityEngine.Vector3 normal;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public float fraction;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.ShapeRecord, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box3D.ShapeRecord, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct ShapeRecord
    {
        public global::UnityEngine.GameObject owner;
        public long body;
        public long shape;
        public global::System.Collections.Generic.List<byte> source;
        public int kind;

        public static ShapeRecord From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, ShapeRecord had = default)
        {
            var s = had;
            s.owner = runner.GameObjectOf(v.owner);
            s.body = v.body;
            s.shape = v.shape;
            s.source = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v.source.handle, (e0, p0, r0) => e0, s.source);
            s.kind = v.kind;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.owner = writer.Entity(owner);
            v.body = body;
            v.shape = shape;
            v.source = writer.List(source);
            v.kind = kind;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.owner != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.owner);
            *(long*)(into + 16) = this.body;
            *(long*)(into + 24) = this.shape;
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 32) = writer.List(this.source);
            *(int*)(into + 40) = this.kind;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.ShapeRecord, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.ShapeRecord")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 48)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId owner;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public long body;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public long shape;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::PurrNet.Cheetah.Unity.PurrList source;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public int kind;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.ShapeSlots, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box3D.ShapeSlots, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct ShapeSlots
    {
        public int box;
        public int sphere;
        public int capsule;
        public int mesh;
        public int hull;
        public int heightField;

        public static ShapeSlots From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, ShapeSlots had = default)
        {
            var s = had;
            s.box = v.box;
            s.sphere = v.sphere;
            s.capsule = v.capsule;
            s.mesh = v.mesh;
            s.hull = v.hull;
            s.heightField = v.heightField;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.box = box;
            v.sphere = sphere;
            v.capsule = capsule;
            v.mesh = mesh;
            v.hull = hull;
            v.heightField = heightField;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(int*)(into + 0) = this.box;
            *(int*)(into + 4) = this.sphere;
            *(int*)(into + 8) = this.capsule;
            *(int*)(into + 12) = this.mesh;
            *(int*)(into + 16) = this.hull;
            *(int*)(into + 20) = this.heightField;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.ShapeSlots, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.ShapeSlots")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int box;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public int sphere;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public int capsule;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public int mesh;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public int hull;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public int heightField;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.ShapeChange, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box3D.ShapeChange, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct ShapeChange
    {
        public global::UnityEngine.GameObject owner;
        public long body;
        public long before;
        public long after;
        public int kind;
        public bool sensor;

        public static ShapeChange From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, ShapeChange had = default)
        {
            var s = had;
            s.owner = runner.GameObjectOf(v.owner);
            s.body = v.body;
            s.before = v.before;
            s.after = v.after;
            s.kind = v.kind;
            s.sensor = v.sensor;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.owner = writer.Entity(owner);
            v.body = body;
            v.before = before;
            v.after = after;
            v.kind = kind;
            v.sensor = sensor;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.owner != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.owner);
            *(long*)(into + 16) = this.body;
            *(long*)(into + 24) = this.before;
            *(long*)(into + 32) = this.after;
            *(int*)(into + 40) = this.kind;
            *(bool*)(into + 44) = this.sensor;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.ShapeChange, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.ShapeChange")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 48)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId owner;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public long body;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public long before;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public long after;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public int kind;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public bool sensor;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.Contact, as Unity code has it
    /// <summary>
    /// The package's own: what its systems and its questions pass to C and back
    /// <para>Purr's struct Box3D.Contact, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Contact
    {
        public long a;
        public long b;
        public long shapeA;
        public long shapeB;
        public bool began;
        public bool sensor;

        public static Contact From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Contact had = default)
        {
            var s = had;
            s.a = v.a;
            s.b = v.b;
            s.shapeA = v.shapeA;
            s.shapeB = v.shapeB;
            s.began = v.began;
            s.sensor = v.sensor;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.a = a;
            v.b = b;
            v.shapeA = shapeA;
            v.shapeB = shapeB;
            v.began = began;
            v.sensor = sensor;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.a;
            *(long*)(into + 8) = this.b;
            *(long*)(into + 16) = this.shapeA;
            *(long*)(into + 24) = this.shapeB;
            *(bool*)(into + 32) = this.began;
            *(bool*)(into + 33) = this.sensor;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.Contact, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Contact")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 40)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long a;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long b;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public long shapeA;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public long shapeB;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public bool began;
            [global::System.Runtime.InteropServices.FieldOffset(33)] public bool sensor;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.Contacted, as Unity code has it
    /// <summary>
    /// A point where a body touches another, as C gives it (b3t_contacts)
    /// <para>Purr's struct Box3D.Contacted, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Contacted
    {
        public long other;
        public long shape;
        public long otherShape;
        public global::UnityEngine.Vector3 point;
        public global::UnityEngine.Vector3 normal;
        public float separation;
        public float impulse;

        public static Contacted From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Contacted had = default)
        {
            var s = had;
            s.other = v.other;
            s.shape = v.shape;
            s.otherShape = v.otherShape;
            s.point = v.point;
            s.normal = v.normal;
            s.separation = v.separation;
            s.impulse = v.impulse;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.other = other;
            v.shape = shape;
            v.otherShape = otherShape;
            v.point = point;
            v.normal = normal;
            v.separation = separation;
            v.impulse = impulse;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.other;
            *(long*)(into + 8) = this.shape;
            *(long*)(into + 16) = this.otherShape;
            *(global::UnityEngine.Vector3*)(into + 24) = this.point;
            *(global::UnityEngine.Vector3*)(into + 36) = this.normal;
            *(float*)(into + 48) = this.separation;
            *(float*)(into + 52) = this.impulse;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.Contacted, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Contacted")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 56)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long other;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long shape;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public long otherShape;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public global::UnityEngine.Vector3 point;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public global::UnityEngine.Vector3 normal;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public float separation;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public float impulse;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.Strike, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box3D.Strike, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Strike
    {
        public long a;
        public long b;
        public global::UnityEngine.Vector3 point;
        public global::UnityEngine.Vector3 normal;
        public float speed;

        public static Strike From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Strike had = default)
        {
            var s = had;
            s.a = v.a;
            s.b = v.b;
            s.point = v.point;
            s.normal = v.normal;
            s.speed = v.speed;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.a = a;
            v.b = b;
            v.point = point;
            v.normal = normal;
            v.speed = speed;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.a;
            *(long*)(into + 8) = this.b;
            *(global::UnityEngine.Vector3*)(into + 16) = this.point;
            *(global::UnityEngine.Vector3*)(into + 28) = this.normal;
            *(float*)(into + 40) = this.speed;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.Strike, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Strike")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 48)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long a;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long b;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::UnityEngine.Vector3 point;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public global::UnityEngine.Vector3 normal;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public float speed;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.Found, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box3D.Found, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Found
    {
        public long body;
        public long shape;
        public global::UnityEngine.Vector3 point;
        public global::UnityEngine.Vector3 normal;
        public float fraction;

        public static Found From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Found had = default)
        {
            var s = had;
            s.body = v.body;
            s.shape = v.shape;
            s.point = v.point;
            s.normal = v.normal;
            s.fraction = v.fraction;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.body = body;
            v.shape = shape;
            v.point = point;
            v.normal = normal;
            v.fraction = fraction;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.body;
            *(long*)(into + 8) = this.shape;
            *(global::UnityEngine.Vector3*)(into + 16) = this.point;
            *(global::UnityEngine.Vector3*)(into + 28) = this.normal;
            *(float*)(into + 40) = this.fraction;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.Found, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Found")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 48)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long body;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long shape;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::UnityEngine.Vector3 point;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public global::UnityEngine.Vector3 normal;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public float fraction;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.Extent, as Unity code has it
    /// <summary>
    /// A box along the world's axes, from its lowest corner to its highest
    /// <para>Purr's struct Box3D.Extent, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Extent
    {
        public global::UnityEngine.Vector3 low;
        public global::UnityEngine.Vector3 high;

        public static Extent From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Extent had = default)
        {
            var s = had;
            s.low = v.low;
            s.high = v.high;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.low = low;
            v.high = high;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = this.low;
            *(global::UnityEngine.Vector3*)(into + 12) = this.high;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.Extent, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Extent")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 low;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Vector3 high;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.Sensors, as Unity code has it
    /// <summary>
    /// An entity's sensors: Box3D's handle to each of its shapes that is one
    /// <para>Purr's struct Box3D.Sensors, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Sensors
    {
        public long box;
        public long sphere;
        public long capsule;
        public long hull;

        public static Sensors From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Sensors had = default)
        {
            var s = had;
            s.box = v.box;
            s.sphere = v.sphere;
            s.capsule = v.capsule;
            s.hull = v.hull;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.box = box;
            v.sphere = sphere;
            v.capsule = capsule;
            v.hull = hull;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.box;
            *(long*)(into + 8) = this.sphere;
            *(long*)(into + 16) = this.capsule;
            *(long*)(into + 24) = this.hull;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.Sensors, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Sensors")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 32)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long box;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long sphere;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public long capsule;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public long hull;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.Copy, as Unity code has it
    /// <summary>
    /// A copy of another shard's body near this one's border, and when it was last seen
    /// <para>Purr's struct Box3D.Copy, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Copy
    {
        public long body;
        public int tick;

        public static Copy From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Copy had = default)
        {
            var s = had;
            s.body = v.body;
            s.tick = v.tick;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.body = body;
            v.tick = tick;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.body;
            *(int*)(into + 8) = this.tick;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.Copy, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Copy")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 16)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long body;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public int tick;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.CopyPart, as Unity code has it
    /// <summary>
    /// ...and a part whose shapes are on a copy, and when it was last seen
    /// <para>Purr's struct Box3D.CopyPart, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct CopyPart
    {
        public global::UnityEngine.GameObject of;
        public long body;
        public int tick;

        public static CopyPart From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, CopyPart had = default)
        {
            var s = had;
            s.of = runner.GameObjectOf(v.of);
            s.body = v.body;
            s.tick = v.tick;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.of = writer.Entity(of);
            v.body = body;
            v.tick = tick;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.of != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.of);
            *(long*)(into + 16) = this.body;
            *(int*)(into + 24) = this.tick;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.CopyPart, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.CopyPart")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 32)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId of;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public long body;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public int tick;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.Span, as Unity code has it
    /// <summary>
    /// The box a body's shapes cover, by Box's handle
    /// <para>Purr's struct Box3D.Span, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Span
    {
        public global::UnityEngine.Vector3 lo;
        public global::UnityEngine.Vector3 hi;

        public static Span From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Span had = default)
        {
            var s = had;
            s.lo = v.lo;
            s.hi = v.hi;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.lo = lo;
            v.hi = hi;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = this.lo;
            *(global::UnityEngine.Vector3*)(into + 12) = this.hi;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.Span, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Span")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 lo;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Vector3 hi;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.Collider, as Unity code has it
    /// <summary>
    /// Immutable geometry records: local shape points and the body's pose.
    /// <para>Purr's struct Box3D.Collider, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Collider
    {
        public long body;
        public long shape;
        public global::UnityEngine.GameObject entity;
        public global::UnityEngine.GameObject part;
        public int snaps;
        public global::UnityEngine.Vector3 position;
        public global::UnityEngine.Quaternion rotation;
        public global::UnityEngine.Vector3[] points;
        public int count;
        public float radius;
        public bool sensor;
        /// <summary>One-based index in the accompanying hull geometry list; -1 for a mesh or a terrain, which Box3D's world answers for</summary>
        public int geometry;
        public long category;
        public long mask;

        public static Collider From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Collider had = default)
        {
            var s = had;
            s.body = v.body;
            s.shape = v.shape;
            s.entity = runner.GameObjectOf(v.entity);
            s.part = runner.GameObjectOf(v.part);
            s.snaps = v.snaps;
            s.position = v.position;
            s.rotation = v.rotation;
            s.points = global::PurrNet.Cheetah.Unity.PurrRead.Array<global::UnityEngine.Vector3, global::UnityEngine.Vector3>(packet, runner, v.points, 8, (e0, p0, r0) => e0, s.points);
            s.count = v.count;
            s.radius = v.radius;
            s.sensor = v.sensor;
            s.geometry = v.geometry;
            s.category = v.category;
            s.mask = v.mask;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.body = body;
            v.shape = shape;
            v.entity = writer.Entity(entity);
            v.part = writer.Entity(part);
            v.snaps = snaps;
            v.position = position;
            v.rotation = rotation;
            v.count = count;
            v.radius = radius;
            v.sensor = sensor;
            v.geometry = geometry;
            v.category = category;
            v.mask = mask;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.body;
            *(long*)(into + 8) = this.shape;
            if (this.entity != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = writer.Entity(this.entity);
            if (this.part != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 32) = writer.Entity(this.part);
            *(int*)(into + 48) = this.snaps;
            *(global::UnityEngine.Vector3*)(into + 52) = this.position;
            *(global::UnityEngine.Quaternion*)(into + 64) = this.rotation;
            writer.Array<global::UnityEngine.Vector3, global::UnityEngine.Vector3>(this.points, (into + 80), 8, (e0, w0) => e0);
            *(int*)(into + 176) = this.count;
            *(float*)(into + 180) = this.radius;
            *(bool*)(into + 184) = this.sensor;
            *(int*)(into + 188) = this.geometry;
            *(long*)(into + 192) = this.category;
            *(long*)(into + 200) = this.mask;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.Collider, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Collider")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 208)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long body;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long shape;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId entity;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public int snaps;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public global::UnityEngine.Vector3 position;
            [global::System.Runtime.InteropServices.FieldOffset(64)] public global::UnityEngine.Quaternion rotation;
            [global::System.Runtime.InteropServices.FieldOffset(80)] public fixed byte points[96]; // float3[8]: its bytes
            [global::System.Runtime.InteropServices.FieldOffset(176)] public int count;
            [global::System.Runtime.InteropServices.FieldOffset(180)] public float radius;
            [global::System.Runtime.InteropServices.FieldOffset(184)] public bool sensor;
            [global::System.Runtime.InteropServices.FieldOffset(188)] public int geometry;
            [global::System.Runtime.InteropServices.FieldOffset(192)] public long category;
            [global::System.Runtime.InteropServices.FieldOffset(200)] public long mask;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.HullGeometry, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box3D.HullGeometry, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct HullGeometry
    {
        public global::UnityEngine.Vector3[] points;
        public global::UnityEngine.Vector4[] planes;
        public int count;
        public int faces;

        public static HullGeometry From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, HullGeometry had = default)
        {
            var s = had;
            s.points = global::PurrNet.Cheetah.Unity.PurrRead.Array<global::UnityEngine.Vector3, global::UnityEngine.Vector3>(packet, runner, v.points, 128, (e0, p0, r0) => e0, s.points);
            s.planes = global::PurrNet.Cheetah.Unity.PurrRead.Array<global::UnityEngine.Vector4, global::UnityEngine.Vector4>(packet, runner, v.planes, 128, (e0, p0, r0) => e0, s.planes);
            s.count = v.count;
            s.faces = v.faces;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.count = count;
            v.faces = faces;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            writer.Array<global::UnityEngine.Vector3, global::UnityEngine.Vector3>(this.points, (into + 0), 128, (e0, w0) => e0);
            writer.Array<global::UnityEngine.Vector4, global::UnityEngine.Vector4>(this.planes, (into + 1536), 128, (e0, w0) => e0);
            *(int*)(into + 3584) = this.count;
            *(int*)(into + 3588) = this.faces;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.HullGeometry, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.HullGeometry")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 3592)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public fixed byte points[1536]; // float3[128]: its bytes
            [global::System.Runtime.InteropServices.FieldOffset(1536)] public fixed byte planes[2048]; // float4[128]: its bytes
            [global::System.Runtime.InteropServices.FieldOffset(3584)] public int count;
            [global::System.Runtime.InteropServices.FieldOffset(3588)] public int faces;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.HistoryFrame, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box3D.HistoryFrame, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct HistoryFrame
    {
        public int tick;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Authoring.Box3D.Collider> colliders;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry> hulls;

        public static HistoryFrame From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, HistoryFrame had = default)
        {
            var s = had;
            s.tick = v.tick;
            s.colliders = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box3D.Collider.Value, global::PurrNet.Cheetah.Authoring.Box3D.Collider>(packet, runner, v.colliders.handle, (e0, p0, r0) => global::PurrNet.Cheetah.Authoring.Box3D.Collider.From(e0, p0, r0), s.colliders);
            s.hulls = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry.Value, global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry>(packet, runner, v.hulls.handle, (e0, p0, r0) => global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry.From(e0, p0, r0), s.hulls);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.tick = tick;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(int*)(into + 0) = this.tick;
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 8) = writer.List<global::PurrNet.Cheetah.Authoring.Box3D.Collider, global::PurrNet.Cheetah.Authoring.Box3D.Collider.Value>(this.colliders, (e0, w0) => e0.PutLocal(w0));
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 16) = writer.List<global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry, global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry.Value>(this.hulls, (e0, w0) => e0.PutLocal(w0));
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.HistoryFrame, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.HistoryFrame")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int tick;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::PurrNet.Cheetah.Unity.PurrList colliders;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrList hulls;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.SceneBounds, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box3D.SceneBounds, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct SceneBounds
    {
        public global::UnityEngine.Vector3 min;
        public global::UnityEngine.Vector3 max;
        public bool valid;

        public static SceneBounds From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, SceneBounds had = default)
        {
            var s = had;
            s.min = v.min;
            s.max = v.max;
            s.valid = v.valid;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.min = min;
            v.max = max;
            v.valid = valid;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = this.min;
            *(global::UnityEngine.Vector3*)(into + 12) = this.max;
            *(bool*)(into + 24) = this.valid;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.SceneBounds, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.SceneBounds")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 28)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 min;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Vector3 max;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public bool valid;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.SceneNode, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box3D.SceneNode, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct SceneNode
    {
        public global::UnityEngine.Vector3 min;
        public global::UnityEngine.Vector3 max;
        public int collider;
        public int next;

        public static SceneNode From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, SceneNode had = default)
        {
            var s = had;
            s.min = v.min;
            s.max = v.max;
            s.collider = v.collider;
            s.next = v.next;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.min = min;
            v.max = max;
            v.collider = collider;
            v.next = next;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = this.min;
            *(global::UnityEngine.Vector3*)(into + 12) = this.max;
            *(int*)(into + 24) = this.collider;
            *(int*)(into + 28) = this.next;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.SceneNode, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.SceneNode")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 32)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 min;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Vector3 max;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public int collider;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public int next;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.Query, as Unity code has it
    /// <summary>
    /// A read-only query scene, for the tick that prepared it. Preparing it never moves live bodies. All of it is its own
    /// but the triangles of meshes and terrains, which it asks Box3D's world for: kept longer, it still answers, and a mesh
    /// that's gone from the world since isn't met.
    /// <para>Purr's struct Box3D.Query, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Query
    {
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Authoring.Box3D.Collider> colliders;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Authoring.Box3D.SceneNode> nodes;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry> hulls;

        public static Query From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Query had = default)
        {
            var s = had;
            s.colliders = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box3D.Collider.Value, global::PurrNet.Cheetah.Authoring.Box3D.Collider>(packet, runner, v.colliders.handle, (e0, p0, r0) => global::PurrNet.Cheetah.Authoring.Box3D.Collider.From(e0, p0, r0), s.colliders);
            s.nodes = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box3D.SceneNode.Value, global::PurrNet.Cheetah.Authoring.Box3D.SceneNode>(packet, runner, v.nodes.handle, (e0, p0, r0) => global::PurrNet.Cheetah.Authoring.Box3D.SceneNode.From(e0, p0, r0), s.nodes);
            s.hulls = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry.Value, global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry>(packet, runner, v.hulls.handle, (e0, p0, r0) => global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry.From(e0, p0, r0), s.hulls);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 0) = writer.List<global::PurrNet.Cheetah.Authoring.Box3D.Collider, global::PurrNet.Cheetah.Authoring.Box3D.Collider.Value>(this.colliders, (e0, w0) => e0.PutLocal(w0));
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 8) = writer.List<global::PurrNet.Cheetah.Authoring.Box3D.SceneNode, global::PurrNet.Cheetah.Authoring.Box3D.SceneNode.Value>(this.nodes, (e0, w0) => e0.PutLocal(w0));
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 16) = writer.List<global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry, global::PurrNet.Cheetah.Authoring.Box3D.HullGeometry.Value>(this.hulls, (e0, w0) => e0.PutLocal(w0));
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.Query, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Query")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrList colliders;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::PurrNet.Cheetah.Unity.PurrList nodes;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrList hulls;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.SceneHit, as Unity code has it
    /// <summary>
    /// Temporary query results retain the collider key while sorting. Adjacent
    /// candidates of a mesh share that key, so only its nearest triangle is kept.
    /// <para>Purr's struct Box3D.SceneHit, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct SceneHit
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
        public global::PurrNet.Cheetah.Authoring.Box3D.RayHit hit;

        public static SceneHit From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, SceneHit had = default)
        {
            var s = had;
            s.shape = v.shape;
            s.hit = global::PurrNet.Cheetah.Authoring.Box3D.RayHit.From(v.hit, packet, runner, s.hit);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.shape = shape;
            v.hit = hit.Pack(writer);
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.shape;
            this.hit.PutLocal((into + 8), writer);
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.SceneHit, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.SceneHit")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 72)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long shape;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::PurrNet.Cheetah.Authoring.Box3D.RayHit.Value hit;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.SceneLeaf, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box3D.SceneLeaf, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct SceneLeaf
    {
        public global::PurrNet.Cheetah.Authoring.Box3D.SceneBounds bounds;
        public int collider;
        public float key;

        public static SceneLeaf From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, SceneLeaf had = default)
        {
            var s = had;
            s.bounds = global::PurrNet.Cheetah.Authoring.Box3D.SceneBounds.From(v.bounds, packet, runner, s.bounds);
            s.collider = v.collider;
            s.key = v.key;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.bounds = bounds.Pack(writer);
            v.collider = collider;
            v.key = key;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            this.bounds.PutLocal((into + 0), writer);
            *(int*)(into + 28) = this.collider;
            *(float*)(into + 32) = this.key;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.SceneLeaf, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.SceneLeaf")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 36)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Authoring.Box3D.SceneBounds.Value bounds;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public int collider;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public float key;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.SceneBranch, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box3D.SceneBranch, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct SceneBranch
    {
        public int first;
        public int count;

        public static SceneBranch From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, SceneBranch had = default)
        {
            var s = had;
            s.first = v.first;
            s.count = v.count;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.first = first;
            v.count = count;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(int*)(into + 0) = this.first;
            *(int*)(into + 4) = this.count;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.SceneBranch, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.SceneBranch")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 8)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int first;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public int count;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.JointMeasure, as Unity code has it
    /// <summary>
    /// What the step measured of a joint (b3t_read_measure)
    /// <para>Purr's struct Box3D.JointMeasure, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct JointMeasure
    {
        /// <summary>What the step measured of a joint (b3t_read_measure)</summary>
        public global::UnityEngine.Vector3 force;
        /// <summary>What the step measured of a joint (b3t_read_measure)</summary>
        public global::UnityEngine.Vector3 torque;
        /// <summary>What the step measured of a joint (b3t_read_measure)</summary>
        public bool solved;

        public static JointMeasure From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, JointMeasure had = default)
        {
            var s = had;
            s.force = v.force;
            s.torque = v.torque;
            s.solved = v.solved;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.force = force;
            v.torque = torque;
            v.solved = solved;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = this.force;
            *(global::UnityEngine.Vector3*)(into + 12) = this.torque;
            *(bool*)(into + 24) = this.solved;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.JointMeasure, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.JointMeasure")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 28)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 force;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Vector3 torque;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public bool solved;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.KeptFilter, as Unity code has it
    /// <summary>
    /// A CollisionFilter kept aside (ControllerApart)
    /// <para>Purr's struct Box3D.KeptFilter, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct KeptFilter
    {
        public long category;
        public long mask;
        public int group;

        public static KeptFilter From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, KeptFilter had = default)
        {
            var s = had;
            s.category = v.category;
            s.mask = v.mask;
            s.group = v.group;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.category = category;
            v.mask = mask;
            v.group = group;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.category;
            *(long*)(into + 8) = this.mask;
            *(int*)(into + 16) = this.group;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.KeptFilter, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.KeptFilter")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long category;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long mask;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public int group;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.Moved, as Unity code has it
    /// <summary>
    /// What a character's move did: where it ends, and what it touched (mover.inc)
    /// <para>Purr's struct Box3D.Moved, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Moved
    {
        public global::UnityEngine.Vector3 position;
        public int flags;

        public static Moved From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Moved had = default)
        {
            var s = had;
            s.position = v.position;
            s.flags = v.flags;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.position = position;
            v.flags = flags;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = this.position;
            *(int*)(into + 12) = this.flags;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.Moved, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Moved")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 16)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 position;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public int flags;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.WheelFriction, as Unity code has it
    /// <summary>
    /// How a wheel's tire grips, along the way it rolls or across it, by how far it slips: more and more up to
    /// `extremumSlip`, where each newton it's pressed by is worth `extremumValue`, then less, down to `asymptoteValue` from
    /// `asymptoteSlip` on. All of it times `stiffness`. Unity's WheelFrictionCurve.
    /// <para>Purr's struct Box3D.WheelFriction, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct WheelFriction
    {
        public float extremumSlip;
        public float extremumValue;
        public float asymptoteSlip;
        public float asymptoteValue;
        public float stiffness;

        public static WheelFriction From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, WheelFriction had = default)
        {
            var s = had;
            s.extremumSlip = v.extremumSlip;
            s.extremumValue = v.extremumValue;
            s.asymptoteSlip = v.asymptoteSlip;
            s.asymptoteValue = v.asymptoteValue;
            s.stiffness = v.stiffness;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.extremumSlip = extremumSlip;
            v.extremumValue = extremumValue;
            v.asymptoteSlip = asymptoteSlip;
            v.asymptoteValue = asymptoteValue;
            v.stiffness = stiffness;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(float*)(into + 0) = this.extremumSlip;
            *(float*)(into + 4) = this.extremumValue;
            *(float*)(into + 8) = this.asymptoteSlip;
            *(float*)(into + 12) = this.asymptoteValue;
            *(float*)(into + 16) = this.stiffness;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.WheelFriction, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.WheelFriction")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 20)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float extremumSlip;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float extremumValue;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float asymptoteSlip;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public float asymptoteValue;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public float stiffness;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.WheelTurn, as Unity code has it
    /// <summary>
    /// How far a wheel is turned, in radians, and how much of that is the last step's
    /// <para>Purr's struct Box3D.WheelTurn, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct WheelTurn
    {
        /// <summary>Less than half a turn either way</summary>
        public float angle;
        public float by;

        public static WheelTurn From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, WheelTurn had = default)
        {
            var s = had;
            s.angle = v.angle;
            s.by = v.by;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.angle = angle;
            v.by = by;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(float*)(into + 0) = this.angle;
            *(float*)(into + 4) = this.by;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.WheelTurn, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.WheelTurn")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 8)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float angle;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float by;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.WheelGround, as Unity code has it
    /// <summary>
    /// What a wheel stands on (Physics.GroundOf): Unity's WheelHit
    /// <para>Purr's struct Box3D.WheelGround, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct WheelGround
    {
        /// <summary>The body, and the part its shape is on: the entity itself, for a shape of its own</summary>
        public global::UnityEngine.GameObject entity;
        public global::UnityEngine.GameObject part;
        public global::UnityEngine.Vector3 point;
        public global::UnityEngine.Vector3 normal;
        /// <summary>The way the wheel rolls, and the way across it, along the ground</summary>
        public global::UnityEngine.Vector3 forward;
        public global::UnityEngine.Vector3 sideways;
        public float force;
        public float forwardSlip;
        public float sidewaysSlip;

        public static WheelGround From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, WheelGround had = default)
        {
            var s = had;
            s.entity = runner.GameObjectOf(v.entity);
            s.part = runner.GameObjectOf(v.part);
            s.point = v.point;
            s.normal = v.normal;
            s.forward = v.forward;
            s.sideways = v.sideways;
            s.force = v.force;
            s.forwardSlip = v.forwardSlip;
            s.sidewaysSlip = v.sidewaysSlip;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.entity = writer.Entity(entity);
            v.part = writer.Entity(part);
            v.point = point;
            v.normal = normal;
            v.forward = forward;
            v.sideways = sideways;
            v.force = force;
            v.forwardSlip = forwardSlip;
            v.sidewaysSlip = sidewaysSlip;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.entity != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.entity);
            if (this.part != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = writer.Entity(this.part);
            *(global::UnityEngine.Vector3*)(into + 32) = this.point;
            *(global::UnityEngine.Vector3*)(into + 44) = this.normal;
            *(global::UnityEngine.Vector3*)(into + 56) = this.forward;
            *(global::UnityEngine.Vector3*)(into + 68) = this.sideways;
            *(float*)(into + 80) = this.force;
            *(float*)(into + 84) = this.forwardSlip;
            *(float*)(into + 88) = this.sidewaysSlip;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.WheelGround, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.WheelGround")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 96)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId entity;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::UnityEngine.Vector3 point;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public global::UnityEngine.Vector3 normal;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public global::UnityEngine.Vector3 forward;
            [global::System.Runtime.InteropServices.FieldOffset(68)] public global::UnityEngine.Vector3 sideways;
            [global::System.Runtime.InteropServices.FieldOffset(80)] public float force;
            [global::System.Runtime.InteropServices.FieldOffset(84)] public float forwardSlip;
            [global::System.Runtime.InteropServices.FieldOffset(88)] public float sidewaysSlip;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.CarStep, as Unity code has it
    /// <summary>
    /// What a car does in a step, worked out of its pedals: every wheel's share is for who asked to work out
    /// <para>Purr's struct Box3D.CarStep, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct CarStep
    {
        /// <summary>Newtons its driven wheels push it with together: forward where it's above 0</summary>
        public float push;
        /// <summary>Newtons its brakes hold it with, all its wheels together</summary>
        public float stop;
        /// <summary>Degrees its front wheels are turned by</summary>
        public float angle;

        public static CarStep From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, CarStep had = default)
        {
            var s = had;
            s.push = v.push;
            s.stop = v.stop;
            s.angle = v.angle;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.push = push;
            v.stop = stop;
            v.angle = angle;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(float*)(into + 0) = this.push;
            *(float*)(into + 4) = this.stop;
            *(float*)(into + 8) = this.angle;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.CarStep, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.CarStep")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 12)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float push;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float stop;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float angle;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's struct Box3D.CarWheels, as Unity code has it
    /// <summary>
    /// What its wheels are, gathered before it's worked out
    /// <para>Purr's struct Box3D.CarWheels, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct CarWheels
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
        public global::UnityEngine.Vector3 forward;
        /// <summary>...and the way their suspension presses</summary>
        public global::UnityEngine.Vector3 down;
        /// <summary>How much the springs' lean turns it back about that way, in newton meters</summary>
        public float leaning;
        public bool grounded;
        public bool moving;
        public global::PurrNet.Cheetah.Authoring.Box3D.CarStep step;
        /// <summary>Newtons the handbrake holds each of its wheels with: more than its tire can</summary>
        public float locked;

        public static CarWheels From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, CarWheels had = default)
        {
            var s = had;
            s.drive = v.drive;
            s.handbrake = v.handbrake;
            s.count = v.count;
            s.pushing = v.pushing;
            s.ahead = v.ahead;
            s.behind = v.behind;
            s.forward = v.forward;
            s.down = v.down;
            s.leaning = v.leaning;
            s.grounded = v.grounded;
            s.moving = v.moving;
            s.step = global::PurrNet.Cheetah.Authoring.Box3D.CarStep.From(v.step, packet, runner, s.step);
            s.locked = v.locked;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.drive = drive;
            v.handbrake = handbrake;
            v.count = count;
            v.pushing = pushing;
            v.ahead = ahead;
            v.behind = behind;
            v.forward = forward;
            v.down = down;
            v.leaning = leaning;
            v.grounded = grounded;
            v.moving = moving;
            v.step = step.Pack(writer);
            v.locked = locked;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Game.Box3D.CarDrive*)(into + 0) = this.drive;
            *(bool*)(into + 4) = this.handbrake;
            *(int*)(into + 8) = this.count;
            *(int*)(into + 12) = this.pushing;
            *(float*)(into + 16) = this.ahead;
            *(float*)(into + 20) = this.behind;
            *(global::UnityEngine.Vector3*)(into + 24) = this.forward;
            *(global::UnityEngine.Vector3*)(into + 36) = this.down;
            *(float*)(into + 48) = this.leaning;
            *(bool*)(into + 52) = this.grounded;
            *(bool*)(into + 53) = this.moving;
            this.step.PutLocal((into + 56), writer);
            *(float*)(into + 68) = this.locked;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box3D.CarWheels, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.CarWheels")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 72)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Game.Box3D.CarDrive drive;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public bool handbrake;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public int count;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public int pushing;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public float ahead;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public float behind;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public global::UnityEngine.Vector3 forward;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public global::UnityEngine.Vector3 down;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public float leaning;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public bool grounded;
            [global::System.Runtime.InteropServices.FieldOffset(53)] public bool moving;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public global::PurrNet.Cheetah.Authoring.Box3D.CarStep.Value step;
            [global::System.Runtime.InteropServices.FieldOffset(68)] public float locked;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct UnityRay, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct UnityRay
    {
        public global::UnityEngine.Vector3 origin;
        public global::UnityEngine.Vector3 direction;

        public static UnityRay From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, UnityRay had = default)
        {
            var s = had;
            s.origin = v.origin;
            s.direction = v.direction;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.origin = origin;
            v.direction = direction;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = this.origin;
            *(global::UnityEngine.Vector3*)(into + 12) = this.direction;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct UnityRay, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("UnityRay")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 origin;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Vector3 direction;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct UnityRaycastHit, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct UnityRaycastHit
    {
        public global::UnityEngine.GameObject entity;
        public global::UnityEngine.GameObject part;
        public global::UnityEngine.Vector3 point;
        public global::UnityEngine.Vector3 normal;
        public float distance;

        public static UnityRaycastHit From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, UnityRaycastHit had = default)
        {
            var s = had;
            s.entity = runner.GameObjectOf(v.entity);
            s.part = runner.GameObjectOf(v.part);
            s.point = v.point;
            s.normal = v.normal;
            s.distance = v.distance;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.entity = writer.Entity(entity);
            v.part = writer.Entity(part);
            v.point = point;
            v.normal = normal;
            v.distance = distance;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.entity != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.entity);
            if (this.part != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = writer.Entity(this.part);
            *(global::UnityEngine.Vector3*)(into + 32) = this.point;
            *(global::UnityEngine.Vector3*)(into + 44) = this.normal;
            *(float*)(into + 56) = this.distance;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct UnityRaycastHit, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("UnityRaycastHit")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 64)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId entity;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::UnityEngine.Vector3 point;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public global::UnityEngine.Vector3 normal;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public float distance;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct PurrLensSent, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct PurrLensSent
    {
        public int fieldOfView;
        public int aspect;
        public int nearClipPlane;
        public int farClipPlane;
        public int orthographicSize;
        public bool orthographic;

        public static PurrLensSent From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, PurrLensSent had = default)
        {
            var s = had;
            s.fieldOfView = v.fieldOfView;
            s.aspect = v.aspect;
            s.nearClipPlane = v.nearClipPlane;
            s.farClipPlane = v.farClipPlane;
            s.orthographicSize = v.orthographicSize;
            s.orthographic = v.orthographic;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.fieldOfView = fieldOfView;
            v.aspect = aspect;
            v.nearClipPlane = nearClipPlane;
            v.farClipPlane = farClipPlane;
            v.orthographicSize = orthographicSize;
            v.orthographic = orthographic;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(int*)(into + 0) = this.fieldOfView;
            *(int*)(into + 4) = this.aspect;
            *(int*)(into + 8) = this.nearClipPlane;
            *(int*)(into + 12) = this.farClipPlane;
            *(int*)(into + 16) = this.orthographicSize;
            *(bool*)(into + 20) = this.orthographic;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct PurrLensSent, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrLensSent")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int fieldOfView;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public int aspect;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public int nearClipPlane;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public int farClipPlane;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public int orthographicSize;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public bool orthographic;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct PurrCameraSent, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct PurrCameraSent
    {
        public global::UnityEngine.Vector3Int position;
        public global::UnityEngine.Vector3Int angles;
        public global::PurrNet.Cheetah.Authoring.PurrLensSent lens;

        public static PurrCameraSent From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, PurrCameraSent had = default)
        {
            var s = had;
            s.position = v.position;
            s.angles = v.angles;
            s.lens = global::PurrNet.Cheetah.Authoring.PurrLensSent.From(v.lens, packet, runner, s.lens);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.position = position;
            v.angles = angles;
            v.lens = lens.Pack(writer);
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3Int*)(into + 0) = this.position;
            *(global::UnityEngine.Vector3Int*)(into + 12) = this.angles;
            this.lens.PutLocal((into + 24), writer);
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct PurrCameraSent, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrCameraSent")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 48)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3Int position;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Vector3Int angles;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public global::PurrNet.Cheetah.Authoring.PurrLensSent.Value lens;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct PurrPlayerCamera, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct PurrPlayerCamera
    {
        public global::UnityEngine.Vector3 position;
        public global::UnityEngine.Quaternion rotation;
        public float fieldOfView;
        public float aspect;
        public float nearClipPlane;
        public float farClipPlane;
        public bool orthographic;
        public float orthographicSize;

        public static PurrPlayerCamera From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, PurrPlayerCamera had = default)
        {
            var s = had;
            s.position = v.position;
            s.rotation = v.rotation;
            s.fieldOfView = v.fieldOfView;
            s.aspect = v.aspect;
            s.nearClipPlane = v.nearClipPlane;
            s.farClipPlane = v.farClipPlane;
            s.orthographic = v.orthographic;
            s.orthographicSize = v.orthographicSize;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.position = position;
            v.rotation = rotation;
            v.fieldOfView = fieldOfView;
            v.aspect = aspect;
            v.nearClipPlane = nearClipPlane;
            v.farClipPlane = farClipPlane;
            v.orthographic = orthographic;
            v.orthographicSize = orthographicSize;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = this.position;
            *(global::UnityEngine.Quaternion*)(into + 12) = this.rotation;
            *(float*)(into + 28) = this.fieldOfView;
            *(float*)(into + 32) = this.aspect;
            *(float*)(into + 36) = this.nearClipPlane;
            *(float*)(into + 40) = this.farClipPlane;
            *(bool*)(into + 44) = this.orthographic;
            *(float*)(into + 48) = this.orthographicSize;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct PurrPlayerCamera, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrPlayerCamera")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 52)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 position;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Quaternion rotation;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public float fieldOfView;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public float aspect;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public float nearClipPlane;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public float farClipPlane;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public bool orthographic;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public float orthographicSize;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.UnityEngine
{
    // Purr's component UnityEngine.Source
    [global::PurrNet.Cheetah.Unity.PurrType("UnityEngine.Source")]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 8)]
    public unsafe partial struct Source
    {
        [global::System.Runtime.InteropServices.FieldOffset(0)] public int asset;
        [global::System.Runtime.InteropServices.FieldOffset(4)] public int node;
    }
}
namespace PurrNet.Cheetah.Authoring.UnityEngine
{
    // Purr's component UnityEngine.Inactive
    [global::PurrNet.Cheetah.Unity.PurrType("UnityEngine.Inactive")]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
    public unsafe partial struct Inactive
    {
    }
}
namespace PurrNet.Cheetah.Authoring.UnityEngine
{
    // Purr's component UnityEngine.Dormant
    [global::PurrNet.Cheetah.Unity.PurrType("UnityEngine.Dormant")]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
    public unsafe partial struct Dormant
    {
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's component Main
    [global::PurrNet.Cheetah.Unity.PurrType("Main")]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
    public unsafe partial struct Main
    {
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's component Transform
    [global::PurrNet.Cheetah.Unity.PurrType("Transform")]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 40)]
    public unsafe partial struct Transform
    {
        [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 localPosition;
        [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Quaternion localRotation;
        [global::System.Runtime.InteropServices.FieldOffset(28)] public global::UnityEngine.Vector3 localScale;
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's singleton Time, as Purr's views see it this frame: PurrRunner.Get (PurrSingleton)
    public sealed partial class Time : global::PurrNet.Cheetah.Unity.PurrSingleton
    {
        public float dt;
        public int tick;
        public float t;
        public int tickRate;
        public float maxRewind;

        public override string PurrName => "Time";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.dt = v.dt;
            this.tick = v.tick;
            this.t = v.t;
            this.tickRate = v.tickRate;
            this.maxRewind = v.maxRewind;
        }

        // Purr's singleton Time, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Time")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 20)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float dt;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public int tick;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float t;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public int tickRate;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public float maxRewind;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct Session, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct Session
    {
        public global::PurrNet.Cheetah.Game.SessionState state;
        public uint player;
        public int ping;
        public bool server;
        public bool open;

        public static Session From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Session had = default)
        {
            var s = had;
            s.state = v.state;
            s.player = v.player;
            s.ping = v.ping;
            s.server = v.server;
            s.open = v.open;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.state = state;
            v.player = player;
            v.ping = ping;
            v.server = server;
            v.open = open;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Game.SessionState*)(into + 0) = this.state;
            *(uint*)(into + 4) = this.player;
            *(int*)(into + 8) = this.ping;
            *(bool*)(into + 12) = this.server;
            *(bool*)(into + 13) = this.open;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Session, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Session")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 16)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Game.SessionState state;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public uint player;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public int ping;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public bool server;
            [global::System.Runtime.InteropServices.FieldOffset(13)] public bool open;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's singleton Box3D.Physics, as Purr's views see it this frame: PurrRunner.Get (PurrSingleton)
    /// <summary>
    /// Box3D's world. In a sharded world each shard keeps its own ([Native]) of
    /// the bodies it owns, and a body that goes to another shard is made there anew
    /// from its Body; the settings are the world's, as a game sets them.
    /// <para>Purr's singleton Box3D.Physics, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public sealed partial class Physics : global::PurrNet.Cheetah.Unity.PurrSingleton
    {
        public global::UnityEngine.Vector3 gravity;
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

        public override string PurrName => "Box3D.Physics";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.gravity = v.gravity;
            this.substeps = v.substeps;
            this.contactStiffness = v.contactStiffness;
            this.contactDamping = v.contactDamping;
            this.contactSpeed = v.contactSpeed;
            this.bounceSpeed = v.bounceSpeed;
            this.hitSpeed = v.hitSpeed;
            this.sleeping = v.sleeping;
        }

        // Purr's singleton Box3D.Physics, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Physics")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 480)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 gravity;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public int substeps;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public float contactStiffness;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public float contactDamping;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float contactSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public float bounceSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public float hitSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public bool sleeping;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public int bodies;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public int shapes;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public long stamp;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public fixed byte state[32]; // Resident: its bytes
            [global::System.Runtime.InteropServices.FieldOffset(88)] public bool moved;
            [global::System.Runtime.InteropServices.FieldOffset(96)] public global::PurrNet.Cheetah.Unity.PurrList gone;
            [global::System.Runtime.InteropServices.FieldOffset(104)] public global::PurrNet.Cheetah.Unity.PurrMap owners;
            [global::System.Runtime.InteropServices.FieldOffset(136)] public global::PurrNet.Cheetah.Unity.PurrList goneShapes;
            [global::System.Runtime.InteropServices.FieldOffset(144)] public global::PurrNet.Cheetah.Unity.PurrMap parts;
            [global::System.Runtime.InteropServices.FieldOffset(176)] public global::PurrNet.Cheetah.Unity.PurrMap sensors;
            [global::System.Runtime.InteropServices.FieldOffset(208)] public global::PurrNet.Cheetah.Unity.PurrMap joints;
            [global::System.Runtime.InteropServices.FieldOffset(240)] public float historyDt;
            [global::System.Runtime.InteropServices.FieldOffset(244)] public float historyLimit;
            [global::System.Runtime.InteropServices.FieldOffset(248)] public int historyTick;
            [global::System.Runtime.InteropServices.FieldOffset(256)] public global::PurrNet.Cheetah.Unity.PurrMap selected;
            [global::System.Runtime.InteropServices.FieldOffset(288)] public global::PurrNet.Cheetah.Unity.PurrList pending;
            [global::System.Runtime.InteropServices.FieldOffset(296)] public global::PurrNet.Cheetah.Unity.PurrList history;
            [global::System.Runtime.InteropServices.FieldOffset(304)] public global::PurrNet.Cheetah.Unity.PurrList colliders;
            [global::System.Runtime.InteropServices.FieldOffset(312)] public global::PurrNet.Cheetah.Unity.PurrMap colliderIndex;
            [global::System.Runtime.InteropServices.FieldOffset(344)] public global::PurrNet.Cheetah.Unity.PurrList freeColliders;
            [global::System.Runtime.InteropServices.FieldOffset(352)] public global::PurrNet.Cheetah.Unity.PurrList pendingHulls;
            [global::System.Runtime.InteropServices.FieldOffset(360)] public global::PurrNet.Cheetah.Unity.PurrList topology;
            [global::System.Runtime.InteropServices.FieldOffset(368)] public bool topologyChanged;
            [global::System.Runtime.InteropServices.FieldOffset(376)] public long shardMoves;
            [global::System.Runtime.InteropServices.FieldOffset(384)] public global::PurrNet.Cheetah.Unity.PurrMap copies;
            [global::System.Runtime.InteropServices.FieldOffset(416)] public global::PurrNet.Cheetah.Unity.PurrMap copyOf;
            [global::System.Runtime.InteropServices.FieldOffset(448)] public global::PurrNet.Cheetah.Unity.PurrMap copiedParts;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.SceneLoads
{
    // Purr's singleton SceneLoads.Scenes, as Purr's views see it this frame: PurrRunner.Get (PurrSingleton)
    public sealed partial class Scenes : global::PurrNet.Cheetah.Unity.PurrSingleton
    {
        public int current;
        public float loadedAt;
        public global::System.Collections.Generic.Dictionary<int, global::UnityEngine.GameObject> loaded;
        public uint starter;
        public bool started;

        public override string PurrName => "SceneLoads.Scenes";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.current = v.current;
            this.loadedAt = v.loadedAt;
            this.loaded = global::PurrNet.Cheetah.Unity.PurrRead.Map<int, global::PurrNet.Cheetah.Unity.PurrEntityId, int, global::UnityEngine.GameObject>(packet, runner, v.loaded.handle, (k0, p0, r0) => k0, (e0, p0, r0) => r0.GameObjectOf(e0), this.loaded);
            this.starter = v.starter;
            this.started = v.started;
        }

        // Purr's singleton SceneLoads.Scenes, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("SceneLoads.Scenes")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 48)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int current;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float loadedAt;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::PurrNet.Cheetah.Unity.PurrMap loaded;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public uint starter;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public bool started;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's singleton PurrEmbedPlayers, as Purr's views see it this frame: PurrRunner.Get (PurrSingleton)
    public sealed partial class PurrEmbedPlayers : global::PurrNet.Cheetah.Unity.PurrSingleton
    {
        public global::System.Collections.Generic.Dictionary<uint, int> numbers;
        public global::PurrNet.Cheetah.Unity.PurrSet<uint> present;

        public override string PurrName => "PurrEmbedPlayers";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.numbers = global::PurrNet.Cheetah.Unity.PurrRead.Map<uint, int, uint, int>(packet, runner, v.numbers.handle, (k0, p0, r0) => k0, (e0, p0, r0) => e0, this.numbers);
            this.present = global::PurrNet.Cheetah.Unity.PurrRead.Set<uint, uint>(packet, runner, v.present.handle, (e0, p0, r0) => e0, this.present);
        }

        // Purr's singleton PurrEmbedPlayers, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrEmbedPlayers")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 64)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrMap numbers;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::PurrNet.Cheetah.Unity.PurrMap present;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct PurrCameraNow, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct PurrCameraNow
    {
        public global::PurrNet.Cheetah.Authoring.PurrCameraSent camera;

        public static PurrCameraNow From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, PurrCameraNow had = default)
        {
            var s = had;
            s.camera = global::PurrNet.Cheetah.Authoring.PurrCameraSent.From(v.camera, packet, runner, s.camera);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.camera = camera.Pack(writer);
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            this.camera.PutLocal((into + 0), writer);
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct PurrCameraNow, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrCameraNow")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 48)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Authoring.PurrCameraSent.Value camera;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's singleton purr_command_state
    [global::PurrNet.Cheetah.Unity.PurrType("purr_command_state")]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 64)]
    public unsafe partial struct purr_command_state
    {
        [global::System.Runtime.InteropServices.FieldOffset(0)] public int seq0;
        [global::System.Runtime.InteropServices.FieldOffset(4)] public int seq1;
        [global::System.Runtime.InteropServices.FieldOffset(8)] public int seq2;
        [global::System.Runtime.InteropServices.FieldOffset(12)] public int seq3;
        [global::System.Runtime.InteropServices.FieldOffset(16)] public int seq4;
        [global::System.Runtime.InteropServices.FieldOffset(20)] public int seq5;
        [global::System.Runtime.InteropServices.FieldOffset(24)] public int seq6;
        [global::System.Runtime.InteropServices.FieldOffset(28)] public int seq7;
        [global::System.Runtime.InteropServices.FieldOffset(32)] public int seq8;
        [global::System.Runtime.InteropServices.FieldOffset(36)] public int seq9;
        [global::System.Runtime.InteropServices.FieldOffset(40)] public int seq10;
        [global::System.Runtime.InteropServices.FieldOffset(44)] public int seq11;
        [global::System.Runtime.InteropServices.FieldOffset(48)] public int seq12;
        [global::System.Runtime.InteropServices.FieldOffset(52)] public int seq13;
        [global::System.Runtime.InteropServices.FieldOffset(56)] public int seq14;
        [global::System.Runtime.InteropServices.FieldOffset(60)] public int seq15;
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct purr_devices_input
    [global::PurrNet.Cheetah.Unity.PurrType("purr_devices_input")]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1284)]
    public unsafe partial struct purr_devices_input
    {
        [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Authoring.PurrCameraSent.Value purrCamera;
        [global::System.Runtime.InteropServices.FieldOffset(48)] public fixed byte purr_dev[1236]; // Devices: its bytes
    }
}
namespace PurrNet.Cheetah.Authoring.UnityEngine
{
    // Purr's command UnityEngine.OpenScene: PurrRunner.Send sends it, as local code's Send does (PurrCommand)
    public sealed partial class OpenScene : global::PurrNet.Cheetah.Unity.PurrCommand
    {
        public int asset = 0;
        public bool only = false;

        public override string PurrName => "UnityEngine.OpenScene";

        protected override void Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.asset = this.asset;
            v.only = this.only;
            writer.Value(v);
        }

        // Purr's command UnityEngine.OpenScene, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("UnityEngine.OpenScene")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 8)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int asset;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public bool only;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.UnityEngine
{
    // Purr's command UnityEngine.CloseScene: PurrRunner.Send sends it, as local code's Send does (PurrCommand)
    public sealed partial class CloseScene : global::PurrNet.Cheetah.Unity.PurrCommand
    {
        public int asset = 0;

        public override string PurrName => "UnityEngine.CloseScene";

        protected override void Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.asset = this.asset;
            writer.Value(v);
        }

        // Purr's command UnityEngine.CloseScene, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("UnityEngine.CloseScene")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 4)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int asset;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's event Box3D.Touched, as this machine's local handlers hear it: PurrRunner.On, OnVerified (PurrEvent)
    /// <summary>
    /// Two bodies started touching, or stopped: sent to each, with the other, once
    /// for each pair of their shapes. `part` is whose shape of this entity's it
    /// was, and `otherPart` whose of the other's: the entity itself, for a shape of
    /// its own, or the part the shape is on.
    ///
    /// A shape that's a sensor stops nothing, and sends them for what comes into it
    /// and leaves it, to its own entity and to the other's; two sensors say nothing
    /// of each other. `other` is no entity when the other one was destroyed while
    /// they touched: its parting still comes, from `default`. A part that was
    /// destroyed, on a body that stays, still says its body: the part is `default`.
    /// `sensor` says it was a sensor's: one of the two shapes is a sensor, and the
    /// other came into it or left it.
    /// <para>Purr's event Box3D.Touched, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public sealed partial class Touched : global::PurrNet.Cheetah.Unity.PurrEvent
    {
        public global::UnityEngine.GameObject other;
        public global::UnityEngine.GameObject part;
        public global::UnityEngine.GameObject otherPart;
        public bool sensor;

        public override string PurrName => "Box3D.Touched";

        protected override unsafe void ReadLive(byte* values, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.other = runner.GameObjectOf(v.other);
            this.part = runner.GameObjectOf(v.part);
            this.otherPart = runner.GameObjectOf(v.otherPart);
            this.sensor = v.sensor;
        }

        // Purr's event Box3D.Touched, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Touched")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 56)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId other;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::PurrNet.Cheetah.Unity.PurrEntityId otherPart;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public bool sensor;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's event Box3D.Parted, as this machine's local handlers hear it: PurrRunner.On, OnVerified (PurrEvent)
    /// <summary>
    /// <para>Purr's event Box3D.Parted, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public sealed partial class Parted : global::PurrNet.Cheetah.Unity.PurrEvent
    {
        public global::UnityEngine.GameObject other;
        public global::UnityEngine.GameObject part;
        public global::UnityEngine.GameObject otherPart;
        public bool sensor;

        public override string PurrName => "Box3D.Parted";

        protected override unsafe void ReadLive(byte* values, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.other = runner.GameObjectOf(v.other);
            this.part = runner.GameObjectOf(v.part);
            this.otherPart = runner.GameObjectOf(v.otherPart);
            this.sensor = v.sensor;
        }

        // Purr's event Box3D.Parted, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Parted")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 56)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId other;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::PurrNet.Cheetah.Unity.PurrEntityId otherPart;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public bool sensor;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's event Box3D.Hit, as this machine's local handlers hear it: PurrRunner.On, OnVerified (PurrEvent)
    /// <summary>
    /// Two bodies met faster than Physics.hitSpeed: sent to each, with the other,
    /// once a step for each pair of their shapes, while they go on meeting that
    /// fast. `point` is where, `speed` how fast they closed on each other there,
    /// and `normal` the way this entity was pushed: from the other towards it.
    /// <para>Purr's event Box3D.Hit, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public sealed partial class Hit : global::PurrNet.Cheetah.Unity.PurrEvent
    {
        public global::UnityEngine.GameObject other;
        public global::UnityEngine.Vector3 point;
        public global::UnityEngine.Vector3 normal;
        public float speed;

        public override string PurrName => "Box3D.Hit";

        protected override unsafe void ReadLive(byte* values, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.other = runner.GameObjectOf(v.other);
            this.point = v.point;
            this.normal = v.normal;
            this.speed = v.speed;
        }

        // Purr's event Box3D.Hit, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Hit")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 48)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId other;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::UnityEngine.Vector3 point;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public global::UnityEngine.Vector3 normal;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public float speed;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's event Box3D.JointBroke, as this machine's local handlers hear it: PurrRunner.On, OnVerified (PurrEvent)
    /// <summary>
    /// A joint broke (Measured): sent to both bodies it held, `b` and then `a`, in the tick it broke, while the joint's
    /// entity is still there; to `b` alone for one that's `own`. `other` is the body it was joined to (for a joint the
    /// Unity bake makes to the world, the static body of the joint's own entity), and `force` and `torque` are what it was
    /// held by over the step it broke in: for `b` as Measured has them, in world space, newtons, and newton meters about
    /// its anchor, and for `a` those turned round. Unity hands OnJointBreak the force's length, whichever of its limits the
    /// joint passed.
    /// <para>Purr's event Box3D.JointBroke, declared in the Box3D package's box3d.purr.</para>
    /// </summary>
    public sealed partial class JointBroke : global::PurrNet.Cheetah.Unity.PurrEvent
    {
        public global::UnityEngine.GameObject joint;
        public global::UnityEngine.GameObject other;
        public global::UnityEngine.Vector3 force;
        public global::UnityEngine.Vector3 torque;

        public override string PurrName => "Box3D.JointBroke";

        protected override unsafe void ReadLive(byte* values, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.joint = runner.GameObjectOf(v.joint);
            this.other = runner.GameObjectOf(v.other);
            this.force = v.force;
            this.torque = v.torque;
        }

        // Purr's event Box3D.JointBroke, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.JointBroke")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 56)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId joint;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId other;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::UnityEngine.Vector3 force;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public global::UnityEngine.Vector3 torque;
        }
    }
}
