using System.Runtime.Serialization;

namespace LP.Game.Tests.Tests {
    public class MonoBehaviorFactory {
        public static T Create<T>() {
            // this is just to prevent the warning:
            // MonoBehaviour' instances must be instantiated with 'GameObject.AddComponent<T>()' instead of 'new'
            return (T) FormatterServices.GetUninitializedObject(typeof(T));
        }
    }
}