using System;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>A slow camera that shows the restaurant behind the title.</summary>
    public sealed class TitleView : MonoBehaviour
    {
        [Serializable]
        private struct Shot
        {
            public Vector3 from;
            public Vector3 lookAt;
        }

        private const float SwaySeconds = 26;

        [SerializeField] private Camera titleCamera;
        [SerializeField] private Camera playerCamera;
        [Tooltip("What would float in the air without the player behind it.")]
        [SerializeField] private GameObject heldThings;
        [Tooltip("One per act.")]
        [SerializeField] private Shot[] shots;
        [SerializeField] private float sway = 0.25f;

        private Shot shot;

        public void Show(int stage)
        {
            shot = shots[stage];
            titleCamera.backgroundColor = playerCamera.backgroundColor;
            Switch(isTitle: true);
        }

        public void Hide() => Switch(isTitle: false);

        private void Switch(bool isTitle)
        {
            enabled = isTitle;
            titleCamera.enabled = isTitle;
            playerCamera.enabled = !isTitle;
            heldThings.SetActive(!isTitle);
        }

        /// <summary>Time stands still behind the title, but the camera does not.</summary>
        private void Update()
        {
            float angle = Time.unscaledTime * 2 * Mathf.PI / SwaySeconds;
            float reach = sway * Vector3.Distance(shot.from, shot.lookAt);
            titleCamera.transform.position = shot.from + new Vector3(Mathf.Sin(angle), Mathf.Sin(angle * 2) * 0.15f, 0) * reach;
            titleCamera.transform.LookAt(shot.lookAt);
        }
    }
}
