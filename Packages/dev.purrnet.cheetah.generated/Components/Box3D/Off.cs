// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box3D
{
    // Purr's component Box3D.Off: its fields as authored outside Play, its entity's values in Play (PurrComponent)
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
    // Its package's own (its unity.json): no GameObject is given it in Unity
    [global::UnityEngine.AddComponentMenu("")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class Off : global::PurrNet.Cheetah.Unity.PurrComponent
    {

        public override string PurrName => "Box3D.Off";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
        }

        // Purr's component Box3D.Off, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box3D.Off")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
        public unsafe partial struct Value
        {
        }
    }
}
