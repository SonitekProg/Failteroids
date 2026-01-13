using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

namespace Failteroids
{
    [RequireComponent(typeof(Unity.Cinemachine.CinemachineCamera))]
    public class CinemachineManager : MonoBehaviour
    {
        [SerializeField] CinemachineCamera cCam;

        public void SetTarget()
        {
            StartCoroutine(SetTargetDelay());
        }

        IEnumerator SetTargetDelay()
        {
            yield return new WaitForSeconds(0.5f);
            cCam.Follow = GameManager.getInstance().player.transform;
        }
    }
}