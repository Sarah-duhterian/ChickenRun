using UnityEngine;
using UnityEngine.EventSystems;

public class HouseSpawner : MonoBehaviour, IPointerClickHandler
{
    // On glissera le prefab du poulet ici dans l'inspecteur
    public GameObject chickenPrefab;

    // Position d'apparition par rapport à la maison
    public Vector3 spawnOffset = new Vector3(2, 0, 0);

    // Force de propulsion min et max
    public float forceMin = 3f;
    public float forceMax = 8f;

    // Force vers le haut min et max
    public float upForceMin = 2f;
    public float upForceMax = 5f;

    // Cette fonction est appelée par le New Input System quand on clique sur l'objet
    public void OnPointerClick(PointerEventData eventData)
    {
        if (chickenPrefab != null)
        {
            // On calcule la position d'apparition
            Vector3 spawnPosition = transform.position + spawnOffset;

            // On crée (instancie) le poulet
            GameObject chicken = Instantiate(chickenPrefab, spawnPosition, Quaternion.identity);

            // On ajoute le script d'atterrissage pour remettre la rotation et relancer l'anim
            ChickenLanding landing = chicken.AddComponent<ChickenLanding>();
            landing.SetStartRotation(chicken.transform.rotation);

            // On propulse le poulet dans une direction aléatoire
            Rigidbody rb = chicken.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // Direction horizontale aléatoire + force vers le haut
                Vector3 randomDir = new Vector3(
                    Random.Range(-1f, 1f),
                    0f,
                    Random.Range(-1f, 1f)
                ).normalized;

                float randomForce = Random.Range(forceMin, forceMax);
                float randomUpForce = Random.Range(upForceMin, upForceMax);

                Vector3 force = randomDir * randomForce + Vector3.up * randomUpForce;
                rb.AddForce(force, ForceMode.Impulse);

                // Rotation aléatoire pour le fun
                rb.AddTorque(Random.insideUnitSphere * randomForce, ForceMode.Impulse);
            }
            else
            {
                Debug.LogWarning("Le poulet n'a pas de Rigidbody ! Ajoute-en un sur le prefab.");
            }

            Debug.Log("Un poulet vient d'apparaître !");
        }
        else
        {
            Debug.LogWarning("N'oublie pas d'assigner le prefab du poulet dans l'inspecteur !");
        }
    }
}
