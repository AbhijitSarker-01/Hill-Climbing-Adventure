using UnityEngine;
using Unity.Cinemachine;

public class CarSpawner : MonoBehaviour
{
    public GameObject[] carPrefabs; 
    public Transform spawnPoint;    
    public CinemachineCamera vCam;

    void Awake() 
    {

        int selectedIndex = PlayerPrefs.GetInt("SelectedCar", 0);

        if (selectedIndex >= 0 && selectedIndex < carPrefabs.Length && spawnPoint != null)
        {

            GameObject spawnedCar = Instantiate(carPrefabs[selectedIndex], spawnPoint.position, spawnPoint.rotation);
 
            spawnedCar.tag = "Player";


            if (vCam != null)
            {
                vCam.Follow = spawnedCar.transform;
            }
            else
            {

                var foundCam = FindAnyObjectByType<CinemachineCamera>();
                if (foundCam != null) foundCam.Follow = spawnedCar.transform;
            }
        }
    }
}