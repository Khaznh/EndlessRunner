using UnityEngine;
using UnityEngine.UIElements;

public class PowerUpCollider : MonoBehaviour
{
    private bool isShieldActive = false;
    private bool isSpeedUpActive = false;
    private GameObject hitGO;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.transform.parent.gameObject.CompareTag("Obstaclce"))
        {
            if (isShieldActive)
            {
                hitGO = hit.collider.transform.parent.gameObject;
                hitGO.SetActive(false);
                Invoke(nameof(TurnOn), 0.5f);
                PlayerPowerUp.Instance.shieldTimer.StopTimer();
            } 
            else if (isSpeedUpActive)
            {
                hitGO = hit.collider.gameObject;
                hitGO.SetActive(false);
                Invoke(nameof(TurnOn), 0.2f);
            }
            else
            {
                SceneManager.Instance.DieGame();
            }
        }

        if (hit.transform.parent.gameObject.CompareTag("PowerUp"))
        {
            PowerUpType type = hit.transform.parent.gameObject.GetComponent<PowerUpPickUp>().powerUpType;

            switch (type)
            {
                case PowerUpType.Magnet:
                    PlayerPowerUp.Instance.ActiveMagnet();
                    break;
                case PowerUpType.Shield:
                    PlayerPowerUp.Instance.ActiveShield();
                    break;
                case PowerUpType.SpeedUp:
                    PlayerPowerUp.Instance.ActiveSpeedUp();
                    break;
                case PowerUpType.Star:
                    break;
                default:
                    Debug.Log("No PowerUp Type");
                    break;
            }

            PoolingObject.Instance.ReturnToPool(hit.gameObject);
        }
    }

    private void TurnOn()
    {
        hitGO.SetActive(true);
    }

    private void OnEnable()
    {
        PlayerPowerUp.Instance.OnShield += ChangeStatusOfShield;
        PlayerPowerUp.Instance.OnSpeed += ChangeStatusOfSpeedUp;
    }

    private void OnDisable()
    {
        PlayerPowerUp.Instance.OnShield -= ChangeStatusOfShield;
        PlayerPowerUp.Instance.OnSpeed -= ChangeStatusOfSpeedUp;
    }

    private void ChangeStatusOfShield(bool status)
    {
        isShieldActive = status;
    }

    private void ChangeStatusOfSpeedUp(bool status)
    {
        isSpeedUpActive = status;
    }
}
