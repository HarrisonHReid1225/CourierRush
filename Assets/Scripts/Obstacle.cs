using UnityEngine;
using System.Collections;

public class Obstacle : MonoBehaviour
{
    public enum ObstacleType { SolidBarricade, OilSpill }
    public ObstacleType obstacleType;

    [Header("Oil Spill Customization")]
    public float slipSpeedFactor = 0.35f; 
    public float slipTurnFactor = 0.4f;   
    public float hazardDuration = 1.5f;   

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (obstacleType == ObstacleType.OilSpill && other.CompareTag("Player"))
        {
            CarController car = other.GetComponent<CarController>();
            if (car != null)
            {
                StopAllCoroutines();
                car.StartCoroutine(ApplySlipperySurface(car));
            }
        }
    }

    private IEnumerator ApplySlipperySurface(CarController car)
    {
        car.ApplyModifiers(slipSpeedFactor, slipTurnFactor);
        yield return new WaitForSeconds(hazardDuration);
        car.ResetModifiers();
    }
}