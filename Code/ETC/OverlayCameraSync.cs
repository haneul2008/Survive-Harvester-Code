using UnityEngine;
using UnityEngine.Serialization;

namespace Code.HN.ETC
{
    public class OverlayCameraSync : MonoBehaviour
    {
       [SerializeField] private Camera mainCam;
       [SerializeField] private Camera overlayCam;

        public void LateUpdate()
        {
            Sync();
        }

        [ContextMenu("Sync")]
        public void Sync()
        {
            overlayCam.orthographicSize = mainCam.orthographicSize;
            overlayCam.transform.position = mainCam.transform.position;
        }
    }
}