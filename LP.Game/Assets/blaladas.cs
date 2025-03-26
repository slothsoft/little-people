using UnityEngine;

namespace LP.Game
{
    public class blaladas : MonoBehaviour
    {
        void Start()
        { 
            print("blaladas: " + string.Join(", ", GetComponent<PolygonCollider2D>().points));
        
        }

        void Update()
        {
        
        }
    }
}
