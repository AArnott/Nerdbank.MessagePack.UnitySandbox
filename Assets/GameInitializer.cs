using Nerdbank.MessagePack;
using PolyType;
using UnityEngine;

public partial class GameInitializer : MonoBehaviour
{
    private readonly MessagePackSerializer serializer = new()
    {
    };

    // Called when the script instance is being loaded
    void Awake()
    {
        Debug.Log("Awake: Game is initializing...");

        byte[] msgpack = this.serializer.Serialize(new Dog { Weight = 30 });
        Dog dog = this.serializer.Deserialize<Dog>(msgpack);
    }

    // Called before the first frame update
    void Start()
    {
        Debug.Log("Start: Game has started!");
        // Put startup logic here
    }

    [GenerateShape]
    internal partial class Dog
    {
        public int Weight { get; set; }
    }
}
