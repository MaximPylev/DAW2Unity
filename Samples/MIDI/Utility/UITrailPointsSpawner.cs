using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace DAW2UNITY
{
    [RequireComponent(typeof(RectTransform))]
    public class UITrailPointsSpawner : MonoBehaviour
    {
        [Header("Spawn")]
        public RectTransform SpawnTransform;
        public float SpawnFrequency = 60;

        [Header("Value")]
        public float ValueFactor = 100;
        public bool SpawnOnlyAtValueChange = false;

        [Header("Point")]
        public float PointSpeed = 60;
        public int PointDirection = -1;
        public float PointLifetime = 10;
        public float PointScale = 0.05f;
        public Sprite PointSprite;
        
        private float _spawnHeight = 0;

        private void Start()
        {
            if (SpawnTransform == null) 
                SpawnTransform = GetComponent<RectTransform>();

            StartCoroutine(SpawnTrailPointsAtGivenRate());
        }

        public void CCValueEventCallback(CCValueProjection ccValueEvent)
        {
            _spawnHeight = ccValueEvent.NormalizedValue;

            SpawnTrailPoint();
        }

        public void NoteNumberEventCallback(NoteProjection noteEvent)
        {
            _spawnHeight = noteEvent.Number;

            SpawnTrailPoint();
        }

        public void NoteVelocityEventCallback(NoteProjection noteEvent)
        {
            _spawnHeight = noteEvent.VelocityNormalized;

            SpawnTrailPoint();
        }

        public void PitchBendEventCallback(PitchBendProjection pitchBendEvent)
        {
            _spawnHeight = pitchBendEvent.ValueNormalized;

            SpawnTrailPoint();
        }

        public void PolyphonicAftertouchEventCallback(PolyphonicAftertouchProjection polyphonicAftertouchEvent)
        {
            _spawnHeight = polyphonicAftertouchEvent.PressureNormalized;

            SpawnTrailPoint();
        }

        private IEnumerator SpawnTrailPointsAtGivenRate()
        {
            while (true)
            {
                if (!SpawnOnlyAtValueChange)
                {
                    SpawnTrailPoint();

                    yield return new WaitForSeconds(1 / SpawnFrequency);
                }
                else yield return null;
            }            
        }

        private void SpawnTrailPoint()
        {
            GameObject point = new GameObject("TrailPoint");

            RectTransform pointTransform = point.AddComponent<RectTransform>();
            pointTransform.SetParent(transform);
            pointTransform.localScale = Vector3.one * PointScale;
            pointTransform.position = SpawnTransform.position + Vector3.up * ValueFactor * _spawnHeight;

            Image image = point.AddComponent<Image>();
            image.sprite = PointSprite;

            UIPointMover pointMover = point.AddComponent<UIPointMover>();
            pointMover.Initialize(PointSpeed, PointDirection);

            Destroy(point, PointLifetime);
        }
    }
}
