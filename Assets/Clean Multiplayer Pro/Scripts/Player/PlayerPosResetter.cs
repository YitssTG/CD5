#if CMPSETUP_COMPLETE
using System;
using Fusion;
using UnityEngine;
using Random = UnityEngine.Random;

namespace AvocadoShark
{
    public class PlayerPosResetter : NetworkBehaviour
    {
        public float minYValue = -10f;

        private void LateUpdate()
        {
            if (!HasStateAuthority)
                return;
            if (transform.position.y < minYValue)
            {
                ResetPlayerPosition();
            }
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (!HasStateAuthority)
                return;
            if (!hit.gameObject.TryGetComponent(out ItemPickup item))
                return;

            item.PickUp(Object);
        }

        private void ResetPlayerPosition()
        {
            var controller = GetComponent<CharacterController>();
            bool wasEnabled = controller != null && controller.enabled;
            if (wasEnabled) controller.enabled = false;
            transform.position = FusionConnection.Instance.GetPlayerSpawnPosition(Runner);
            if (wasEnabled) controller.enabled = true;
        }
    }
}
#endif
