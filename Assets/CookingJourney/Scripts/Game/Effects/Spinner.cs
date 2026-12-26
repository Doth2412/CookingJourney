using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Turns a part around its own axis while enabled.</summary>
    public sealed class Spinner : MonoBehaviour
    {
        [SerializeField] private Vector3 degreesPerSecond = new Vector3(0, 180, 0);

        private void Update() => transform.Rotate(degreesPerSecond * Time.deltaTime, Space.Self);
    }
}
