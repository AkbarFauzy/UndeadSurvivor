using UnityEngine;
using UnityEngine.SceneManagement;

namespace Roguelike.Module.CharacterSprite
{
    // Shows this character's death with a separate picture, so the character itself can be
    // switched off or reused at once.
    [RequireComponent(typeof(SpriteRenderer))]
    public class DeathEffect : MonoBehaviour
    {
        [Header("Body: plays the frames (or keeps the last picture), holds, then fades")]
        [SerializeField] private Sprite[] _bodyFrames = new Sprite[0];
        [SerializeField] private float _bodyFrameRate = 12f;
        [SerializeField] private float _holdTime = 0.1f;
        [SerializeField] private float _fadeTime = 0.2f;
        [SerializeField] private float _shake;

        [Header("Bursts over the body")]
        [SerializeField] private Sprite[] _burstFrames = new Sprite[0];
        [SerializeField] private float _burstFrameRate = 18f;
        [SerializeField] private int _burstCount = 1;
        [SerializeField] private float _burstInterval = 0.2f;
        [SerializeField] private Vector2 _burstArea;

        [SerializeField] private Material _flashMaterial;
        [Tooltip("For deaths that end the run, because that stops the game's time.")]
        [SerializeField] private bool _playsWhileTimeIsStopped;

        public Sprite[] BodyFrames => _bodyFrames;
        public float BodyFrameRate => _bodyFrameRate;
        public float HoldTime => _holdTime;
        public float FadeTime => _fadeTime;
        public float Shake => _shake;
        public Sprite[] BurstFrames => _burstFrames;
        public float BurstFrameRate => _burstFrameRate;
        public int BurstCount => _burstFrames.Length > 0 ? _burstCount : 0;
        public float BurstInterval => _burstInterval;
        public Vector2 BurstArea => _burstArea;
        public Material FlashMaterial => _flashMaterial;
        public bool PlaysWhileTimeIsStopped => _playsWhileTimeIsStopped;

        private Corpse _corpse;

        public void Play()
        {
            if (_corpse == null)
            {
                GameObject corpse = new GameObject(name + " corpse");
                if (transform.parent != null) corpse.transform.SetParent(transform.parent);
                else SceneManager.MoveGameObjectToScene(corpse, gameObject.scene);
                _corpse = corpse.AddComponent<Corpse>();
            }
            _corpse.Play(this, GetComponent<SpriteRenderer>());
        }
    }
}
