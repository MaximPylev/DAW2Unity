using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace DAW2UNITY
{
    public class UIPointMover : MonoBehaviour
    {
        private float _speed;
        private int _direction;

        public void Initialize(float speed, int direction)
        {
            _speed = speed;
            _direction = direction;
        }

        private void Update()
        {
            transform.localPosition += new Vector3(_speed * _direction * Time.deltaTime, 0, 0);
        }
    }
}
