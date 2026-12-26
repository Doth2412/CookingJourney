using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Gives the sun and the sky the mood of a room.</summary>
    public sealed class StageLighting : MonoBehaviour
    {
        [SerializeField] private Light sun;
        [SerializeField] private Camera playerCamera;

        public void Show(ActRoom.Mood mood)
        {
            playerCamera.backgroundColor = mood.sky;
            sun.color = mood.sun;
            sun.intensity = mood.sunIntensity;
            RenderSettings.ambientSkyColor = mood.above;
            RenderSettings.ambientEquatorColor = mood.around;
            RenderSettings.ambientGroundColor = mood.below;
        }
    }
}
