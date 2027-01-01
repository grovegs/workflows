using UnityEngine;

namespace UnityApplication
{
    public sealed class TestBehaviour : MonoBehaviour
    {
        [SerializeField] private int _value;

        public int Value => _value;
    }
}


   // x  
